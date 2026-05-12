using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AbnormalityConditionMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.AbnormalityConditionMaster
{
    public class PutAbnormalityConditionEditBL : BusinessLogicBC
    {
        public PutAbnormalityConditionEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a abnormal group master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutAbnormalityConditionEdit(ref PutAbnormalityConditionEditIP ip, ref PutAbnormalityConditionEditOP op)
        {
            

            if (ip.abnormalityConditionMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.abnormalityConditionMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_ABNORMAL_CONDITION> tmpAbnormalCondition = new List<TB_M_ABNORMAL_CONDITION>();
            whereCondition = "WHERE PK_ID = " + ip.abnormalityConditionMaster.PK_ID.ToString();
            

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbnormalCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpAbnormalCondition.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.abnormalityConditionMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpAbnormalCondition[0].IS_ACTIVE != ip.abnormalityConditionMaster.IS_ACTIVE)
            {
                if (ip.abnormalityConditionMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpAbnormalConMap from TB_M_CHKITEM_GR_ABNORML_CON_MAP where PK_ID_ABNORMAL_CONDITION = " + ip.abnormalityConditionMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpDefectH from TB_R_VEH_DEFECT_H where PK_ID_CONDITION = " + ip.abnormalityConditionMaster.PK_ID);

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpAbnormalConMap"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Abnormal groups mapping";
                            }
                            else
                            {
                                op.returnMessage = "This abnormal condition is referenced to Abnormal groups mapping";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpDefectH"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", transaction";
                            }
                            else
                            {
                                op.returnMessage = "This abnoraml condition is referenced to transaction";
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

            if (ip.abnormalityConditionMaster.ABNORMAL_CONDITION_CD != tmpAbnormalCondition[0].ABNORMAL_CONDITION_CD)
            {
                List<TB_M_ABNORMAL_CONDITION> tmp = new List<TB_M_ABNORMAL_CONDITION>();
                whereCondition = " Where ABNORMAL_CONDITION_CD = '" + ip.abnormalityConditionMaster.ABNORMAL_CONDITION_CD + "' AND PK_ID_PLANT = " + ip.abnormalityConditionMaster.PK_ID_PLANT;
                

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

            if (ip.abnormalityConditionMaster.ABNORMAL_CONDITION_NAME.ToUpper() != tmpAbnormalCondition[0].ABNORMAL_CONDITION_NAME.ToUpper())
            {
                List<TB_M_ABNORMAL_CONDITION> tmp = new List<TB_M_ABNORMAL_CONDITION>();
                whereCondition = " Where ABNORMAL_CONDITION_NAME = '" + ip.abnormalityConditionMaster.ABNORMAL_CONDITION_NAME + "' AND PK_ID_PLANT = " + ip.abnormalityConditionMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Abnormality Condition Name";
                    return -1;
                }
            }
            tmpAbnormalCondition[0].PK_ID_PLANT = ip.abnormalityConditionMaster.PK_ID_PLANT;
            //tmpAbnormalCondition[0].PK_ID_DIVISION = ip.abnormalityConditionMaster.PK_ID_DIVISION;
            tmpAbnormalCondition[0].ABNORMAL_CONDITION_CD = ip.abnormalityConditionMaster.ABNORMAL_CONDITION_CD;
            tmpAbnormalCondition[0].ABNORMAL_CONDITION_NAME = ip.abnormalityConditionMaster.ABNORMAL_CONDITION_NAME;
            tmpAbnormalCondition[0].PK_ID_GROUP = ip.abnormalityConditionMaster.PK_ID_GROUP;
            tmpAbnormalCondition[0].IS_ACTIVE = ip.abnormalityConditionMaster.IS_ACTIVE;
            tmpAbnormalCondition[0].UPDATE_BY = ip.abnormalityConditionMaster.UPDATE_BY;
            tmpAbnormalCondition[0].UPDATE_DATE = DateTime.Now;
            log.Info("SavingObject :  " + Serialize(tmpAbnormalCondition));
            rc = dbc.Save(ref errorMessage, ref tmpAbnormalCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.abnormalityConditionMaster = tmpAbnormalCondition[0];

            return rc;
        }
    }
}
