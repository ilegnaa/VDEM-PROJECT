using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using System.Collections.Generic;
using VDEM.Lib.Interface.SpecCheckItemFamily;
using System.Linq;
using System;
using System.Text.RegularExpressions;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemFamily
{
    public class GetSpecCheckItemFamilyMasterBL : BusinessLogicBC
    {
        public GetSpecCheckItemFamilyMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch company master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing company master data</returns>
        public int GetSpecCheckItemFamilyMaster(ref GetSpecCheckItemFamilyMasterIP ip, ref GetSpecCheckItemFamilyMasterOP op)
        {
            List<TB_M_MODEL_MASTER> tmpModel = new List<TB_M_MODEL_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by MODEL_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.modelMaster = tmpModel;

            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PLANT_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;

            List<TB_M_SPECITEM_FAMILY> tmpSpec = new List<TB_M_SPECITEM_FAMILY>();
            whereCondition = " Where PK_ID > 0 and  IS_ACTIVE = 1 order by FAMILY_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpec);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specFamilyMaster = tmpSpec;

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineMaster = tmpLine;

            List<TB_M_SUFFIX_MASTER> tmpSuffix = new List<TB_M_SUFFIX_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by VEHICLE_SUFFIX_CODE ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_MANUAL_SFX_MAP> tmpMan = new List<TB_M_MANUAL_SFX_MAP>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by VEHICLE_MANUAL_CODE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMan);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            foreach (var item in tmpMan)
            {
                item.VEHICLE_MANUAL_CODE = tmpSuffix.FirstOrDefault(x => x.PK_ID == item.PK_ID_SUFFIX).VEHICLE_SUFFIX_CODE + item.VEHICLE_MANUAL_CODE;
            }

            op.suffixMaster = tmpMan.OrderBy(x => x.VEHICLE_MANUAL_CODE).Distinct().ToList();

            return rc;
        }

        public int GetSpecCheckItemMaster(ref GetSpecCheckItemFamilyMasterIP ip, ref GetSpecCheckItemFamilyMasterOP op)
        {
            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpec = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = "WHERE PK_ID_MODEL_CODE = " + ip.modelid + " AND PART_SCAN_FLAG = 1 order by SPEC_CHECK_ITEM_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpec);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSpec.Count == 0)
            {
                return rc;
            }

            List<TB_M_SPEC_CONDITION> tempSpecCon = new List<TB_M_SPEC_CONDITION>();
            string tempCon = string.Join(",", tmpSpec.Select(x => x.PK_ID).ToArray());
            whereCondition = "where PK_ID_SPEC_CHECKITEM IN (" + tempCon + ") AND CONDITION = 'OR' OR COND_1 = 'OR'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tempSpecCon);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<decimal> presentIDS = tempSpecCon.Select(x => x.PK_ID_SPEC_CHECKITEM).Distinct().ToList();
            tmpSpec = tmpSpec.Where(t => presentIDS.Contains(t.PK_ID)).ToList();
            if (tmpSpec.Count == 0)
            {
                return rc;
            }
            string specCheckItem = string.Join(",", tmpSpec.Select(x => x.PK_ID));

            List<TB_M_SPEC_CHECKLIST_MAPPING> tmpSpecMapping = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            var manList = string.Join(",", ip.manSuffixMaster.Select(x => x.PK_ID).Distinct());
            whereCondition = "WHERE IS_ACTIVE = 1 AND PK_ID_MODEL = " + ip.modelid + " AND PK_ID_SPEC_CHECK_ITEM IN (" + specCheckItem + ") AND PK_ID_MANUAL IN (" + manList + ")";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecMapping);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            var groupList = tmpSpecMapping.GroupBy(x => new { x.PK_ID_MANUAL, x.PK_ID_SPEC_CHECK_ITEM })
                              .Select(c => new
                              {
                                  PK_ID_MANUAL = c.Key.PK_ID_MANUAL,
                                  PK_ID_SPEC_CHECK_ITEM = c.Key.PK_ID_SPEC_CHECK_ITEM
                              }).ToList();

            List<decimal> specIds = new List<decimal>();

            if (ip.manSuffixMaster.Count == 1)
            {
                specIds = groupList.GroupBy(t => t.PK_ID_SPEC_CHECK_ITEM).ToList().Select(x => x.Key).ToList();
            }
            else if (ip.manSuffixMaster.Count > 1)
            {
                var groups = groupList.GroupBy(x => x.PK_ID_MANUAL).OrderBy(g=>g.Count()).First();
                var specListforloop = groupList.Where(x => x.PK_ID_MANUAL == groups.Key).ToList();
                var manualList = ip.manSuffixMaster.Select(x => x.PK_ID).Distinct().ToList();
                int manCount = manualList.Count();

                foreach (var item1 in specListforloop)
                {
                    int incremnet = 0;

                    foreach (var item2 in manualList)
                    {
                        var resultobtained = groupList.Any(x => x.PK_ID_MANUAL == item2 && x.PK_ID_SPEC_CHECK_ITEM == item1.PK_ID_SPEC_CHECK_ITEM);
                        if (resultobtained) incremnet = incremnet + 1;
                    }
                    if (manCount == incremnet) specIds.Add(item1.PK_ID_SPEC_CHECK_ITEM);
                }
            }

            tmpSpec = tmpSpec.Where(x => specIds.Contains(x.PK_ID)).ToList();

            List<TB_M_SPECITEM_FAMILY> tmpFamily = new List<TB_M_SPECITEM_FAMILY>();
            string inputValues = string.Join(",", ip.manSuffixMaster.Select(x => $"'{x.VEHICLE_MANUAL_CODE}'"));
            whereCondition = "WHERE IS_ACTIVE = 1 AND PK_ID_MODEL = " + ip.modelid + " AND SUFFIX_NAME IN (" + inputValues + ")";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpFamily);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<decimal> specfamIds = tmpFamily.Select(x => x.PK_ID_SPECITEM).Distinct().ToList();
            op.specCheckItemMaster = tmpSpec.Where(x => !specfamIds.Contains(x.PK_ID)).ToList();

            return rc;
        }
    }
}
