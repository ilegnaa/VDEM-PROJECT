using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectRankMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.DefectRankMaster
{
    public class PutDefectRankEditBL : BusinessLogicBC
    {
        public PutDefectRankEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a defectRank master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectRankEdit(ref PutDefectRankEditIP ip, ref PutDefectRankEditOP op)
        {
            
            if (ip.defectRankMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.defectRankMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_DEFECT_RANK_MASTER> tmpdefectRank = new List<TB_M_DEFECT_RANK_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.defectRankMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpdefectRank);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpdefectRank.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.defectRankMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpdefectRank[0].IS_ACTIVE != ip.defectRankMaster.IS_ACTIVE)
            {
                if (ip.defectRankMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpCheckItem from TB_M_INSP_CHECKITEM where PK_ID_DEFECT_RANK = " + ip.defectRankMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_DEFECT_RANK = " + ip.defectRankMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpVehDefectH from TB_R_VEH_DEFECT_H where PK_ID_DEFECT_RANK = " + ip.defectRankMaster.PK_ID);
                    QuerLists.Add("select Count(*) as tmpCheckAbnormalConMap from TB_M_CHKITEM_GR_ABNORML_CON_MAP where PK_ID_DEFECT_RANK = " + ip.defectRankMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = op.returnMessage + ", Check Item";
                            }
                            else
                            {
                                op.returnMessage = "This defect rank is referenced to Check Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpSpecItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Spec Item";
                            }
                            else
                            {
                                op.returnMessage = "This defect rank is referenced to Spec Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table3"].Rows[0]["tmpVehDefectH"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", transacation";
                            }
                            else
                            {
                                op.returnMessage = "This defect rank is referenced to transacation";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table4"].Rows[0]["tmpCheckAbnormalConMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", abnormal groups";
                            }
                            else
                            {
                                op.returnMessage = "This defect category is referenced to abnormal groups";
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

            if (ip.defectRankMaster.DEFECT_RANK_CODE != tmpdefectRank[0].DEFECT_RANK_CODE)
            {
                List<TB_M_DEFECT_RANK_MASTER> tmp = new List<TB_M_DEFECT_RANK_MASTER>();
                whereCondition = " Where DEFECT_RANK_CODE = '" + ip.defectRankMaster.DEFECT_RANK_CODE + "' AND PK_ID_PLANT = " + ip.defectRankMaster.PK_ID_PLANT;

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

            if (ip.defectRankMaster.DEFECT_RANK_NAME.ToUpper() != tmpdefectRank[0].DEFECT_RANK_NAME.ToUpper())
            {
                List<TB_M_DEFECT_RANK_MASTER> tmp = new List<TB_M_DEFECT_RANK_MASTER>();
                whereCondition = " Where DEFECT_RANK_NAME = '" + ip.defectRankMaster.DEFECT_RANK_NAME + "' AND PK_ID_PLANT = " + ip.defectRankMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Rank Name";
                    return -1;
                }
            }

            if (ip.defectRankMaster.DISPLAY_SEQUENCE != tmpdefectRank[0].DISPLAY_SEQUENCE)
            {
                List<TB_M_DEFECT_RANK_MASTER> tmp = new List<TB_M_DEFECT_RANK_MASTER>();
                whereCondition = " Where DISPLAY_SEQUENCE = " + ip.defectRankMaster.DISPLAY_SEQUENCE + " AND PK_ID_PLANT = " + ip.defectRankMaster.PK_ID_PLANT;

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
            tmpdefectRank[0].PK_ID_PLANT = ip.defectRankMaster.PK_ID_PLANT;
            tmpdefectRank[0].DEFECT_RANK_CODE = ip.defectRankMaster.DEFECT_RANK_CODE;
            tmpdefectRank[0].DEFECT_RANK_NAME = ip.defectRankMaster.DEFECT_RANK_NAME;
            tmpdefectRank[0].DISPLAY_SEQUENCE = ip.defectRankMaster.DISPLAY_SEQUENCE;
            tmpdefectRank[0].IS_ACTIVE = ip.defectRankMaster.IS_ACTIVE;
            tmpdefectRank[0].UPDATE_BY = ip.defectRankMaster.UPDATE_BY;
            tmpdefectRank[0].UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpdefectRank);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.defectRankMaster = tmpdefectRank[0];

            return rc;
        }
    }
}
