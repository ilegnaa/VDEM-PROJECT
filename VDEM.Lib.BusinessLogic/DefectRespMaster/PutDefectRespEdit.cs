using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectRespMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.DefectRespMaster
{
    public class PutDefectRespEditBL : BusinessLogicBC
    {
        public PutDefectRespEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a defectResp master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectRespEdit(ref PutDefectRespEditIP ip, ref PutDefectRespEditOP op)
        {
            
            if (ip.defectRespMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.defectRespMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_DEFECT_RESP_MASTER> tmpdefectResp = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.defectRespMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpdefectResp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpdefectResp.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.defectRespMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpdefectResp[0].IS_ACTIVE != ip.defectRespMaster.IS_ACTIVE)
            {
                if (ip.defectRespMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpCheckItem from TB_M_INSP_CHECKITEM where PK_ID_DEFECT_RESPONSIBILITY = " + ip.defectRespMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpCheckAbnormalConMap from TB_M_CHKITEM_GR_ABNORML_CON_MAP where PK_ID_DEFECT_RESPONSIBILITY = " + ip.defectRespMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_DEFECT_RESPONSIBILITY = " + ip.defectRespMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpDefectD from TB_R_VEH_DEFECT_D where PK_ID_RESP_SHOP = " + ip.defectRespMaster.PK_ID);
                    QuerLists.Add("select Count(*) as tmpDefectH from TB_R_VEH_DEFECT_H where PK_ID_DEFECT_RESP_SHOP = " + ip.defectRespMaster.PK_ID);
                    QuerLists.Add("select Count(*) as tmpReason from TB_M_REASON_MASTER where PK_ID_DEFECT_RESPONSIBILITY = " + ip.defectRespMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpDivision from TB_M_DIVISION_MASTER where PK_ID_DEFECT_RESP_SHOP = " + ip.defectRespMaster.PK_ID );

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpCheckItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", check item";
                            }
                            else
                            {
                                op.returnMessage = "This defect responsibility is referenced to check item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpCheckAbnormalConMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", abnormal groups";
                            }
                            else
                            {
                                op.returnMessage = "This defect responsibility is referenced to abnormal groups";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpSpecItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", spec item";
                            }
                            else
                            {
                                op.returnMessage = "This defect responsibility is referenced to spec item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table4"].Rows[0]["tmpDefectD"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", transaction";
                            }
                            else
                            {
                                op.returnMessage = "This defect responsibility is referenced to transaction";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table5"].Rows[0]["tmpDefectH"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", transaction";
                            }
                            else
                            {
                                op.returnMessage = "This defect responsibility is referenced to transaction";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table6"].Rows[0]["tmpReason"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", reason";
                            }
                            else
                            {
                                op.returnMessage = "This defect responsibility is referenced to reason";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table7"].Rows[0]["tmpDivision"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Division Indicator";
                            }
                            else
                            {
                                op.returnMessage = "This defect responsibility is referenced to Division Indicator";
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

            if (ip.defectRespMaster.DEFECT_RESP_SHOP_CD != tmpdefectResp[0].DEFECT_RESP_SHOP_CD)
            {
                List<TB_M_DEFECT_RESP_MASTER> tmp = new List<TB_M_DEFECT_RESP_MASTER>();
                whereCondition = " Where DEFECT_RESP_SHOP_CD = '" + ip.defectRespMaster.DEFECT_RESP_SHOP_CD + "' AND PK_ID_PLANT = " + ip.defectRespMaster.PK_ID_PLANT;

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

            if (ip.defectRespMaster.DEFECT_RESP_SHOP_NAME.ToUpper() != tmpdefectResp[0].DEFECT_RESP_SHOP_NAME.ToUpper())
            {
                List<TB_M_DEFECT_RESP_MASTER> tmp = new List<TB_M_DEFECT_RESP_MASTER>();
                whereCondition = " Where DEFECT_RESP_SHOP_NAME = '" + ip.defectRespMaster.DEFECT_RESP_SHOP_NAME + "' AND PK_ID_PLANT = " + ip.defectRespMaster.PK_ID_PLANT;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmp.Count > 0)
                {
                    op.returnValue = -7;
                    op.returnMessage = "Duplicate Responsibility Name";
                    return -1;
                }
            }

            if (ip.defectRespMaster.DISPLAY_SEQUENCE != tmpdefectResp[0].DISPLAY_SEQUENCE)
            {
                List<TB_M_DEFECT_RESP_MASTER> tmp = new List<TB_M_DEFECT_RESP_MASTER>();
                whereCondition = " Where DISPLAY_SEQUENCE = " + ip.defectRespMaster.DISPLAY_SEQUENCE + " AND PK_ID_PLANT = " + ip.defectRespMaster.PK_ID_PLANT;
                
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
                    op.returnValue = -6;
                    op.returnMessage = "Duplicate Sequence";
                    return -1;
                }
            }
            tmpdefectResp[0].PK_ID_PLANT = ip.defectRespMaster.PK_ID_PLANT;
            tmpdefectResp[0].DEFECT_RESP_SHOP_CD = ip.defectRespMaster.DEFECT_RESP_SHOP_CD;
            tmpdefectResp[0].DEFECT_RESP_SHOP_NAME = ip.defectRespMaster.DEFECT_RESP_SHOP_NAME;
            tmpdefectResp[0].DISPLAY_SEQUENCE = ip.defectRespMaster.DISPLAY_SEQUENCE;
            tmpdefectResp[0].IS_MAPPED = ip.defectRespMaster.IS_MAPPED;
            tmpdefectResp[0].IS_ACTIVE = ip.defectRespMaster.IS_ACTIVE;
            tmpdefectResp[0].UPDATE_BY = ip.defectRespMaster.UPDATE_BY;
            tmpdefectResp[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpdefectResp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.defectRespMaster = tmpdefectResp[0];

            return rc;
        }
    }
}
