using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceJsonApiTest.Helper
{
    public enum DeviceJsonApiError
    {
        SUCCESS = 0,
        CONNECTION_ERROR = 1,
        SEND_DATA_ERROR = 2,
        RECEIVE_DATA_ERROR = 3,
        MISSING_DATA = 4,
        INVALID_DATA = 5,
        UNKNOWN = 99,
    }

    public class DeviceJsonApiResult
    {
        public DeviceJsonApiError ResultCode { get; set; }
        public string DeviceJsonString { get; set; }

        public DeviceJsonApiResult()
        {
            ResultCode = DeviceJsonApiError.UNKNOWN;
            DeviceJsonString = "";
        }
    }
}
