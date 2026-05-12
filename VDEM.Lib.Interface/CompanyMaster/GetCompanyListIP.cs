using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CompanyMaster
{
    [DataContract]
    public class GetCompanyListIP : InputDto
    {
        [DataMember]
        public string companyPkId { get; set; }

        [DataMember]
        public string isActive { get; set; }

        public GetCompanyListIP()
        {
            companyPkId = string.Empty;
            isActive = string.Empty;
        }
    }
}
