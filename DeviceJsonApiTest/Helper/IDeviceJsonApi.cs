using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceJsonApiTest.Helper
{
    public abstract class IDeviceJsonApi
    {
        public static IDeviceJsonApi DeviceJsonApi { get; set; }

        public abstract Task<DeviceJsonApiResult> SendIntent(DeviceJsonApiConfig config);
    }
}
