# Enterprise-Grade Refactoring Plan

## Summary
Transform the codebase to enterprise-grade standards while maintaining Mono/.NET Framework 4.5 compatibility for Gira X1.

## Core Principles
1. **SOLID principles**
2. **Defensive programming**
3. **Resource management** (IDisposable pattern)
4. **Thread safety**
5. **Comprehensive error handling**
6. **Immutability where possible**

---

## Phase 1: BraviaControl Library

### 1.1 BraviaControl.cs - Core Class
**Changes:**
- ✅ Make fields `readonly` and `private`
- ✅ Add `IDisposable` implementation
- ✅ Add constructor validation (ArgumentNullException)
- ✅ Use `using` statements for all IDisposable resources
- ✅ Thread-safe request ID with `Interlocked.Increment`
- ✅ Add timeout to WebRequest (10 seconds)
- ✅ Proper exception wrapping with InnerException
- ✅ Remove dead `USE_HTTP_CLIENT` code
- ✅ Add ObjectDisposedException checks

**Before:**
```csharp
public Uri HostUri { get; set; }
public string PSK { get; set; }
private int _id = 1;
```

**After:**
```csharp
private readonly Uri _hostUri;
private readonly string _psk;
private int _requestId;
private bool _disposed;

public BraviaControl(Uri hostUri, string psk)
{
    if (hostUri == null) throw new ArgumentNullException(nameof(hostUri));
    if (string.IsNullOrWhiteSpace(psk)) throw new ArgumentNullException(nameof(psk));
    _hostUri = hostUri;
    _psk = psk;
}

private int GetNextRequestId() => Interlocked.Increment(ref _requestId);
```

### 1.2 All Sony.*.cs Files
**Pattern to apply:**
```csharp
// Before
var response = PostRequest($"system", new
{
    method = "getPowerStatus",
    version = "1.0",
    id = _id++,  // ❌ Not thread-safe
    @params = new object[] { }
});
return response[0].Value<string>("status") == "active";  // ❌ No null check

// After
var response = PostRequest("system", new
{
    method = "getPowerStatus",
    version = "1.0",
    id = GetNextRequestId(),  // ✅ Thread-safe
    @params = new object[] { }
});

if (response == null || response.Count == 0)
    throw new BraviaControlException("Invalid response: empty result");

var statusToken = response[0]["status"];
if (statusToken == null)
    throw new BraviaControlException("Missing 'status' field");

return statusToken.Value<string>() == "active";
```

### 1.3 Sony.IRCC.cs - Specific Issues
**Changes:**
- Rename `SendIRCCAsync` → `SendIRCC` (not actually async)
- Use `using` statements for streams
- Better error messages

---

## Phase 2: BraviaNode Logic Node

### 2.1 BraviaNode.cs - Core Refactoring

#### Resource Management
```csharp
// Add IDisposable
public class BraviaNode : LogicNodeBase, IDisposable
{
    private BraviaControl _braviaClient;
    private Timer _refreshTimer;
    private bool _disposed;

    public override void Shutdown()
    {
        Dispose();
        base.Shutdown();
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _refreshTimer?.Dispose();
            _braviaClient?.Dispose();
            _disposed = true;
        }
    }
}
```

#### Recurring Scheduler Pattern
```csharp
// Before: Only schedules once
if (AutoRefresh.Value > 0)
    _schedulerService.InvokeIn(TimeSpan.FromMilliseconds(AutoRefresh.Value), UpdateStatus);

// After: Recurring updates
private void ScheduleNextUpdate()
{
    if (AutoRefresh.Value > 0 && !_disposed)
    {
        _schedulerService.InvokeIn(
            TimeSpan.FromMilliseconds(AutoRefresh.Value), 
            () => {
                UpdateStatus();
                ScheduleNextUpdate();  // Reschedule
            });
    }
}
```

#### Error Handling Strategy
```csharp
// Before: Silent failures
catch (BraviaControl.BraviaControlException e)
{
    Debug.Value = e.Message;  // ❌ Only to debug
}

// After: Proper error state
[Output(DisplayOrder = 9, IsDefaultShown = false)]
public BoolValueObject HasError { get; private set; }

[Output(DisplayOrder = 10, IsDefaultShown = false)]
public StringValueObject ErrorMessage { get; private set; }

private void HandleError(Exception ex)
{
    HasError.Value = true;
    ErrorMessage.Value = ex.Message;
    Debug.Value = string.Format("[{0}] {1}", DateTime.Now, ex.Message);
}

private void ClearError()
{
    if (HasError.Value)
    {
        HasError.Value = false;
        ErrorMessage.Value = string.Empty;
    }
}
```

#### HDMI Port Parsing
```csharp
// Before: Fragile substring
if (InputUri.Value.StartsWith("extInput:hdmi?port="))
    InputHDMI.Value = Int32.Parse(InputUri.Value.Substring(InputUri.Value.IndexOf("=") + 1, 1));

// After: Robust parsing
private static bool TryParseHdmiPort(string uri, out int port)
{
    port = 0;
    if (string.IsNullOrEmpty(uri) || !uri.StartsWith("extInput:hdmi?port="))
        return false;

    var portStart = uri.IndexOf("port=", StringComparison.Ordinal);
    if (portStart < 0) return false;

    var portString = uri.Substring(portStart + 5);
    var ampIndex = portString.IndexOf('&');
    if (ampIndex > 0)
        portString = portString.Substring(0, ampIndex);

    return int.TryParse(portString, out port);
}

// Usage
int hdmiPort;
if (TryParseHdmiPort(InputUri.Value, out hdmiPort))
    InputHDMI.Value = hdmiPort;
```

#### UpdateStatus Refactoring
```csharp
// Extract methods for clarity
private void UpdateStatus()
{
    try
    {
        UpdatePowerStatus();
        
        if (Power.Value)
        {
            UpdatePlayingContent();
            UpdateAudioStatus();
            UpdateHdmiPortCount();
        }
        else
        {
            ClearOutputsWhenOff();
        }
        
        ClearError();
    }
    catch (BraviaControl.BraviaControlException ex)
    {
        HandleError(ex);
    }
}

private void UpdatePowerStatus()
{
    Power.Value = _braviaClient.GetPowerStatus();
}

private void UpdatePlayingContent()
{
    var contentInfo = _braviaClient.GetPlayingContentInfo();
    InputUri.Value = contentInfo.Value<string>("uri") ?? string.Empty;
    InputSource.Value = contentInfo.Value<string>("source") ?? string.Empty;
    InputTitle.Value = contentInfo.Value<string>("title") ?? string.Empty;
    
    int hdmiPort;
    if (TryParseHdmiPort(InputUri.Value, out hdmiPort))
        InputHDMI.Value = hdmiPort;
}

private void UpdateAudioStatus()
{
    var audioInfo = _braviaClient.GetVolumeInformation();
    Volume.Value = audioInfo.Value<int>("volume");
    Mute.Value = audioInfo.Value<bool>("mute");
}

private void UpdateHdmiPortCount()
{
    if (HDMIports.Value == 0)
        HDMIports.Value = _braviaClient.GetContentCount("extInput:hdmi");
}

private void ClearOutputsWhenOff()
{
    if (!string.IsNullOrEmpty(InputUri.Value)) InputUri.Value = string.Empty;
    if (!string.IsNullOrEmpty(InputSource.Value)) InputSource.Value = string.Empty;
    if (!string.IsNullOrEmpty(InputTitle.Value)) InputTitle.Value = string.Empty;
    if (InputHDMI.Value != 0) InputHDMI.Value = 0;
    if (Volume.Value != 0) Volume.Value = 0;
    if (Mute.Value) Mute.Value = false;
}
```

---

## Phase 3: Code Quality

### 3.1 Naming Conventions
- ✅ Private fields: `_camelCase`
- ✅ Public properties: `PascalCase`
- ✅ Methods: `PascalCase`
- ✅ Parameters: `camelCase`
- ✅ Constants: `PascalCase` or `UPPER_CASE`

### 3.2 XML Documentation
Add comprehensive XML docs to all public members:
```csharp
/// <summary>
/// Sets the power status of the TV
/// </summary>
/// <param name="status">true to power on, false to power off</param>
/// <returns>true if the operation succeeded</returns>
/// <exception cref="BraviaControlException">Thrown when the API call fails</exception>
/// <exception cref="ObjectDisposedException">Thrown when the instance has been disposed</exception>
public bool SetPowerStatus(bool status)
```

### 3.3 Code Analysis
Run analysis and fix:
- CA1001: Types that own disposable fields should be disposable
- CA1063: Implement IDisposable correctly
- CA2000: Dispose objects before losing scope
- CA1031: Do not catch general exception types

---

## Phase 4: Testing Considerations

### 4.1 Testability Improvements
```csharp
// Extract interface for dependency injection
public interface IBraviaControl : IDisposable
{
    bool GetPowerStatus();
    bool SetPowerStatus(bool status);
    // ... other methods
}

public partial class BraviaControl : IBraviaControl
{
    // Implementation
}

// Node can now be tested with mocks
public BraviaNode(INodeContext context, IBraviaControl braviaClient = null)
{
    _braviaClient = braviaClient; // Can inject mock for testing
}
```

---

## Implementation Order

1. **BraviaControl.cs** - Core infrastructure
2. **Sony.system.cs** - Most critical (power, system info)
3. **Sony.audio.cs** - Audio controls
4. **Sony.avContent.cs** - Content/input management
5. **Sony.IRCC.cs** - IR commands
6. **Other Sony.*.cs** - Remaining API methods
7. **BraviaNode.cs** - Logic node wrapper
8. **Testing** - Validate on Gira X1

---

## Validation Checklist

- [ ] All resources properly disposed
- [ ] No race conditions (thread-safe)
- [ ] All exceptions properly handled
- [ ] No null reference exceptions possible
- [ ] All public APIs documented
- [ ] No compiler warnings
- [ ] Builds successfully with Mono
- [ ] Works on Gira X1 (manual test)

---

## Breaking Changes

**None** - All changes are internal improvements. Public API remains compatible.

---

## Estimated Effort

- Phase 1: 2-3 hours
- Phase 2: 2-3 hours  
- Phase 3: 1 hour
- Phase 4: 1 hour (optional)
- **Total: 6-10 hours**

---

## Next Steps

1. Review and approve this plan
2. Create feature branch: `refactor/enterprise-grade`
3. Implement changes incrementally
4. Test each phase
5. Merge to main
6. Release as v0.3.0
