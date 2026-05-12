using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AbnormalityGroupMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.AbnormalityGroupMaster
{
    public class PutAbnormalityGroupEditBL : BusinessLogicBC
    {
        public PutAbnormalityGroupEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a abnormal group master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutAbnormalityGroupEdit(ref PutAbnormalityGroupEditIP ip, ref PutAbnormalityGroupEditOP op)
        {
            

            if (ip.abnormalityGroupMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.abnormalityGroupMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_ABNORMAL_GROUP> tmpAbnormalGroup = new List<TB_M_ABNORMAL_GROUP>();
            whereCondition = "WHERE PK_ID = " + ip.abnormalityGroupMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbnormalGroup);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpAbnormalGroup.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.abnormalityGroupMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpAbnormalGroup[0].IS_ACTIVE != ip.abnormalityGroupMaster.IS_ACTIVE)
            {
                if (ip.abnormalityGroupMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpAbnormalConMap from TB_M_CHKITEM_GR_ABNORML_CON_MAP where PK_ID_ABNORMAL_GROUP = " + ip.abnormalityGroupMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpCondition from TB_M_ABNORMAL_CONDITION where PK_ID_GROUP = " + ip.abnormalityGroupMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = "This abnormal group is referenced to Abnormal groups mapping";
                            }
                        }
                        if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpCondition"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", abnormal condiition";
                            }
                            else
                            {
                                op.returnMessage = "This abnoraml group is referenced to abnormal condiition";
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

            if (ip.abnormalityGroupMaster.ABNORMAL_GROUP_CD != tmpAbnormalGroup[0].ABNORMAL_GROUP_CD)
            {
                List<TB_M_ABNORMAL_GROUP> tmp = new List<TB_M_ABNORMAL_GROUP>();
                whereCondition = " Where ABNORMAL_GROUP_CD = '" + ip.abnormalityGroupMaster.ABNORMAL_GROUP_CD + "' AND PK_ID_PLANT = " + ip.abnormalityGroupMaster.PK_ID_PLANT;
                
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

            if (ip.abnormalityGroupMaster.ABNORMAL_GROUP_NAME.ToUpper() != tmpAbnormalGroup[0].ABNORMAL_GROUP_NAME.ToUpper())
            {
                List<TB_M_ABNORMAL_GROUP> tmp = new List<TB_M_ABNORMAL_GROUP>();
                whereCondition = " Where ABNORMAL_GROUP_NAME = '" + ip.abnormalityGroupMaster.ABNORMAL_GROUP_NAME + "' AND PK_ID_PLANT = " + ip.abnormalityGroupMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Abnormality Group Name";
                    return -1;
                }
            }
            tmpAbnormalGroup[0].PK_ID_PLANT = ip.abnormalityGroupMaster.PK_ID_PLANT;
            //tmpAbnormalGroup[0].PK_ID_DIVISION = ip.abnormalityGroupMaster.PK_ID_DIVISION;
            tmpAbnormalGroup[0].ABNORMAL_GROUP_CD = ip.abnormalityGroupMaster.ABNORMAL_GROUP_CD;
            tmpAbnormalGroup[0].ABNORMAL_GROUP_NAME = ip.abnormalityGroupMaster.ABNORMAL_GROUP_NAME;
            tmpAbnormalGroup[0].IS_ACTIVE = ip.abnormalityGroupMaster.IS_ACTIVE;
            tmpAbnormalGroup[0].UPDATE_BY = ip.abnormalityGroupMaster.UPDATE_BY;
            tmpAbnormalGroup[0].UPDATE_DATE = DateTime.Now;
            log.Info("SavingObject :  " + Serialize(tmpAbnormalGroup));
            rc = dbc.Save(ref errorMessage, ref tmpAbnormalGroup);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.abnormalityGroupMaster = tmpAbnormalGroup[0];

            return rc;
        }
    }
}
