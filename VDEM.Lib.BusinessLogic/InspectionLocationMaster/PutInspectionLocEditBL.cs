using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspectionLocationMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.InspectionLocationMaster
{
    public class PutInspectionLocEditBL : BusinessLogicBC
    {
        public PutInspectionLocEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Inspection Location Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutInspectionLocEdit(ref PutInspectionLocEditIP ip, ref PutInspectionLocEditOP op)
        {
            
            if (ip.inspectionLocMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.inspectionLocMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_RE_INSPECTION_LOC_MASTER> tmpInspectionLocMaster = new List<TB_M_RE_INSPECTION_LOC_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.inspectionLocMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspectionLocMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpInspectionLocMaster.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.inspectionLocMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpInspectionLocMaster[0].IS_ACTIVE != ip.inspectionLocMaster.IS_ACTIVE)
            {
                if (ip.inspectionLocMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpCheckItem from TB_M_INSP_CHECKITEM where PK_ID_RE_INSPECTION_LOCATION = " + ip.inspectionLocMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_RE_INSPECTION_LOCATION = " + ip.inspectionLocMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = "This Re inspection location is referenced to Check Item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpSpecItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", spec Item";
                            }
                            else
                            {
                                op.returnMessage = "This Re inspection location is referenced to spec Item";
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

            if (ip.inspectionLocMaster.RE_INSPECTION_LOC_CD != tmpInspectionLocMaster[0].RE_INSPECTION_LOC_CD)
            {
                List<TB_M_RE_INSPECTION_LOC_MASTER> tmp = new List<TB_M_RE_INSPECTION_LOC_MASTER>();
                whereCondition = " Where RE_INSPECTION_LOC_CD = '" + ip.inspectionLocMaster.RE_INSPECTION_LOC_CD + "' AND PK_ID_DIVISION = " + ip.inspectionLocMaster.PK_ID_DIVISION;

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
                    op.returnValue = -2;
                    op.returnMessage = "Duplicate Code Entry";
                    return -1;
                }
            }

            if (ip.inspectionLocMaster.RE_INSPECTION_LOC_NAME.ToUpper() != tmpInspectionLocMaster[0].RE_INSPECTION_LOC_NAME.ToUpper())
            {
                List<TB_M_RE_INSPECTION_LOC_MASTER> tmp = new List<TB_M_RE_INSPECTION_LOC_MASTER>();
                whereCondition = " Where PK_ID_DIVISION = " + ip.inspectionLocMaster.PK_ID_DIVISION + " and  RE_INSPECTION_LOC_NAME = '" + ip.inspectionLocMaster.RE_INSPECTION_LOC_NAME + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmp.Count > 0)
                {
                    op.returnValue = -3;
                    op.returnMessage = "Duplicate Re Insp Location Name";
                    return -1;
                }
            }
            tmpInspectionLocMaster[0].PK_ID_PLANT = ip.inspectionLocMaster.PK_ID_PLANT;
            tmpInspectionLocMaster[0].PK_ID_DIVISION = ip.inspectionLocMaster.PK_ID_DIVISION;
            tmpInspectionLocMaster[0].RE_INSPECTION_LOC_NAME = ip.inspectionLocMaster.RE_INSPECTION_LOC_NAME;
            tmpInspectionLocMaster[0].RE_INSPECTION_LOC_CD = ip.inspectionLocMaster.RE_INSPECTION_LOC_CD;
            tmpInspectionLocMaster[0].IS_ACTIVE = ip.inspectionLocMaster.IS_ACTIVE;
            tmpInspectionLocMaster[0].UPDATE_BY = ip.inspectionLocMaster.UPDATE_BY;
            tmpInspectionLocMaster[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpInspectionLocMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.inspectionLocMaster = tmpInspectionLocMaster[0];

            return rc;
        }
    }
}
