using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.MfgProcessCategory
{
    [DataContract]
    public class GetMfgProcessCatListForDownloadOP : OutputDto
    {
        [DataMember]
        public List<MfgProcessCat> mfgProcessCatMaster { get; set; }

      

        public GetMfgProcessCatListForDownloadOP()
        {
            mfgProcessCatMaster = new List<MfgProcessCat>();
            
        }
    }

    public class MfgProcessCat
    {
        public string slNo { get; set; }
        public string plantName { get; set; }
        public string divisionName { get; set; }
        public string mfgProcessCatCode { get; set; }
        public string mfgProcessCatName { get; set; }
        public string Active { get; set; }
        public MfgProcessCat()
        {
            slNo = string.Empty;
            plantName = string.Empty;
            divisionName = string.Empty;
            mfgProcessCatName = string.Empty;
            mfgProcessCatCode = string.Empty;
            Active = string.Empty;
        }
    }
}
