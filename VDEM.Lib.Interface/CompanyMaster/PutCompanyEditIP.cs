using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CompanyMaster
{
    [DataContract]
    public class PutCompanyEditIP : InputDto
    {
        [DataMember]
        public TB_M_COMPANY_MASTER companyMaster { get; set; }

        public PutCompanyEditIP()
        {
            companyMaster = new TB_M_COMPANY_MASTER();
        }
    }
}
