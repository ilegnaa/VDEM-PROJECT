using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMaster
{
    public class PutSpecCheckItemEditBL : BusinessLogicBC
    {
        public PutSpecCheckItemEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a SpecCheckItem master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecCheckItemEdit(ref PutSpecCheckItemEditIP ip, ref PutSpecCheckItemEditOP op)
        {

            if (ip.specCheckItemMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.specCheckItemMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecCheckItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.specCheckItemMaster.PK_ID.ToString();

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSpecCheckItem.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.specCheckItemMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            if (tmpSpecCheckItem[0].IS_ACTIVE != ip.specCheckItemMaster.IS_ACTIVE)
            {
                if (ip.specCheckItemMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpSpecMap from TB_M_SPEC_CHECKLIST_MAPPING where PK_ID_SPEC_CHECK_ITEM = " + ip.specCheckItemMaster.PK_ID + " and IS_ACTIVE = 1 AND END_SCHEDULE_PK_ID IS NULL");
                    //QuerLists.Add("select Count(*) as tmpSpecCondition from TB_M_SPEC_CONDITION where PK_ID_SPEC_CHECKITEM = " + ip.specCheckItemMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = op.returnMessage + ", Mapping";
                            }
                            else
                            {
                                op.returnMessage = "This Spec item is referenced to mapping";
                            }
                        }
                        //if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpSpecCondition"]) > 0)
                        //{
                        //    isReturn = true;
                        //    if (op.returnMessage != null)
                        //    {
                        //        op.returnMessage = op.returnMessage + ", Spec Condition";
                        //    }
                        //    else
                        //    {
                        //        op.returnMessage = "This Spec item is referenced to Spec Condition";
                        //    }
                        //}
                        if (isReturn == true)
                        {
                            op.returnValue = -9;
                            return -1;
                        }
                    }
                }
            }
                

            if (ip.specCheckItemMaster.SPEC_CHECK_ITEM_NAME.ToUpper() != tmpSpecCheckItem[0].SPEC_CHECK_ITEM_NAME.ToUpper())
            {
                List<TB_M_SPEC_CHECKLIST_MASTER> tmp = new List<TB_M_SPEC_CHECKLIST_MASTER>();
                whereCondition = " Where SPEC_CHECK_ITEM_NAME = '" + ip.specCheckItemMaster.SPEC_CHECK_ITEM_NAME + "' and PK_ID_MODEL_CODE = " + ip.specCheckItemMaster.PK_ID_MODEL_CODE + "";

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

            bool isVHMS = tmpSpecCheckItem[0].IS_VHMS ?? false;


            tmpSpecCheckItem[0].PK_ID_PLANT = ip.specCheckItemMaster.PK_ID_PLANT;
            tmpSpecCheckItem[0].PK_ID_DIVISION = ip.specCheckItemMaster.PK_ID_DIVISION;
            tmpSpecCheckItem[0].PK_ID_DEPARTMENT = ip.specCheckItemMaster.PK_ID_DEPARTMENT;
            tmpSpecCheckItem[0].PK_ID_INSPECTION_LINE = ip.specCheckItemMaster.PK_ID_INSPECTION_LINE;
            tmpSpecCheckItem[0].PK_ID_MODEL_CODE = ip.specCheckItemMaster.PK_ID_MODEL_CODE;
            tmpSpecCheckItem[0].PK_ID_VEHICLE_AREA = ip.specCheckItemMaster.PK_ID_VEHICLE_AREA;
            tmpSpecCheckItem[0].PK_ID_AREA_MAIN = ip.specCheckItemMaster.PK_ID_AREA_MAIN;
            tmpSpecCheckItem[0].PK_ID_INSPECTION_METHOD = ip.specCheckItemMaster.PK_ID_INSPECTION_METHOD;
            tmpSpecCheckItem[0].PK_ID_INSPECTION_FREQUENCY = ip.specCheckItemMaster.PK_ID_INSPECTION_FREQUENCY;
            tmpSpecCheckItem[0].PK_ID_DEFECT_RANK = ip.specCheckItemMaster.PK_ID_DEFECT_RANK;
            tmpSpecCheckItem[0].PK_ID_DEFECT_PRIORITY = ip.specCheckItemMaster.PK_ID_DEFECT_PRIORITY;
            tmpSpecCheckItem[0].PK_ID_DEFECT_RESPONSIBILITY = ip.specCheckItemMaster.PK_ID_DEFECT_RESPONSIBILITY;
            tmpSpecCheckItem[0].PK_ID_VEHICLE_ZONE = ip.specCheckItemMaster.PK_ID_VEHICLE_ZONE;
            tmpSpecCheckItem[0].PK_ID_VEHICLE_SYSTEM = ip.specCheckItemMaster.PK_ID_VEHICLE_SYSTEM;
            tmpSpecCheckItem[0].PK_ID_VEHICLE_FUNCTION = ip.specCheckItemMaster.PK_ID_VEHICLE_FUNCTION;
            tmpSpecCheckItem[0].PK_ID_RE_INSPECTION_LOCATION = ip.specCheckItemMaster.PK_ID_RE_INSPECTION_LOCATION;
            tmpSpecCheckItem[0].SPEC_CHECK_ITEM_NAME = ip.specCheckItemMaster.SPEC_CHECK_ITEM_NAME;
            tmpSpecCheckItem[0].CVIS_NO = ip.specCheckItemMaster.CVIS_NO;
            tmpSpecCheckItem[0].MANUFACTURING_LINE = ip.specCheckItemMaster.MANUFACTURING_LINE;
            tmpSpecCheckItem[0].MANUFACTURING_PROCESS = ip.specCheckItemMaster.MANUFACTURING_PROCESS;
            tmpSpecCheckItem[0].MANUFACTURING_PROCESS_CATEGORY = string.Empty;
            tmpSpecCheckItem[0].PK_ID_MANUFACTURING_PROCESS_CATEGORY = ip.specCheckItemMaster.PK_ID_MANUFACTURING_PROCESS_CATEGORY;
            tmpSpecCheckItem[0].TEBA = ip.specCheckItemMaster.TEBA;
            tmpSpecCheckItem[0].JKK = ip.specCheckItemMaster.JKK;
            tmpSpecCheckItem[0].WISNO = ip.specCheckItemMaster.WISNO;
            tmpSpecCheckItem[0].REMARKS = ip.specCheckItemMaster.REMARKS;
            tmpSpecCheckItem[0].GALC_STD_FIELD = ip.specCheckItemMaster.GALC_STD_FIELD;
            tmpSpecCheckItem[0].GALC_FLAG = ip.specCheckItemMaster.GALC_FLAG;
            tmpSpecCheckItem[0].GALC_IS_MULTIPLE = ip.specCheckItemMaster.GALC_IS_MULTIPLE;
            tmpSpecCheckItem[0].SOURCETYPE = ip.specCheckItemMaster.SOURCETYPE;
            tmpSpecCheckItem[0].IS_ACTIVE = ip.specCheckItemMaster.IS_ACTIVE;
            tmpSpecCheckItem[0].IS_VHMS = ip.specCheckItemMaster.IS_VHMS;
            tmpSpecCheckItem[0].PART_SCAN_FLAG = ip.specCheckItemMaster.PART_SCAN_FLAG;
            tmpSpecCheckItem[0].PK_ID_SPEC_ELEMENT = ip.specCheckItemMaster.PK_ID_SPEC_ELEMENT;
            tmpSpecCheckItem[0].UPDATE_BY = ip.specCheckItemMaster.UPDATE_BY;
            tmpSpecCheckItem[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpSpecCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.specCheckItemMaster = tmpSpecCheckItem[0];

            if (ip.specCheckItemMaster.IS_VHMS != isVHMS)
            {
                List<string> updateQuery = new List<string>();

                string InsertQry = @"UPDATE TB_M_SPEC_CONDITION SET IS_VHMS = {1}, UPDATE_BY = '{2}', UPDATE_DATE = GETDATE() where PK_ID_SPEC_CHECKITEM = {0} AND SPEC_CONDITION <> 'Out Of Spec' ";

                List<string> param = new List<string>();
                param.Add(ip.specCheckItemMaster.PK_ID.ToString());
                param.Add(ip.specCheckItemMaster.IS_VHMS.HasValue ? (ip.specCheckItemMaster.IS_VHMS.Value ? "1" : "0") : "0");
                param.Add(ip.specCheckItemMaster.UPDATE_BY.ToString());

                InsertQry = string.Format(InsertQry, param.ToArray());
                updateQuery.Add(InsertQry);

                rc = dbc.ExecuteSql(ref errorMessage, updateQuery);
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
