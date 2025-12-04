using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceJsonApiTest.Helper
{
    public class DeviceJsonApiConfig
    {
        //AGP
        public const string READ_JSON = "read_json";
        public const string READ_JSON_NUMBER = "read_json_number";

        //NGP
        public const string READ_NGP_JSON = "read_ngp_json";
        public const string GET_NGP_MEAS_LIST = "get_ngp_meas_list";
        public const string READ_NGP_MEAS = "read_ngp_meas";

        //AGP
        //True: Get json of AGP device
        public bool AgpReadJson { get; set; }
        // -1:  Last measurement
        // 0:   All measurements
        // >0:  Speific measurement
        public int AgpReadJsonNumber { get; set; }

        //NGP
        //True: Get json of NGP device
        public bool NgpReadJson { get; set; }
        //True: List of measurements [Command: "+jml\n"]
        public bool NgpGetMeasList { get; set; }
        //"selected": Measurement selected on the device [Command: "+jms\n"]
        //Date/Time: Specific measurement (Format: yyyyMMdd/HHmmss) [Command: "+jmf=”<date>/<start_time>”\n"]
        public string NgpReadMeas { get; set; }
    }
}
