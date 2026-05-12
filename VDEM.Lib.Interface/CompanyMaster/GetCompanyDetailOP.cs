using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CompanyMaster
{
    [DataContract]
    public class GetCompanyDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_COMPANY_MASTER companyDetail { get; set; }

        [DataMember]
        public List<TB_M_COMPANY_MASTER> companyMaster { get; set; }

        public GetCompanyDetailOP()
        {
            companyDetail = new TB_M_COMPANY_MASTER();
            companyMaster = new List<TB_M_COMPANY_MASTER>();
        }
    }
}
