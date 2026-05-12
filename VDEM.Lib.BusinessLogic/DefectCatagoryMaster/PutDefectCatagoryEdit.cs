using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectCatagoryMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.DefectCatagoryMaster
{
    public class PutDefectCatagoryEditBL : BusinessLogicBC
    {
        public PutDefectCatagoryEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a defectCatagory master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectCatagoryEdit(ref PutDefectCatagoryEditIP ip, ref PutDefectCatagoryEditOP op)
        {
            
            if (ip.defectCatagoryMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.defectCatagoryMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_DEFECT_CATAGORY_MASTER> tmpdefectCatagory = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.defectCatagoryMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpdefectCatagory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpdefectCatagory.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.defectCatagoryMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpdefectCatagory[0].IS_ACTIVE != ip.defectCatagoryMaster.IS_ACTIVE)
            {
                if (ip.defectCatagoryMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpSpecCodition from TB_M_SPEC_CONDITION where PK_ID_DEFECT_CATEGORY = " + ip.defectCatagoryMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpCheckAbnormalConMap from TB_M_CHKITEM_GR_ABNORML_CON_MAP where PK_ID_DEFECT_CATEGORY = " + ip.defectCatagoryMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpVehDefectH from TB_R_VEH_DEFECT_H where PK_ID_DEFECT_CATAGORY = " + ip.defectCatagoryMaster.PK_ID);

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
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpSpecCodition"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", spec condition";
                            }
                            else
                            {
                                op.returnMessage = "This defect category is referenced to spec condition";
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
                                op.returnMessage = "This defect category is referenced to abnormal groups";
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
                                op.returnMessage = "This defect category is referenced to transacation";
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

            if (ip.defectCatagoryMaster.DEFECT_CATAGORY_CODE != tmpdefectCatagory[0].DEFECT_CATAGORY_CODE)
            {
                List<TB_M_DEFECT_CATAGORY_MASTER> tmp = new List<TB_M_DEFECT_CATAGORY_MASTER>();
                whereCondition = " Where DEFECT_CATAGORY_CODE = '" + ip.defectCatagoryMaster.DEFECT_CATAGORY_CODE + "' AND PK_ID_PLANT = " + ip.defectCatagoryMaster.PK_ID_PLANT;
                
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

            if (ip.defectCatagoryMaster.DEFECT_CATAGORY_NAME.ToUpper() != tmpdefectCatagory[0].DEFECT_CATAGORY_NAME.ToUpper())
            {
                List<TB_M_DEFECT_CATAGORY_MASTER> tmp = new List<TB_M_DEFECT_CATAGORY_MASTER>();
                whereCondition = " Where DEFECT_CATAGORY_NAME = '" + ip.defectCatagoryMaster.DEFECT_CATAGORY_NAME + "' AND PK_ID_PLANT = " + ip.defectCatagoryMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Categor Name";
                    return -1;
                }
            }
            tmpdefectCatagory[0].PK_ID_PLANT = ip.defectCatagoryMaster.PK_ID_PLANT;
            tmpdefectCatagory[0].DEFECT_CATAGORY_CODE = ip.defectCatagoryMaster.DEFECT_CATAGORY_CODE;
            tmpdefectCatagory[0].DEFECT_CATAGORY_NAME = ip.defectCatagoryMaster.DEFECT_CATAGORY_NAME;
            tmpdefectCatagory[0].IS_ACTIVE = ip.defectCatagoryMaster.IS_ACTIVE;
            tmpdefectCatagory[0].UPDATE_BY = ip.defectCatagoryMaster.UPDATE_BY;
            tmpdefectCatagory[0].UPDATE_DATE = DateTime.Now;
            rc = dbc.Save(ref errorMessage, ref tmpdefectCatagory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.defectCatagoryMaster = tmpdefectCatagory[0];

            return rc;
        }
    }
}
