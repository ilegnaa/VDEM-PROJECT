using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SuffixMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.SuffixMaster
{
    public class PutSuffixEditBL : BusinessLogicBC
    {
        public PutSuffixEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Suffix master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSuffixEdit(ref PutSuffixEditIP ip, ref PutSuffixEditOP op)
        {
            
            if (ip.suffixMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.suffixMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_SUFFIX_MASTER> tmpSuffix = new List<TB_M_SUFFIX_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.suffixMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSuffix.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.suffixMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            if (tmpSuffix[0].IS_ACTIVE != ip.suffixMaster.IS_ACTIVE)
            {
                if (ip.suffixMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpModelClr from TB_M_MODEL_COLOR where PK_ID_SUFFIX = " + ip.suffixMaster.PK_ID + " and IS_ACTIVE = 1 AND VEHICLE_COLOR_CODE <>'NO COLOR' ");
                    QuerLists.Add("select Count(*) as tmpCheckMap from TB_M_CHECK_ITEM_SFX_PR_MAP where PK_ID_SUFFIX = " + ip.suffixMaster.PK_ID + " and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL");
                    QuerLists.Add("select Count(*) as tmpSpecMap from TB_M_SPEC_CHECKLIST_MAPPING where PK_ID_SUFFIX = " + ip.suffixMaster.PK_ID + " and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL");
                    QuerLists.Add("select Count(*) as tmpManualMap from TB_M_MANUAL_SFX_MAP where PK_ID_SUFFIX = " + ip.suffixMaster.PK_ID + " and IS_ACTIVE = 1 ");
                    QuerLists.Add("select Count(*) as tmpSubMap from TB_M_SUB_ASSEMBLY_SFX_MAP where PK_ID_SUFFIX = " + ip.suffixMaster.PK_ID + " and IS_ACTIVE = 1 ");


                    rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }

                    if (tmpData.Tables.Count > 0)
                    {
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpModelClr"]) > 0)
                        {
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Model Color";
                            }
                            else
                            {
                                op.returnMessage = "This Suffix is referenced to Model Color";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpCheckMap"]) > 0)
                        {
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Check item mapping";
                            }
                            else
                            {
                                op.returnMessage = "This Suffix is referenced to Check item mapping";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpSpecMap"]) > 0)
                        {
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", spec item mapping";
                            }
                            else
                            {
                                op.returnMessage = "This Suffix is referenced to spec item mapping";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table4"].Rows[0]["tmpManualMap"]) > 0)
                        {
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", manual mapping";
                            }
                            else
                            {
                                op.returnMessage = "This Suffix is referenced to manual mapping";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table5"].Rows[0]["tmpSubMap"]) > 0)
                        {
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", sub assembly mapping";
                            }
                            else
                            {
                                op.returnMessage = "This Suffix is referenced to sub assembly mapping";
                            }
                        }
                        if (!string.IsNullOrEmpty(op.returnMessage))
                        {
                            op.returnValue = -9;
                            return -1;
                        }
                    }
                }

            }
            if (ip.suffixMaster.VEHICLE_SUFFIX_CODE != tmpSuffix[0].VEHICLE_SUFFIX_CODE)
            {
                List<TB_M_SUFFIX_MASTER> tmp = new List<TB_M_SUFFIX_MASTER>();
                whereCondition = " Where VEHICLE_SUFFIX_CODE = '" + ip.suffixMaster.VEHICLE_SUFFIX_CODE + "'";
                
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmp.Count > 0)
                {
                    op.returnValue = -5;
                    op.returnMessage = "Duplicate Code Entry";
                    log.Error("Error: " + op.returnMessage);
                    return -1;
                }
            }

            tmpSuffix[0].PK_ID_PLANT = ip.suffixMaster.PK_ID_PLANT;
            tmpSuffix[0].PK_ID_MODEL = ip.suffixMaster.PK_ID_MODEL;
            tmpSuffix[0].PK_ID_KATASHIKI = ip.suffixMaster.PK_ID_KATASHIKI;
            tmpSuffix[0].VEHICLE_SUFFIX_CODE = ip.suffixMaster.VEHICLE_SUFFIX_CODE;
            tmpSuffix[0].VEHICLE_SUFFIX_QR_CODE = "qr";
            tmpSuffix[0].PK_ID_SEAT_TYPE = ip.suffixMaster.PK_ID_SEAT_TYPE;
            tmpSuffix[0].PK_ID_ENGINE_TYPE = ip.suffixMaster.PK_ID_ENGINE_TYPE;
            tmpSuffix[0].PK_ID_BRAND_NAME = ip.suffixMaster.PK_ID_BRAND_NAME;
            tmpSuffix[0].PK_ID_TRANSMISSION_TYPE = ip.suffixMaster.PK_ID_TRANSMISSION_TYPE;
            tmpSuffix[0].PK_ID_DRIVE_TYPE = ip.suffixMaster.PK_ID_DRIVE_TYPE;
            tmpSuffix[0].PK_ID_HANDLE_TYPE = ip.suffixMaster.PK_ID_HANDLE_TYPE;
            tmpSuffix[0].PK_ID_FUEL_TYPE = ip.suffixMaster.PK_ID_FUEL_TYPE;
            tmpSuffix[0].PK_ID_GRADE_TYPE = ip.suffixMaster.PK_ID_GRADE_TYPE;
            tmpSuffix[0].PK_ID_DESTINATION = ip.suffixMaster.PK_ID_DESTINATION;
            tmpSuffix[0].PK_ID_EMISSION_TYPE = ip.suffixMaster.PK_ID_EMISSION_TYPE;
            tmpSuffix[0].IS_ACTIVE = ip.suffixMaster.IS_ACTIVE;
            tmpSuffix[0].UPDATE_BY = ip.suffixMaster.UPDATE_BY;
            tmpSuffix[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.suffixMaster = tmpSuffix[0];

            return rc;
        }
    }
}
