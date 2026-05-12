using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecConditionMaster;
using System.Collections.Generic;
using System;
using System.Data;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.SpecConditionMaster
{
    public class PutSpecConditionEditBL : BusinessLogicBC
    {
        public PutSpecConditionEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a SpecCondition master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecConditionEdit(ref PutSpecConditionEditIP ip, ref PutSpecConditionEditOP op)
        {

            if (ip.specConditionMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.specConditionMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_SPEC_CONDITION> tmpSpecCondition = new List<TB_M_SPEC_CONDITION>();
            whereCondition = "WHERE PK_ID = " + ip.specConditionMaster.PK_ID.ToString();

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSpecCondition.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.specConditionMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            if (tmpSpecCondition[0].IS_ACTIVE != ip.specConditionMaster.IS_ACTIVE)
            {
                if (ip.specConditionMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpSpecMap from TB_M_SPEC_CHECKLIST_MAPPING where PK_ID_STANDARD_SPEC = " + ip.specConditionMaster.PK_ID + " and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL");
                    QuerLists.Add("select Count(*) as tmpVehDefectH from TB_R_VEH_DEFECT_H where PK_ID_SELECTED_SPEC_CON = " + ip.specConditionMaster.PK_ID);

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpSpecMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", spec mapping";
                            }
                            else
                            {
                                op.returnMessage = "This condition is referenced to spec mapping";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpVehDefectH"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", transaction";
                            }
                            else
                            {
                                op.returnMessage = "This condition is referenced to transaction";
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

            if (ip.specConditionMaster.SPEC_CONDITION.ToUpper() != tmpSpecCondition[0].SPEC_CONDITION.ToUpper())
            {
                List<TB_M_SPEC_CONDITION> tmp = new List<TB_M_SPEC_CONDITION>();
                whereCondition = " Where PK_ID_SPEC_CHECKITEM = " + ip.specConditionMaster.PK_ID_SPEC_CHECKITEM + " and SPEC_CONDITION = '" + ip.specConditionMaster.SPEC_CONDITION + "'";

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
                    op.returnMessage = "Duplicate Entry";
                    log.Error("Error: " + op.returnMessage);
                    return -1;
                }
            }

            if (ip.specConditionMaster.DISPLAY_SEQUENCE != tmpSpecCondition[0].DISPLAY_SEQUENCE)
            {
                List<TB_M_SPEC_CONDITION> tmp = new List<TB_M_SPEC_CONDITION>();
                whereCondition = " Where IS_ACTIVE=1 AND PK_ID_SPEC_CHECKITEM = " + ip.specConditionMaster.PK_ID_SPEC_CHECKITEM + " and SPEC_CONDITION <> '" + ip.specConditionMaster.SPEC_CONDITION + "' and DISPLAY_SEQUENCE = " + ip.specConditionMaster.DISPLAY_SEQUENCE;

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
                    op.returnMessage = "Duplicate Display Order";
                    log.Error("Error: " + op.returnMessage);
                    return -1;
                }
            }


            string photoPath = string.Empty;

            if (!string.IsNullOrEmpty(ip.photoFile))
            {
                string oTempFilePath = string.Empty;
                oTempFilePath = tmpSpecCondition[0].PHOTO_PATH;
                if (!string.IsNullOrEmpty(tmpSpecCondition[0].PHOTO_PATH))
                {
                    if ((System.IO.File.Exists(oTempFilePath)))
                    {
                        string[] imageName = oTempFilePath.Split('.');
                        string finalImageName = imageName[imageName.Length - 2];
                        char lastCharcter = finalImageName[finalImageName.Length - 1];
                        if (lastCharcter == 'n')
                        {
                            oTempFilePath = ip.SpecConImagePath + tmpSpecCondition[0].PK_ID + "_SpecCon_1" + ".jpg";
                            tmpSpecCondition[0].PHOTO_PATH = ip.SpecConImagePath + tmpSpecCondition[0].PK_ID + "_SpecCon_1" + ".jpg";
                        }
                        else
                        {
                            string[] imageNum = finalImageName.Split('_');
                            int num = Convert.ToInt32(imageNum[imageNum.Length - 1]);
                            int nextNum = num + 1;
                            oTempFilePath = ip.SpecConImagePath + tmpSpecCondition[0].PK_ID + "_SpecCon_" + nextNum + ".jpg";
                            tmpSpecCondition[0].PHOTO_PATH = ip.SpecConImagePath + tmpSpecCondition[0].PK_ID + "_SpecCon_" + nextNum + ".jpg";
                        }
                        byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                        System.IO.File.WriteAllBytes(oTempFilePath, imgarr);

                    }
                }
                else
                {
                    oTempFilePath = ip.SpecConImagePath + tmpSpecCondition[0].PK_ID + "_SpecCon" + ".jpg";
                    byte[] imgarr = Convert.FromBase64String(ip.photoFile);
                    System.IO.File.WriteAllBytes(oTempFilePath, imgarr);
                    tmpSpecCondition[0].PHOTO_PATH = ip.SpecConImagePath + tmpSpecCondition[0].PK_ID + "_SpecCon" + ".jpg";
                }
            }


            if (string.IsNullOrEmpty(tmpSpecCondition[0].PHOTO_PATH))
            {
                tmpSpecCondition[0].PHOTO_PATH = "";
            }

            List<TB_M_SPEC_CHECKLIST_MASTER> tmp1 = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = @"SELECT scm.PK_ID_PLANT, scm.PK_ID_DIVISION, scm.PK_ID
                   FROM TB_M_SPEC_CONDITION sc
                   JOIN TB_M_SPEC_CHECKLIST_MASTER scm ON sc.PK_ID_SPEC_CHECKITEM = scm.PK_ID
                   WHERE sc.PK_ID_SPEC_CHECKITEM = " + ip.specConditionMaster.PK_ID_SPEC_CHECKITEM;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp1);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

         
            if (tmp1.Count > 0)
            {  
                tmpSpecCondition[0].PK_ID_PLANT = tmp1[0].PK_ID_PLANT; 
                //tmpSpecCondition[0].PK_ID_DIVISION = tmp1[0].PK_ID_DIVISION;  
            }
            else
            {
                log.Error("No data found for the specified PK_ID_SPEC_CHECKITEM.");
                op.returnMessage = "No data found";
                op.returnValue = -1;
                return -1;
            }
            tmpSpecCondition[0].SPEC_CONDITION = ip.specConditionMaster.SPEC_CONDITION;
            tmpSpecCondition[0].PK_ID_SPEC_CHECKITEM = ip.specConditionMaster.PK_ID_SPEC_CHECKITEM;
            tmpSpecCondition[0].PK_ID_DEFECT_CATEGORY = ip.specConditionMaster.PK_ID_DEFECT_CATEGORY;
            tmpSpecCondition[0].DISPLAY_SEQUENCE = ip.specConditionMaster.DISPLAY_SEQUENCE;
            tmpSpecCondition[0].STANDARD_CONDITION = ip.specConditionMaster.STANDARD_CONDITION;
            tmpSpecCondition[0].CONDITION = ip.specConditionMaster.CONDITION;
            tmpSpecCondition[0].COND_1 = ip.specConditionMaster.COND_1;
            tmpSpecCondition[0].IS_ACTIVE = ip.specConditionMaster.IS_ACTIVE;
            tmpSpecCondition[0].UPDATE_BY = ip.specConditionMaster.UPDATE_BY;
            tmpSpecCondition[0].UPDATE_DATE = DateTime.Now;
            tmpSpecCondition[0].STD_CONDITION_RANGE = ip.specConditionMaster.STD_CONDITION_RANGE;
            tmpSpecCondition[0].STD_COND_RANGE_1 = ip.specConditionMaster.STD_COND_RANGE_1;
            tmpSpecCondition[0].STD_COND_RANGE_2 = ip.specConditionMaster.STD_COND_RANGE_2;
            tmpSpecCondition[0].AB_CONDITION = ip.specConditionMaster.AB_CONDITION;
            tmpSpecCondition[0].PK_ID_ABNORMAL_CONDITION = ip.specConditionMaster.PK_ID_ABNORMAL_CONDITION;
            tmpSpecCondition[0].PK_ID_PROBLEM_SRC = ip.specConditionMaster.PK_ID_PROBLEM_SRC;

            rc = dbc.Save(ref errorMessage, ref tmpSpecCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.specConditionMaster = tmpSpecCondition[0];

            if (ip.isRemove == true)

            {

                List<TB_M_PROCESS_SPEC_CONDITION_MAP> tmpmap1 = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
                whereCondition = "WHERE PK_ID_SPEC_CHECK_ITEM = '" + ip.specConditionMaster.PK_ID_SPEC_CHECKITEM.ToString() +
                      "' AND PK_ID_SPEC_CONDITION = '" + ip.specConditionMaster.PK_ID.ToString() + "'";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpmap1);

                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                var maxDate = tmpmap1.Max(x => x.UPDATE_DATE);

                foreach (var item in tmpmap1)
                {
                    if (ip.specConditionMaster.IS_ACTIVE == false && item.IS_ACTIVE)
                    {
                        item.IS_ACTIVE = false;
                        item.UPDATE_DATE = DateTime.Now;
                    }
                    else
                    {
                        if (item.UPDATE_DATE == maxDate && !item.IS_ACTIVE)
                        {
                            item.IS_ACTIVE = true;
                            item.UPDATE_DATE = DateTime.Now;
                        }
                    }
                }
                rc = dbc.Save(ref errorMessage, ref tmpmap1);

                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }


          
            return rc;
        }
    }
}
