using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.KatashikiMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.KatashikiMaster
{
    public class PutKatashikiEditBL : BusinessLogicBC
    {
        public PutKatashikiEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a katashiki master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutKatashikiEdit(ref PutKatashikiEditIP ip, ref PutKatashikiEditOP op)
        {
            
            if (ip.katashikiMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.katashikiMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_KATASHIKI_MASTER> tmpKatashiki = new List<TB_M_KATASHIKI_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.katashikiMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpKatashiki);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpKatashiki.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.katashikiMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpKatashiki[0].IS_ACTIVE != ip.katashikiMaster.IS_ACTIVE)
            {
                if (ip.katashikiMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpSuffix from TB_M_SUFFIX_MASTER where PK_ID_KATASHIKI = " + ip.katashikiMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpModelClr from TB_M_MODEL_COLOR where PK_ID_KATASHIKI = " + ip.katashikiMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpCheckMap from TB_M_CHECK_ITEM_SFX_PR_MAP where PK_ID_KATASHIKI = " + ip.katashikiMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecMap from TB_M_SPEC_CHECKLIST_MAPPING where PK_ID_KATASHIKI = " + ip.katashikiMaster.PK_ID + " and IS_ACTIVE = 1");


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
                        bool isReturn = false;
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpSuffix"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Suffix";
                            }
                            else
                            {
                                op.returnMessage = "This Katashiki is referenced to Suffix";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpModelClr"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Model Color";
                            }
                            else
                            {
                                op.returnMessage = "This Katashiki is referenced to model color";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpCheckMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Check item mapping";
                            }
                            else
                            {
                                op.returnMessage = "This Katashiki is referenced to Check item mapping";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table4"].Rows[0]["tmpSpecMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Spec item mapping";
                            }
                            else
                            {
                                op.returnMessage = "This Katashiki is referenced to Spec item mapping";
                            }
                        }
                        if (isReturn == true)
                        {
                            op.returnValue = -9;
                            return -1;
                        }
                    }
                }
            }

            if (ip.katashikiMaster.KATASHIKI_CD != tmpKatashiki[0].KATASHIKI_CD)
            {
                List<TB_M_KATASHIKI_MASTER> tmp = new List<TB_M_KATASHIKI_MASTER>();
                whereCondition = " Where KATASHIKI_CD = '" + ip.katashikiMaster.KATASHIKI_CD + "'";
                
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
                    return -1;
                }
            }

            tmpKatashiki[0].PK_ID_PLANT = ip.katashikiMaster.PK_ID_PLANT;
            tmpKatashiki[0].PK_ID_MODEL = ip.katashikiMaster.PK_ID_MODEL;
            tmpKatashiki[0].KATASHIKI_CD = ip.katashikiMaster.KATASHIKI_CD;
            //tmpKatashiki[0].PK_ID_ENGINE_TYPE = ip.katashikiMaster.PK_ID_ENGINE_TYPE;
            //tmpKatashiki[0].PK_ID_BRAND_NAME = ip.katashikiMaster.PK_ID_BRAND_NAME;
            //tmpKatashiki[0].PK_ID_TRANSMISSION_TYPE = ip.katashikiMaster.PK_ID_TRANSMISSION_TYPE;
            //tmpKatashiki[0].PK_ID_DRIVE_TYPE = ip.katashikiMaster.PK_ID_DRIVE_TYPE;
            //tmpKatashiki[0].PK_ID_HANDLE_TYPE = ip.katashikiMaster.PK_ID_HANDLE_TYPE;
            //tmpKatashiki[0].PK_ID_FUEL_TYPE = ip.katashikiMaster.PK_ID_FUEL_TYPE;
            //tmpKatashiki[0].PK_ID_GRADE_TYPE = ip.katashikiMaster.PK_ID_GRADE_TYPE;
            //tmpKatashiki[0].PK_ID_DESTINATION = ip.katashikiMaster.PK_ID_DESTINATION;
            //tmpKatashiki[0].PK_ID_EMISSION_TYPE = ip.katashikiMaster.PK_ID_EMISSION_TYPE;
            tmpKatashiki[0].DATA_SOURCE = ip.katashikiMaster.DATA_SOURCE;
            tmpKatashiki[0].UPLOAD_FILE_PATH = "";
            tmpKatashiki[0].DATA_SOURCE = "M";
            tmpKatashiki[0].IS_ACTIVE = ip.katashikiMaster.IS_ACTIVE;
            tmpKatashiki[0].UPDATE_BY = ip.katashikiMaster.UPDATE_BY;
            tmpKatashiki[0].UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpKatashiki);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.katashikiMaster = tmpKatashiki[0];

            return rc;
        }
    }
}
