using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectPriorityMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.DefectPriorityMaster
{
    public class PutDefectPriorityEditBL : BusinessLogicBC
    {
        public PutDefectPriorityEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a plant master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectPriorityEdit(ref PutDefectPriorityEditIP ip, ref PutDefectPriorityEditOP op)
        {
            
            if (ip.defectPriorityMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.defectPriorityMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_DEFECT_PRIORITY_MASTER> tmpDefectPriority = new List<TB_M_DEFECT_PRIORITY_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.defectPriorityMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectPriority);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpDefectPriority.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.defectPriorityMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpDefectPriority[0].IS_ACTIVE != ip.defectPriorityMaster.IS_ACTIVE)
            {
                if (ip.defectPriorityMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpCheckItem from TB_M_INSP_CHECKITEM where PK_ID_DEFECT_PRIORITY = " + ip.defectPriorityMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_DEFECT_PRIORITY = " + ip.defectPriorityMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpVehDefectH from TB_R_VEH_DEFECT_H where PK_ID_DEFECT_PROIRITY = " + ip.defectPriorityMaster.PK_ID);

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
                                op.returnMessage = "This defect priority is referenced to Check Item";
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
                                op.returnMessage = "This defect priority is referenced to Spec Item";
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
                                op.returnMessage = "This defect priority is referenced to transacation";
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

            if (ip.defectPriorityMaster.DEFECT_PRIORITY_CODE != tmpDefectPriority[0].DEFECT_PRIORITY_CODE)
            {
                List<TB_M_DEFECT_PRIORITY_MASTER> tmp = new List<TB_M_DEFECT_PRIORITY_MASTER>();
                whereCondition = " Where DEFECT_PRIORITY_CODE = '" + ip.defectPriorityMaster.DEFECT_PRIORITY_CODE + "' AND PK_ID_PLANT = " + ip.defectPriorityMaster.PK_ID_PLANT;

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

            if (ip.defectPriorityMaster.DEFECT_PRIORITY_NAME.ToUpper() != tmpDefectPriority[0].DEFECT_PRIORITY_NAME.ToUpper())
            {
                List<TB_M_DEFECT_PRIORITY_MASTER> tmp = new List<TB_M_DEFECT_PRIORITY_MASTER>();
                whereCondition = " Where DEFECT_PRIORITY_NAME = '" + ip.defectPriorityMaster.DEFECT_PRIORITY_NAME + "' AND PK_ID_PLANT = " + ip.defectPriorityMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Priority Name";
                    return -1;
                }
            }

            if (ip.defectPriorityMaster.DISPLAY_SEQUENCE != tmpDefectPriority[0].DISPLAY_SEQUENCE)
            {
                List<TB_M_DEFECT_PRIORITY_MASTER> tmp = new List<TB_M_DEFECT_PRIORITY_MASTER>();
                whereCondition = " Where DISPLAY_SEQUENCE = " + ip.defectPriorityMaster.DISPLAY_SEQUENCE + " AND PK_ID_PLANT = " + ip.defectPriorityMaster.PK_ID_PLANT;
                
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
            tmpDefectPriority[0].PK_ID_PLANT = ip.defectPriorityMaster.PK_ID_PLANT;
            tmpDefectPriority[0].DEFECT_PRIORITY_CODE = ip.defectPriorityMaster.DEFECT_PRIORITY_CODE;
            tmpDefectPriority[0].DEFECT_PRIORITY_NAME = ip.defectPriorityMaster.DEFECT_PRIORITY_NAME;
            tmpDefectPriority[0].DISPLAY_SEQUENCE = ip.defectPriorityMaster.DISPLAY_SEQUENCE;
            tmpDefectPriority[0].IS_ACTIVE = ip.defectPriorityMaster.IS_ACTIVE;
            tmpDefectPriority[0].UPDATE_BY = ip.defectPriorityMaster.UPDATE_BY;
            tmpDefectPriority[0].UPDATE_DATE = DateTime.Now;
            if (!string.IsNullOrEmpty(ip.photoFile))
            {
                string oTempFilePath = string.Empty;
                oTempFilePath = ip.defPriorImagePath + tmpDefectPriority[0].PK_ID + "_defPr" + ".jpg";
                if ((System.IO.File.Exists(oTempFilePath)))
                {
                    System.IO.File.Delete(op.defectPriorityMaster.PK_ID + "_defPr" + ".jpg");
                }
                byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                System.IO.File.WriteAllBytes(oTempFilePath, imgarr);
                tmpDefectPriority[0].PHOTO_PATH = ip.defPriorImagePath + tmpDefectPriority[0].PK_ID + "_defPr" + ".jpg";
            }

            rc = dbc.Save(ref errorMessage, ref tmpDefectPriority);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.defectPriorityMaster = tmpDefectPriority[0];

           

            return rc;
        }
    }
}
