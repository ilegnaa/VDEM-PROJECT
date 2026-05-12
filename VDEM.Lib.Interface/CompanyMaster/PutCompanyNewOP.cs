using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CompanyMaster
{
    [DataContract]
    public class PutCompanyNewOP : OutputDto
    {
        [DataMember]
        public TB_M_COMPANY_MASTER companyMaster { get; set; }

        public PutCompanyNewOP()
        {
            companyMaster = new TB_M_COMPANY_MASTER();
        }
    }
}
