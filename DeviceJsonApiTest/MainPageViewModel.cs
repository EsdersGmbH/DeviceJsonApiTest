using DeviceJsonApiTest.Helper;
using Newtonsoft.Json.Linq;
using System.Windows.Input;

namespace DeviceJsonApiTest
{
    public class MainPageViewModel : AbstractViewModel
    {
		#region Properties

		//Input
		public string ReadNgpMeasInput
        {
			get { return Get<string>(); }
			set { Set(value); }
		}
        public string ReadAgpMeasInput
        {
            get { return Get<string>(); }
            set { Set(value); }
        }

        //Output
        public string DeviceJsonString
		{
			get { return Get<string>(); }
			set 
			{ 
				Set(value);

                DeviceJsonFormatValid = JsonFormatValid(value);
            }
		}
        public int DeviceJsonResultCode
        {
            get { return Get<int>(); }
            set { Set(value); }
        }
        public int DeviceJsonSignCount
        {
            get { return Get<int>(); }
            set { Set(value); }
        }


        //Gui
        public bool DeviceJsonFormatValid
        {
            get { return Get<bool>(); }
            set { Set(value); }
        }
		public Color EditorBackgroundcolor
        {
			get { return Get<Color>(); }
			set { Set(value); }
		}
        public string NgpOptionsInfo
        {
            get { return Get<string>(); }
            set { Set(value); }
        }
        public string AgpOptionsInfo
        {
            get { return Get<string>(); }
            set { Set(value); }
        }

        #endregion

        #region Member

        #endregion

        #region Constructor
        public MainPageViewModel()
		{
            EditorBackgroundcolor = Colors.White;
            DeviceJsonFormatValid = false;
            
            //Ngp-Options
            NgpOptionsInfo = $"Ngp-Options:{Environment.NewLine}" +
                $"# selected: Get json of a selected measurement {Environment.NewLine}" +
                $"# date/time (yyyyMMdd/HHmmss): Get json of a specific measurement";

            //Agp-Options
            AgpOptionsInfo = $"Agp-Options:{Environment.NewLine}" +
                $"# 0: All measurements {Environment.NewLine}" +
                $"# -1: Last measurement {Environment.NewLine}" +
                $"# >0: Specific measurement";
        }
		#endregion

		#region Helper
		private async Task<DeviceJsonApiResult> SendIntent(DeviceJsonApiConfig config)
		{
			return await IDeviceJsonApi.DeviceJsonApi.SendIntent(config);
        }

        private bool JsonFormatValid(string jsonStr)
        {
            try
            {
                JToken.Parse(jsonStr);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private bool AgpInputDataValid()
        {
            try
            {
                Convert.ToInt32(ReadAgpMeasInput);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void SetResults(DeviceJsonApiResult apiResult)
        {
            if (apiResult == null)
                return;

            DeviceJsonString = apiResult.DeviceJsonString;
            DeviceJsonResultCode = (int)apiResult.ResultCode;

            if (!string.IsNullOrEmpty(DeviceJsonString))
                DeviceJsonSignCount = DeviceJsonString.Count();
        }
        #endregion

        #region ViewAction
        private void HandleEditorBackgroundColor(DeviceJsonApiResult apiResult)
		{
			if (apiResult == null)
				return;

            if (apiResult.ResultCode == DeviceJsonApiError.SUCCESS)
                EditorBackgroundcolor = Colors.Green;
            else
                EditorBackgroundcolor = Colors.Red;
        }
        #endregion

        #region UserAction
        public async void GetNgpMeasListCommandProcedure()
        {
            DeviceJsonApiConfig config = new DeviceJsonApiConfig()
            {
                AgpReadJson = false,
                AgpReadJsonNumber = 0,

                NgpReadJson = true,
                NgpGetMeasList = true,
                NgpReadMeas = string.Empty
            };

            DeviceJsonApiResult apiResult = await SendIntent(config);
			if (apiResult == null)
				return;

            SetResults(apiResult);

            HandleEditorBackgroundColor(apiResult);
        }

        public async void ReadNgpMeasCommandProcedure()
        {
            DeviceJsonApiConfig config = new DeviceJsonApiConfig()
            {
                AgpReadJson = false,
                AgpReadJsonNumber = 0,

                NgpReadJson = true,
                NgpGetMeasList = false,
                NgpReadMeas = ReadNgpMeasInput
            };

            DeviceJsonApiResult apiResult = await SendIntent(config);
            if (apiResult == null)
                return;

            SetResults(apiResult);

            HandleEditorBackgroundColor(apiResult);
        }

        public async void ReadAgpMeasCommandProcedure()
        {
            if (!AgpInputDataValid())
                return;

            DeviceJsonApiConfig config = new DeviceJsonApiConfig()
            {
                AgpReadJson = true,
                AgpReadJsonNumber = Convert.ToInt32(ReadAgpMeasInput),

                NgpReadJson = false,
                NgpGetMeasList = false,
                NgpReadMeas = ReadNgpMeasInput
            };

            DeviceJsonApiResult apiResult = await SendIntent(config);
            if (apiResult == null)
                return;

            SetResults(apiResult);

            HandleEditorBackgroundColor(apiResult);
        }

        public void ClearCommandProcedure()
        {
			DeviceJsonResultCode = 0;
            DeviceJsonString = "";
            DeviceJsonSignCount = 0;
            EditorBackgroundcolor = Colors.White;
        }
        #endregion

        #region Command

        private ICommand _GetNgpMeasListCommand;
		public ICommand GetNgpMeasListCommand
		{
			get
			{
				if (_GetNgpMeasListCommand == null)
				{
					_GetNgpMeasListCommand = new Command(
						p => this.GetNgpMeasListCommandProcedure());
				}
				return _GetNgpMeasListCommand;
			}
		}

		private ICommand _ReadNgpMeasCommand;
		public ICommand ReadNgpMeasCommand
		{
			get
			{
				if (_ReadNgpMeasCommand == null)
				{
					_ReadNgpMeasCommand = new Command(
						p => this.ReadNgpMeasCommandProcedure());
				}
				return _ReadNgpMeasCommand;
			}
		}

        private ICommand _ReadAgpMeasCommand;
        public ICommand ReadAgpMeasCommand
        {
            get
            {
                if (_ReadAgpMeasCommand == null)
                {
                    _ReadAgpMeasCommand = new Command(
                        p => this.ReadAgpMeasCommandProcedure());
                }
                return _ReadAgpMeasCommand;
            }
        }

        private ICommand _ClearCommand;
		public ICommand ClearCommand
		{
			get
			{
				if (_ClearCommand == null)
				{
					_ClearCommand = new Command(
						p => this.ClearCommandProcedure());
				}
				return _ClearCommand;
			}
		}

		#endregion
	}
}
