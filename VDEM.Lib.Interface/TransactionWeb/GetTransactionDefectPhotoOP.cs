using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetTransactionDefectPhotoOP : OutputDto
    {
        [DataMember]
        public string defectImage { get; set; }

        [DataMember]
        public bool isPhotoGrid { get; set; }

        [DataMember]
        public List<TB_M_INSP_CHECKITEM_PHOTOGRID> checkitemGrid { get; set; }

        public GetTransactionDefectPhotoOP()
        {
            defectImage = string.Empty;
            isPhotoGrid = false;
            checkitemGrid = new List<TB_M_INSP_CHECKITEM_PHOTOGRID>();
        }
    }
}
