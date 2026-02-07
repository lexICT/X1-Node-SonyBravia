using System;
using lexict_de.Bravia;
using LogicModule.Nodes.Helpers;
using LogicModule.ObjectModel;
using LogicModule.ObjectModel.TypeSystem;
using Newtonsoft.Json.Linq;

namespace lexict_de.logic.Bravia
{
    /// <summary>
    /// Logic Node for controlling Sony Bravia TVs
    /// </summary>
    public class BraviaNode : LogicNodeBase, IDisposable
    {
        private readonly ITypeService _typeService;
        private readonly ISchedulerService _schedulerService;
        private BraviaControl _braviaClient;
        private bool _disposed;

        // Parameters
        [Parameter(DisplayOrder = 1, AsTitle = true, IsRequired = true)]
        public StringValueObject Hostname { get; private set; }

        [Parameter(DisplayOrder = 2, IsRequired = true)]
        public StringValueObject PinCode { get; private set; }

        [Input(DisplayOrder = 3, IsRequired = false, IsInput = false)]
        public IntValueObject AutoRefresh { get; private set; }

        // Input ports
        [Input(DisplayOrder = 1, IsRequired = false, IsDefaultShown = false)]
        public BoolValueObject TriggerUpdate { get; private set; }

        [Input(DisplayOrder = 2, IsRequired = false)]
        public BoolValueObject PowerSet { get; private set; }

        [Input(DisplayOrder = 3, IsRequired = false)]
        public StringValueObject InputSet { get; private set; }

        [Input(DisplayOrder = 4, IsRequired = false)]
        public IntValueObject InputSetHDMI { get; private set; }

        [Input(DisplayOrder = 5, IsRequired = false)]
        public IntValueObject VolumeSet { get; private set; }

        [Input(DisplayOrder = 6, IsRequired = false)]
        public BoolValueObject MuteSet { get; private set; }

        // Output ports
        [Output(DisplayOrder = 1, IsDefaultShown = true, IsRequired = false)]
        public BoolValueObject Power { get; private set; }

        [Output(DisplayOrder = 2, IsDefaultShown = true, IsRequired = false)]
        public StringValueObject InputUri { get; private set; }

        [Output(DisplayOrder = 3, IsDefaultShown = false, IsRequired = false)]
        public StringValueObject InputSource { get; private set; }

        [Output(DisplayOrder = 4, IsDefaultShown = false, IsRequired = false)]
        public StringValueObject InputTitle { get; private set; }

        [Output(DisplayOrder = 5, IsDefaultShown = true, IsRequired = false)]
        public IntValueObject InputHDMI { get; private set; }

        [Output(DisplayOrder = 6, IsDefaultShown = false, IsRequired = false)]
        public IntValueObject HDMIports { get; private set; }

        [Output(DisplayOrder = 7, IsDefaultShown = false, IsRequired = false)]
        public IntValueObject Volume { get; private set; }

        [Output(DisplayOrder = 8, IsDefaultShown = true, IsRequired = false)]
        public BoolValueObject Mute { get; private set; }

        [Output(DisplayOrder = 9, IsDefaultShown = false, IsRequired = false)]
        public StringValueObject Debug { get; private set; }

        public BraviaNode(INodeContext context) : base(context)
        {
            context.ThrowIfNull("context");
            _typeService = context.GetService<ITypeService>();
            _schedulerService = context.GetService<ISchedulerService>();

            // Initialize input ports
            TriggerUpdate = _typeService.CreateBool(PortTypes.Bool, "TriggerUpdate", false);
            PowerSet = _typeService.CreateBool(PortTypes.Bool, "PowerSet", false);
            InputSet = _typeService.CreateString(PortTypes.String, "InputSet", "");
            InputSetHDMI = _typeService.CreateInt(PortTypes.Integer, "InputSetHDMI");
            VolumeSet = _typeService.CreateInt(PortTypes.Integer, "VolumeSet", 0);
            MuteSet = _typeService.CreateBool(PortTypes.Bool, "MuteSet", false);

            // Initialize output ports
            Power = _typeService.CreateBool(PortTypes.Bool, "Power", false);
            InputUri = _typeService.CreateString(PortTypes.String, "InputUri", "");
            InputSource = _typeService.CreateString(PortTypes.String, "InputSource", "");
            InputTitle = _typeService.CreateString(PortTypes.String, "InputTitle", "");
            InputHDMI = _typeService.CreateInt(PortTypes.Integer, "InputHDMI", 0);
            HDMIports = _typeService.CreateInt(PortTypes.Integer, "HDMIports", 0);
            Volume = _typeService.CreateInt(PortTypes.Integer, "Volume", 0);
            Mute = _typeService.CreateBool(PortTypes.Bool, "Mute", false);
            Debug = _typeService.CreateString(PortTypes.String, "Debug", "");

            // Initialize parameters
            Hostname = _typeService.CreateString(PortTypes.String, "Hostname", "");
            PinCode = _typeService.CreateString(PortTypes.String, "PinCode", "");
            AutoRefresh = _typeService.CreateInt(PortTypes.Integer, "AutoRefresh", 0, "ms");
            AutoRefresh.MinValue = 0;
            AutoRefresh.MaxValue = 60000;
        }

        public override void Startup()
        {
            try
            {
                var uriString = Hostname.Value;
                if (!uriString.StartsWith("http://") && !uriString.StartsWith("https://"))
                    uriString = "http://" + uriString;

                Debug.Value = "Connecting to " + uriString;
                _braviaClient = new BraviaControl(new Uri(uriString), PinCode.Value);

                UpdateStatus();
                ScheduleNextUpdate();
            }
            catch (Exception ex)
            {
                Debug.Value = string.Format("Startup error: {0}", ex.Message);
            }

            base.Startup();
        }

        public override void Execute()
        {
            if (_braviaClient == null) return;

            try
            {
                if (TriggerUpdate.WasSet && TriggerUpdate.Value)
                    UpdateStatus();

                if (PowerSet.WasSet)
                {
                    _braviaClient.SetPowerStatus(PowerSet.Value);
                    UpdateStatus();
                }

                if (InputSet.WasSet)
                {
                    _braviaClient.SetPlayContent(InputSet.Value);
                    UpdateStatus();
                }

                if (InputSetHDMI.WasSet)
                {
                    _braviaClient.SetPlayContent("extInput:hdmi?port=" + InputSetHDMI.Value);
                    UpdateStatus();
                }

                if (VolumeSet.WasSet)
                {
                    _braviaClient.SetAudioVolume(VolumeSet.Value);
                    UpdateStatus();
                }

                if (MuteSet.WasSet)
                {
                    _braviaClient.SetAudioMute(MuteSet.Value);
                    UpdateStatus();
                }
            }
            catch (BraviaControl.BraviaControlException ex)
            {
                Debug.Value = string.Format("[{0}] {1}", DateTime.Now.ToString("HH:mm:ss"), ex.Message);
            }
        }

        public override ValidationResult Validate(string language)
        {
            if (string.IsNullOrWhiteSpace(Hostname.Value))
                return new ValidationResult
                {
                    HasError = true,
                    Message = this.Localize(language, "HostnameValidationErrorMessage")
                };

            if (string.IsNullOrWhiteSpace(PinCode.Value))
                return new ValidationResult
                {
                    HasError = true,
                    Message = this.Localize(language, "PinCodeValidationErrorMessage")
                };

            if (AutoRefresh.Value < 0 || AutoRefresh.Value > 60000)
                return new ValidationResult
                {
                    HasError = true,
                    Message = this.Localize(language, "AutoRefreshValidationErrorMessage")
                };

            return base.Validate(language);
        }

        private void UpdateStatus()
        {
            if (_braviaClient == null || _disposed) return;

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
            }
            catch (BraviaControl.BraviaControlException ex)
            {
                Debug.Value = string.Format("[{0}] {1}", DateTime.Now.ToString("HH:mm:ss"), ex.Message);
            }
        }

        private void UpdatePowerStatus()
        {
            Power.Value = _braviaClient.GetPowerStatus();
        }

        private void UpdatePlayingContent()
        {
            var contentInfo = _braviaClient.GetPlayingContentInfo();
            if (contentInfo == null) return;

            var contentArray = contentInfo as JArray;
            if (contentArray == null || contentArray.Count == 0) return;

            var firstItem = contentArray.First;
            InputUri.Value = firstItem.Value<string>("uri") ?? string.Empty;
            InputSource.Value = firstItem.Value<string>("source") ?? string.Empty;
            InputTitle.Value = firstItem.Value<string>("title") ?? string.Empty;

            int hdmiPort;
            if (TryParseHdmiPort(InputUri.Value, out hdmiPort))
                InputHDMI.Value = hdmiPort;
        }

        private void UpdateAudioStatus()
        {
            var audioInfo = _braviaClient.GetVolumeInformation();
            if (audioInfo == null) return;

            var audioArray = audioInfo as JArray;
            if (audioArray == null || audioArray.Count == 0) return;

            var firstItem = audioArray.First;
            Volume.Value = firstItem.Value<int>("volume");
            Mute.Value = firstItem.Value<bool>("mute");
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

        private void ScheduleNextUpdate()
        {
            if (AutoRefresh.Value > 0 && !_disposed)
            {
                _schedulerService.InvokeIn(TimeSpan.FromMilliseconds(AutoRefresh.Value), () =>
                {
                    UpdateStatus();
                    ScheduleNextUpdate();
                });
            }
        }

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

        public void Dispose()
        {
            if (!_disposed)
            {
                if (_braviaClient != null)
                {
                    _braviaClient.Dispose();
                    _braviaClient = null;
                }
                _disposed = true;
            }
        }
    }
}
