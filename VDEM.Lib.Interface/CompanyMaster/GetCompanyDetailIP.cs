using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CompanyMaster
{
    [DataContract]
    public class GetCompanyDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetCompanyDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
