using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspectionFrequencyMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.InspectionFrequencyMaster
{
    public class PutInspectionFreqEditBL : BusinessLogicBC
    {
        public PutInspectionFreqEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Inspection Location Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutInspectionFreqEdit(ref PutInspectionFreqEditIP ip, ref PutInspectionFreqEditOP op)
        {
            
            if (ip.inspectionFreqMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.inspectionFreqMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_INSPECTION_FREQ_MASTER> tmpInspectionFreqMaster = new List<TB_M_INSPECTION_FREQ_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.inspectionFreqMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspectionFreqMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpInspectionFreqMaster.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.inspectionFreqMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }
            if (tmpInspectionFreqMaster[0].IS_ACTIVE != ip.inspectionFreqMaster.IS_ACTIVE)
            {
                if (ip.inspectionFreqMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpCheckItem from TB_M_INSP_CHECKITEM where PK_ID_INSPECTION_FREQUENCY = " + ip.inspectionFreqMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_INSPECTION_FREQUENCY = " + ip.inspectionFreqMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = "This insp freq is referenced to check item";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpSpecItem"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", spec item";
                            }
                            else
                            {
                                op.returnMessage = "This insp freq is referenced to spec item";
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

            if (ip.inspectionFreqMaster.INSPECTION_FREQUENCY_CD != tmpInspectionFreqMaster[0].INSPECTION_FREQUENCY_CD)
            {
                List<TB_M_INSPECTION_FREQ_MASTER> tmp = new List<TB_M_INSPECTION_FREQ_MASTER>();
                whereCondition = " Where INSPECTION_FREQUENCY_CD = '" + ip.inspectionFreqMaster.INSPECTION_FREQUENCY_CD + "' AND PK_ID_PLANT = " + ip.inspectionFreqMaster.PK_ID_PLANT;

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

            if (ip.inspectionFreqMaster.INSPECTION_FREQUENCY_NAME.ToUpper() != tmpInspectionFreqMaster[0].INSPECTION_FREQUENCY_NAME.ToUpper())
            {
                List<TB_M_INSPECTION_FREQ_MASTER> tmp = new List<TB_M_INSPECTION_FREQ_MASTER>();
                whereCondition = " Where INSPECTION_FREQUENCY_NAME = '" + ip.inspectionFreqMaster.INSPECTION_FREQUENCY_NAME + "' AND PK_ID_PLANT = " + ip.inspectionFreqMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Insp Frequency Name";
                    return -1;
                }
            }

            tmpInspectionFreqMaster[0].PK_ID_PLANT = ip.inspectionFreqMaster.PK_ID_PLANT;
            tmpInspectionFreqMaster[0].INSPECTION_FREQUENCY_NAME = ip.inspectionFreqMaster.INSPECTION_FREQUENCY_NAME;
            tmpInspectionFreqMaster[0].INSPECTION_FREQUENCY_CD = ip.inspectionFreqMaster.INSPECTION_FREQUENCY_CD;
            tmpInspectionFreqMaster[0].IS_ACTIVE = ip.inspectionFreqMaster.IS_ACTIVE;
            tmpInspectionFreqMaster[0].UPDATE_BY = ip.inspectionFreqMaster.UPDATE_BY;
            tmpInspectionFreqMaster[0].UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpInspectionFreqMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.inspectionFreqMaster = tmpInspectionFreqMaster[0];

            return rc;
        }
    }
}
