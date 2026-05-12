using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CompanyMaster
{
    [DataContract]
    public class PutCompanyEditOP : OutputDto
    {
        [DataMember]
        public TB_M_COMPANY_MASTER companyMaster { get; set; }

        public PutCompanyEditOP()
        {
            companyMaster = new TB_M_COMPANY_MASTER();
        }
    }
}
