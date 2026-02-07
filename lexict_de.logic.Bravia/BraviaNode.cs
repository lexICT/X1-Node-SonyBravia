namespace lexict_de.logic.Bravia
{
    public class BraviaNode : LogicNodeBase
    {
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

        // Debug output port
        [Output(DisplayOrder = 8, IsDefaultShown = false, IsRequired = false)]
        public StringValueObject Debug { get; private set; }

        private void UpdateStatus()
        {
            try
            {
                Power.Value = braviaclient.GetPowerStatus();
            }
            catch (BraviaControl.BraviaControlException e)
            {
                Debug.Value = e.Message;
            }

            if (Power.Value)
            {
                // Get playing content info
                try
                {
                    var PlayingContentInfo = braviaclient.GetPlayingContentInfo();
                    InputUri.Value = PlayingContentInfo.Value<string>("uri");
                    InputSource.Value = PlayingContentInfo.Value<string>("source");
                    InputTitle.Value = PlayingContentInfo.Value<string>("title");
                    if (InputUri.Value.StartsWith("extInput:hdmi?port="))
                        InputHDMI.Value = Int32.Parse(InputUri.Value.Substring(InputUri.Value.IndexOf("=") + 1, 1));
                }
                catch (BraviaControl.BraviaControlException e)
                {
                    Debug.Value = e.Message;
                }

                // Get audio volume info
                try
                {
                    var result = braviaclient.GetVolumeInformation();
                    Volume.Value = result.Value<int>("volume");
                    Mute.Value = result.Value<bool>("mute");
                }
                catch (BraviaControl.BraviaControlException e)
                {
                    Debug.Value = e.Message;
                }

                // Get HDMI input count
                if (HDMIports.Value == 0)
                    try
                    {
                        HDMIports.Value = braviaclient.GetContentCount("extInput:hdmi");
                    }
                    catch (BraviaControl.BraviaControlException e)
                    {
                        Debug.Value = e.Message;
                    }
            }
            else
            {
                if (InputUri.Value != "") InputUri.Value = "";
                if (InputSource.Value != "") InputSource.Value = "";
                if (InputTitle.Value != "") InputTitle.Value = "";
                if (InputHDMI.Value != 0) InputHDMI.Value = 0;
                if (Volume.Value != 0) Volume.Value = 0;
                if (Mute.Value) Mute.Value = false;
            }
        }

        /// <summary>
        /// This function is called every time any input (marked by attribute [Input]) receives a value and no input has no value.
        /// The inputs that were updated for this function to be called, have <see cref="IValueObject.WasSet"/> set to true. After this function returns 
        /// the <see cref="IValueObject.WasSet"/> flag will be reset to false.
        /// </summary>
        public override void Execute()
        {
            try
            {
                if (TriggerUpdate.WasSet && TriggerUpdate.Value) UpdateStatus();

                if (PowerSet.WasSet)
                {
                    braviaclient.SetPowerStatus(PowerSet.Value);
                    UpdateStatus();
                }

                if (InputSet.WasSet)
                {
                    braviaclient.SetPlayContent(InputSet.Value);
                    UpdateStatus();
                }

                if (InputSetHDMI.WasSet)
                {
                    braviaclient.SetPlayContent("extInput:hdmi?port=" + InputSetHDMI.Value.ToString());
                    UpdateStatus();
                }

                if (VolumeSet.WasSet)
                {
                    braviaclient.SetAudioVolume(VolumeSet.Value);
                    UpdateStatus();
                }

                if (MuteSet.WasSet)
                {
                    braviaclient.SetAudioMute(MuteSet.Value);
                    UpdateStatus();
                }
            }
            catch (BraviaControl.BraviaControlException e)
            {
                Debug.Value = e.Message;
            }
        }

        /// <summary>
        /// GIRA node startup method called by the runtime.
        /// </summary>
        public override void Startup()
        {
            // Instantiate Bravia Control
            try
            {
                var Uri = "http://" + Hostname.Value;

                if (Hostname.Value.StartsWith("http://") || Hostname.Value.StartsWith("https://")) Uri = Hostname.Value;

                Debug.Value = "Connecting to " + Uri;

                braviaclient = new BraviaControl(new Uri(Uri), PinCode.Value);
            }
            catch (Exception e)
            {
                Debug.Value = e.Message;
            }

            // Schedule status update
            if (AutoRefresh.Value > 0)
                _schedulerService.InvokeIn(TimeSpan.FromMilliseconds(AutoRefresh.Value), UpdateStatus);

            // Initial status update
            UpdateStatus();

            base.Startup();
        }

        public override ValidationResult Validate(string language)
        {
            if (string.IsNullOrWhiteSpace(Hostname.Value))
                return new ValidationResult
                    { HasError = true, Message = this.Localize(language, "HostnameValidationErrorMessage") };

            if (string.IsNullOrWhiteSpace(PinCode.Value))
                return new ValidationResult
                    { HasError = true, Message = this.Localize(language, "PinCodeValidationErrorMessage") };

            if (AutoRefresh.Value < 0 || AutoRefresh.Value > 60000)
                return new ValidationResult
                    { HasError = true, Message = this.Localize(language, "AutoRefreshValidationErrorMessage") };

            return base.Validate(language);
        }

        public BraviaNode(INodeContext context) : base(context)
        {
            context.ThrowIfNull("context");
            _typeService = context.GetService<ITypeService>();
            _schedulerService = context.GetService<ISchedulerService>();
            // this._persistenceService = context.GetService<IPersistenceService>();

            // Initialize the ports
            InputSet = _typeService.CreateString(PortTypes.String, "InputSet", "");
            InputSetHDMI = _typeService.CreateInt(PortTypes.Integer, "InputSetHDMI");
            PowerSet = _typeService.CreateBool(PortTypes.Bool, "PowerSet", false);
            VolumeSet = _typeService.CreateInt(PortTypes.Integer, "VolumeSet", 0);
            MuteSet = _typeService.CreateBool(PortTypes.Bool, "MuteSet", false);
            TriggerUpdate = _typeService.CreateBool(PortTypes.Bool, "TriggerUpdate", false);
            InputSource = _typeService.CreateString(PortTypes.String, "InputSource", "");
            InputTitle = _typeService.CreateString(PortTypes.String, "InputTitle", "");
            InputUri = _typeService.CreateString(PortTypes.String, "InputUri", "");
            InputHDMI = _typeService.CreateInt(PortTypes.Integer, "InputHDMI", 0);
            HDMIports = _typeService.CreateInt(PortTypes.Integer, "HDMIports", 0);
            Power = _typeService.CreateBool(PortTypes.Bool, "Power", false);
            Debug = _typeService.CreateString(PortTypes.String, "Debug", "");
            Volume = _typeService.CreateInt(PortTypes.Integer, "Volume", 0);
            Mute = _typeService.CreateBool(PortTypes.Bool, "Mute", false);

            // Initialize the parameters
            Hostname = _typeService.CreateString(PortTypes.String, "Hostname", "");
            PinCode = _typeService.CreateString(PortTypes.String, "PinCode", "");
            AutoRefresh = _typeService.CreateInt(PortTypes.Integer, "AutoRefresh", 0, "ms");
            AutoRefresh.MinValue = 0;
            AutoRefresh.MaxValue = 60000;
        }

        private readonly ITypeService _typeService;

        // private readonly IPersistenceService _persistenceService;
        private readonly ISchedulerService _schedulerService;
        private BraviaControl braviaclient;
    }
}