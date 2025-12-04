using Android.Content;
using DeviceJsonApiTest.Helper;


namespace DeviceJsonApiTest.Platforms.Android.Helper
{
    public class AndroidDeviceJsonApi : IDeviceJsonApi
    {
        private const string DEVICE_JSON_INTENT = "de.esders.esdersconnect.DEVICE_JSON";

        private const string INTENT_RESULT_CODE = "resultCode";
        private const string INTENT_RESULT_JSON_STRING = "resultJsonString";


        private TaskCompletionSource<DeviceJsonApiResult> _ConnectResult;

        #region public
        public override async Task<DeviceJsonApiResult> SendIntent(DeviceJsonApiConfig config)
        {
            DeviceJsonApiResult result = null;

            await Task.Run(() =>
            {
                try
                {
                    _ConnectResult = new TaskCompletionSource<DeviceJsonApiResult>();

                    Intent sendIntent = new Intent();
                    sendIntent.SetAction(DEVICE_JSON_INTENT);

                    //Set config
                    SetConfig(ref sendIntent, config);

                    // Start Connect App
                    Platform.CurrentActivity.StartActivityForResult(sendIntent, 0);

                    // Wait for result (MainActivity.OnActivityResult)
                    result = _ConnectResult.Task.Result;

                    if (result != null)
                        result.DeviceJsonString = result.DeviceJsonString;
                    else
                    {
                        result = new DeviceJsonApiResult()
                        {
                            DeviceJsonString = "Connect App closed without getting json!",
                            ResultCode = DeviceJsonApiError.UNKNOWN
                        };
                    }
                }
                catch (Exception ex)
                {
                    result = new DeviceJsonApiResult()
                    {
                        DeviceJsonString = "Exception in SendIntent: " + ex.Message,
                        ResultCode = DeviceJsonApiError.UNKNOWN
                    };
                }
            });

            return result;
        }

        public void SetActivityResult(Intent intent)
        {
            if (intent != null)
            {
                DeviceJsonApiResult result = new DeviceJsonApiResult()
                {
                    ResultCode = (DeviceJsonApiError)intent.GetIntExtra(INTENT_RESULT_CODE, 0),
                    DeviceJsonString = intent.GetStringExtra(INTENT_RESULT_JSON_STRING)
                };

                _ConnectResult.SetResult(result);
            }
            else
                _ConnectResult.SetResult(null);
        }
        #endregion


        #region private
        private void SetConfig(ref Intent intent, DeviceJsonApiConfig config)
        {
            //AGP
            intent.PutExtra(DeviceJsonApiConfig.READ_JSON, config.AgpReadJson);
            intent.PutExtra(DeviceJsonApiConfig.READ_JSON_NUMBER, config.AgpReadJsonNumber);

            //NGP
            intent.PutExtra(DeviceJsonApiConfig.READ_NGP_JSON, config.NgpReadJson);
            intent.PutExtra(DeviceJsonApiConfig.GET_NGP_MEAS_LIST, config.NgpGetMeasList);
            intent.PutExtra(DeviceJsonApiConfig.READ_NGP_MEAS, config.NgpReadMeas);
        }
        #endregion
    }
}
