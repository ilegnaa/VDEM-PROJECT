using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemMappingMaster;
using System.Collections.Generic;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.CheckItemMappingMaster
{
    public class GetCheckItemBasedOnAreaBL : BusinessLogicBC
    {
        public GetCheckItemBasedOnAreaBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch a list of CheckItems based on Area.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItems based on Area</returns>
        public int GetCheckItemBasedOnArea(ref GetCheckItemBasedOnAreaIP ip, ref GetCheckItemBasedOnAreaOP op)
        {
            
            List<TB_M_INSP_CHECKITEM> tmpCheckItem = new List<TB_M_INSP_CHECKITEM>();
            whereCondition = " Where PK_ID_VEHICLE_AREA = '" + ip.areaPkId  + "' and PK_ID_MODEL_CODE = '" +ip.modelcd + "' and IS_ACTIVE = 1 order by VEHICLE_INSPECTION_CHECK_ITEM ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.checkItemList = new List<TB_M_INSP_CHECKITEM>(tmpCheckItem);


            if (tmpCheckItem.Count > 0)
            {
                string CheckPkId = string.Join(",", tmpCheckItem.Select(x => x.PK_ID).ToArray());
                decimal[] CheckArray = tmpCheckItem.Select(x => x.PK_ID).ToArray();

                List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmCheckItemGrOpAbnormal = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
                whereCondition = " Where PK_ID_INSP_CHEKITEM in ( " + CheckPkId + " )";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmCheckItemGrOpAbnormal);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                for (var i = 0; i < CheckArray.Length; i++)
                {
                    bool IsPresent = tmCheckItemGrOpAbnormal.Any(cus => cus.PK_ID_INSP_CHEKITEM == CheckArray[i]);

                    if (IsPresent == false)
                    {
                        op.checkItemList.RemoveAll(x => x.PK_ID == CheckArray[i]);
                    }
                }
                for (int i = 0; i < tmpCheckItem.Count; i++)
                {
                    List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmCheckItemGrOpAbnormal1 = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
                    whereCondition = " WHERE PK_ID_INSP_CHEKITEM = " + tmpCheckItem[i].PK_ID  +"AND IS_ACTIVE=1"; ;

                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmCheckItemGrOpAbnormal1);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    List<TB_M_PROCESS_AB_COND_MAP> tmpCommunication = new List<TB_M_PROCESS_AB_COND_MAP>();
                    
                    var vhmsAbnormalConditions = tmCheckItemGrOpAbnormal1.Where(x => x.IS_VHMS == true).ToList();


                    whereCondition = " WHERE PK_ID_CHECK_ITEM = " + tmpCheckItem[i].PK_ID +
                                     " AND IS_PROBLEM_SOURCE = 1 AND IS_ACTIVE=1";

                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCommunication);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    foreach (var abnormalCondition in vhmsAbnormalConditions)
                    {
                        var filteredComm = tmpCommunication
                        .Where(x =>
                            x.PK_ID_ABNORMAL_CONDITION == abnormalCondition.PK_ID_ABNORMAL_CONDITION)
                        .ToList();
                       
                        if (filteredComm.Count == 0 )
                        {
                            op.checkItemList.RemoveAll(x => x.PK_ID == abnormalCondition.PK_ID_INSP_CHEKITEM);
                           
                        }
                    }
                }

            }

            return rc;
        }
    }
}
