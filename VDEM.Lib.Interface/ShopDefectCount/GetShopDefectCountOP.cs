using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
namespace VDEM.Lib.Interface.ShopDefectCount
{
    [DataContract]
    public class GetShopDefectCountOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SHOP_DEFECT_COUNT> tB_M_SHOP_DEFECT_COUNT { get; set; }
        [DataMember]
        public bool isAPIResponseValid { get; set; }


        public GetShopDefectCountOP()
        {
            isAPIResponseValid = false;


        }
    }
}
