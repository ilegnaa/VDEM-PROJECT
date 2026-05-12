using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ModelMaster
{
    [DataContract]
    public class GetModelListIP : InputDto
    {
        [DataMember]
        public string modelCode { get; set; }

        [DataMember]
        public string modelName { get; set; }

        [DataMember]
        public string plantCode { get; set; }

        [DataMember]
        public string isActive { get; set; }

        public GetModelListIP()
        {
            modelCode = string.Empty;
            modelName = string.Empty;
            plantCode = string.Empty;
            isActive = string.Empty;
        }
    }
}
