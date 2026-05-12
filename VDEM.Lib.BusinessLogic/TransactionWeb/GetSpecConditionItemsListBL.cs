using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class GetSpecConditionItemsListBL : BusinessLogicBC
    {
        public GetSpecConditionItemsListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch SpecCondition Items data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing pecCondition Items data</returns>
        public int GetSpecConditionItemsList(ref GetSpecConditionItemsListIP ip, ref GetSpecConditionItemsListOP op)
        {

            TB_M_SPEC_CHECKLIST_MAPPING tmpSpecItemMap = new TB_M_SPEC_CHECKLIST_MAPPING();
            whereCondition = "where PK_ID = " + ip.specMapID;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecItemMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSpecItemMap.PK_ID != 0)
            {
                TB_M_SCHEDULE tmpSchedule = new TB_M_SCHEDULE();
                whereCondition = "where PK_ID = " + tmpSpecItemMap.START_SCHEDULE_PK_ID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSchedule);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.applicableSchedule = tmpSchedule;

                TB_M_SPEC_CHECKLIST_MASTER tmpSpecItem = new TB_M_SPEC_CHECKLIST_MASTER();
                whereCondition = "where PK_ID = " + tmpSpecItemMap.PK_ID_SPEC_CHECK_ITEM;

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecItem);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<TB_M_SPEC_CONDITION> tmpSpecCondition = new List<TB_M_SPEC_CONDITION>();
                whereCondition = " Where PK_ID_SPEC_CHECKITEM = " + tmpSpecItemMap.PK_ID_SPEC_CHECK_ITEM;

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCondition);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmpSpecItem.PART_SCAN_FLAG == true)
                {
                    var items = tmpSpecCondition.Where(x => x.PK_ID == tmpSpecItemMap.PK_ID_STANDARD_SPEC).ToList();
                    tmpSpecCondition = items;
                }

                foreach (TB_M_SPEC_CONDITION item in tmpSpecCondition)
                {
                    SpecConditions specCon = new SpecConditions();
                    specCon.pkId = item.PK_ID;
                    specCon.pkId_Spec = item.PK_ID_SPEC_CHECKITEM;
                    specCon.specItemMapkId = tmpSpecItemMap.PK_ID;
                    specCon.specConditionName = item.SPEC_CONDITION;
                    specCon.specConStdId = tmpSpecItemMap.PK_ID_STANDARD_SPEC;
                    if (tmpSpecItem.GALC_FLAG == true)
                    {
                        specCon.isGalc = tmpSpecItem.GALC_FLAG;
                        specCon.galcCondition = tmpSpecItem.GALC_STD_FIELD;
                        specCon.isGalcMultiple = tmpSpecItem.GALC_IS_MULTIPLE;
                    }
                    if (tmpSpecItem.PART_SCAN_FLAG == true)
                    {
                        specCon.isPartScan = tmpSpecItem.PART_SCAN_FLAG;
                        specCon.stdCondition = item.STANDARD_CONDITION;
                        specCon.selectCondition1 = item.CONDITION;
                        specCon.selectCondition2 = item.COND_1;
                        specCon.fromToValue = item.STD_CONDITION_RANGE;
                        specCon.fromToValue1 = item.STD_COND_RANGE_1;
                        specCon.fromToValue2 = item.STD_COND_RANGE_2;
                    }
                    if (!string.IsNullOrWhiteSpace(item.PHOTO_PATH)) 
                    {
                        System.IO.FileInfo syncFile = new System.IO.FileInfo(item.PHOTO_PATH);
                        if (syncFile.Exists)
                        {
                            byte[] filebyteArr = System.IO.File.ReadAllBytes(item.PHOTO_PATH);
                            specCon.specConditionPhoto = Convert.ToBase64String(filebyteArr);
                        }
                    }
                    op.specCondition.Add(specCon);
                }
            }

            return rc;
        }
    }
}
