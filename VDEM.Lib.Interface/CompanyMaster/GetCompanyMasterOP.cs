using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CompanyMaster
{
    [DataContract]
    public class GetCompanyMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_COMPANY_MASTER> companyMaster { get; set; }

        public GetCompanyMasterOP()
        {
            companyMaster = new List<TB_M_COMPANY_MASTER>();
        }
    }
}
