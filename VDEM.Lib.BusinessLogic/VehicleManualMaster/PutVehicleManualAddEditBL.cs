using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleManualMaster;
using System.Collections.Generic;
using System;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.VehicleManualMaster
{
    public class PutVehicleManualAddEditBL : BusinessLogicBC
    {
        public PutVehicleManualAddEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to add or edit Vehicle Manual master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutVehicleManualAddEdit(ref PutVehicleManualAddEditIP ip, ref PutVehicleManualAddEditOP op)
        {

            List<TB_M_MANUAL_SFX_MAP> tmpAddList = new List<TB_M_MANUAL_SFX_MAP>();
            List<TB_M_MANUAL_SFX_MAP> tmpEditList = new List<TB_M_MANUAL_SFX_MAP>();

            tmpAddList = ip.vehManualMaster.Where(a => a.PK_ID == 0).ToList();
            tmpEditList = ip.vehManualMaster.Where(a => a.PK_ID > 0).ToList();


            if (ip != null && ip.deletedRecords != null && ip.deletedRecords.Count > 0)
            {
                for (int i = 0; i < ip.deletedRecords.Count; i++)
                {
                    TB_M_MANUAL_SFX_MAP tmpMap = new TB_M_MANUAL_SFX_MAP();
                    string mapCondition = "where PK_ID in (" + ip.deletedRecords[i].PK_ID + ")";
                    rc = dbc.Select(ref errorMessage, mapCondition, ref tmpMap);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    string updateQuery = "UPDATE TB_M_MANUAL_SFX_MAP SET IS_ACTIVE = 0 WHERE PK_ID in ( " + ip.deletedRecords[i].PK_ID + " )";
                    rc = dbc.ExecuteSql(ref errorMessage, updateQuery);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    TB_M_PLANT_MASTER tmpPlant = new TB_M_PLANT_MASTER();
                    string cond = "where PK_ID = " + tmpMap.PK_ID_PLANT;
                    rc = dbc.Select(ref errorMessage, cond, ref tmpPlant);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    string syncQuery = $"INSERT INTO TB_M_PROCESS_MASTER_SYNC VALUES('{updateQuery}', 'TB_M_MANUAL_SFX_MAP', 0, '', '', '{tmpPlant.PLANT_CD}', '',NULL,NULL,NULL)";
                    rc = dbc.ExecuteSql(ref errorMessage, syncQuery);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    op.returnValue = 1;
                    //return rc;
                }
            }

            if (tmpAddList.Count > 0)
            {
                for (int i = 0; i < tmpAddList.Count; i++)
                {
                    string matchCondition = $"WHERE PK_ID_PLANT = {tmpAddList[i].PK_ID_PLANT} " +
                                            $"AND PK_ID_MODEL = {tmpAddList[i].PK_ID_MODEL} " +
                                            $"AND PK_ID_KATASHIKI = {tmpAddList[i].PK_ID_KATASHIKI} " +
                                            $"AND PK_ID_SUFFIX = {tmpAddList[i].PK_ID_SUFFIX} " +
                                            $"AND VEHICLE_MANUAL_CODE = '{tmpAddList[i].VEHICLE_MANUAL_CODE}' " +
                                            $"AND IS_ACTIVE = 0";

                    List<TB_M_MANUAL_SFX_MAP> existingInactiveRecords = new List<TB_M_MANUAL_SFX_MAP>();
                    rc = dbc.Select(ref errorMessage, matchCondition, ref existingInactiveRecords);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (existingInactiveRecords.Count == 1)
                    {
                        var inactiveRecord = existingInactiveRecords[0];
                        inactiveRecord.IS_ACTIVE = true;
                        inactiveRecord.UPDATE_DATE = DateTime.Now;
                        inactiveRecord.UPDATE_BY = tmpAddList[i].UPDATE_BY;

                        rc = dbc.Save(ref errorMessage, ref existingInactiveRecords);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                    }
                    else
                    {
                        tmpAddList[i].CREATED_DATE = DateTime.Now;
                        tmpAddList[i].UPDATE_DATE = DateTime.Now;
                        tmpAddList[i].IS_ACTIVE = true;

                        List<TB_M_MANUAL_SFX_MAP> tmpManualAdd = new List<TB_M_MANUAL_SFX_MAP> { tmpAddList[i] };

                        rc = dbc.Save(ref errorMessage, ref tmpManualAdd);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                    }
                }
            }
            
            if (tmpEditList.Count > 0)
            {
                for (int i = 0; i < tmpEditList.Count; i++)
                {
                    List<TB_M_MANUAL_SFX_MAP> tmpManualEdit = new List<TB_M_MANUAL_SFX_MAP>();
                    whereCondition = "WHERE PK_ID = " + tmpEditList[i].PK_ID.ToString();
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpManualEdit);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (tmpManualEdit.Count != 1)
                    {
                        op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + tmpEditList[i].PK_ID.ToString();
                        op.returnValue = -2;
                        log.Error("Error: " + op.returnMessage);
                        return -2;
                    }

                    tmpManualEdit[0].PK_ID_PLANT = tmpEditList[i].PK_ID_PLANT;
                    tmpManualEdit[0].PK_ID_MODEL = tmpEditList[i].PK_ID_MODEL;
                    tmpManualEdit[0].PK_ID_KATASHIKI = tmpEditList[i].PK_ID_KATASHIKI;
                    tmpManualEdit[0].PK_ID_SUFFIX = tmpEditList[i].PK_ID_SUFFIX;
                    tmpManualEdit[0].VEHICLE_MANUAL_CODE = tmpEditList[i].VEHICLE_MANUAL_CODE;
                    tmpManualEdit[0].IS_ACTIVE = true;
                    tmpManualEdit[0].UPDATE_BY = tmpEditList[i].UPDATE_BY;
                    tmpManualEdit[0].UPDATE_DATE = DateTime.Now;

                    rc = dbc.Save(ref errorMessage, ref tmpManualEdit);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
            }
            return rc;
        }
    }
}
