using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleFunctionMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.VehicleFunctionMaster
{
    public class PutVehicleFunctionEditBL : BusinessLogicBC
    {
        public PutVehicleFunctionEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Vehicle Function master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutVehicleFunctionEdit(ref PutVehicleFunctionEditIP ip, ref PutVehicleFunctionEditOP op)
        {
            
            if (ip.vehicleFunctionMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.vehicleFunctionMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_VEH_FUNCTION_MASTER> tmpVehicleFunction = new List<TB_M_VEH_FUNCTION_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.vehicleFunctionMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleFunction);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpVehicleFunction[0].IS_ACTIVE != ip.vehicleFunctionMaster.IS_ACTIVE)
            {
                if (ip.vehicleFunctionMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpCheckItem from TB_M_INSP_CHECKITEM where PK_ID_VEHICLE_FUNCTION = " + ip.vehicleFunctionMaster.PK_ID + " and IS_ACTIVE = 1");
                    QuerLists.Add("select Count(*) as tmpSpecItem from TB_M_SPEC_CHECKLIST_MASTER where PK_ID_VEHICLE_FUNCTION = " + ip.vehicleFunctionMaster.PK_ID + " and IS_ACTIVE = 1");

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
                                op.returnMessage = "This function is referenced to Check Item";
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
                                op.returnMessage = "This function is referenced to Spec Item";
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

            if (ip.vehicleFunctionMaster.VEHICLE_FUNCTION_CD != tmpVehicleFunction[0].VEHICLE_FUNCTION_CD)
            {
                List<TB_M_VEH_FUNCTION_MASTER> tmp = new List<TB_M_VEH_FUNCTION_MASTER>();
                whereCondition = " Where VEHICLE_FUNCTION_CD = '" + ip.vehicleFunctionMaster.VEHICLE_FUNCTION_CD + "' AND PK_ID_PLANT = " + ip.vehicleFunctionMaster.PK_ID_PLANT;
                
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
                    log.Error("Error: " + op.returnMessage);
                    return -1;
                }
            }

            if (ip.vehicleFunctionMaster.VEHICLE_FUNCTION_NAME.ToUpper() != tmpVehicleFunction[0].VEHICLE_FUNCTION_NAME.ToUpper())
            {
                List<TB_M_VEH_FUNCTION_MASTER> tmp = new List<TB_M_VEH_FUNCTION_MASTER>();
                whereCondition = " Where VEHICLE_FUNCTION_NAME = '" + ip.vehicleFunctionMaster.VEHICLE_FUNCTION_NAME + "' AND PK_ID_PLANT = " + ip.vehicleFunctionMaster.PK_ID_PLANT;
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
                    op.returnMessage = "Duplicate Function Name";
                    return -1;
                }
            }

            if (tmpVehicleFunction.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.vehicleFunctionMaster.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            tmpVehicleFunction[0].PK_ID_PLANT = ip.vehicleFunctionMaster.PK_ID_PLANT;
            tmpVehicleFunction[0].VEHICLE_FUNCTION_CD = ip.vehicleFunctionMaster.VEHICLE_FUNCTION_CD;
            tmpVehicleFunction[0].VEHICLE_FUNCTION_NAME = ip.vehicleFunctionMaster.VEHICLE_FUNCTION_NAME;
            tmpVehicleFunction[0].IS_ACTIVE = ip.vehicleFunctionMaster.IS_ACTIVE;
            tmpVehicleFunction[0].UPDATE_DATE = DateTime.Now;
            tmpVehicleFunction[0].UPDATE_BY = ip.vehicleFunctionMaster.UPDATE_BY;

            rc = dbc.Save(ref errorMessage, ref tmpVehicleFunction);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.vehicleFunctionMaster = tmpVehicleFunction[0];

            return rc;
        }
    }
}
