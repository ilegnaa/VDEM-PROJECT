using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ModelColorMaster;
using System.Collections.Generic;
using System;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.ModelColorMaster
{
    public class PutModelColorAddEditBL : BusinessLogicBC
    {
        public PutModelColorAddEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to add or edit modal color master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutModelColorAddEdit(ref PutModelColorAddEditIP ip, ref PutModelColorAddEditOP op)
        {

            List<TB_M_MODEL_COLOR> tmpAddList = new List<TB_M_MODEL_COLOR>();
            List<TB_M_MODEL_COLOR> tmpEditList = new List<TB_M_MODEL_COLOR>();

            tmpAddList = ip.modelColorMaster.Where(a => a.PK_ID == 0).ToList();
            tmpEditList = ip.modelColorMaster.Where(a => a.PK_ID > 0).ToList();

            if (ip != null && ip.deletedRecords != null && ip.deletedRecords.Count > 0)
            {

                for (int i = 0; i < ip.deletedRecords.Count; i++)
                {
                    TB_M_MODEL_COLOR tmp = new TB_M_MODEL_COLOR();
                    string con = "where PK_ID in (" + ip.deletedRecords[i].PK_ID + ")";
                    log.Info("whereCondition :  " + con);
                    rc = dbc.Select(ref errorMessage, con, ref tmp);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    TB_M_PLANT_MASTER tmpPlant = new TB_M_PLANT_MASTER();
                    string cond = "where PK_ID = " + tmp.PK_ID_PLANT;
                    log.Info("whereCondition :  " + cond);
                    rc = dbc.Select(ref errorMessage, cond, ref tmpPlant);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    string updateQuery = $"UPDATE TB_M_MODEL_COLOR SET IS_ACTIVE = 0 WHERE PK_ID in ( " + ip.deletedRecords[i].PK_ID + " )";
                    string Condition = "INSERT INTO TB_M_PROCESS_MASTER_SYNC VALUES('" + updateQuery + "','TB_M_MODEL_COLOR',0,'','','" + tmpPlant.PLANT_CD + "','',NULL,NULL,NULL)";

                    rc = dbc.ExecuteSql(ref errorMessage, updateQuery);
                    rc = dbc.ExecuteSql(ref errorMessage, Condition);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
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
                                            $"AND VEHICLE_COLOR_CODE = '{tmpAddList[i].VEHICLE_COLOR_CODE}' " +
                                            $"AND IS_ACTIVE = 0";

                    List<TB_M_MODEL_COLOR> existingInactiveRecords = new List<TB_M_MODEL_COLOR>();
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

                        List<TB_M_MODEL_COLOR> newRecordList = new List<TB_M_MODEL_COLOR> { tmpAddList[i] };
                        rc = dbc.Save(ref errorMessage, ref newRecordList);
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
                    List<TB_M_MODEL_COLOR> tmpColorEdit = new List<TB_M_MODEL_COLOR>();
                    whereCondition = "WHERE PK_ID = " + tmpEditList[i].PK_ID.ToString();
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpColorEdit);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (tmpColorEdit.Count != 1)
                    {
                        op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + tmpEditList[i].PK_ID.ToString();
                        op.returnValue = -2;
                        log.Error("Error: " + op.returnMessage);
                        return -2;
                    }

                    tmpColorEdit[0].PK_ID_PLANT = tmpEditList[i].PK_ID_PLANT;
                    tmpColorEdit[0].PK_ID_MODEL = tmpEditList[i].PK_ID_MODEL;
                    tmpColorEdit[0].PK_ID_KATASHIKI = tmpEditList[i].PK_ID_KATASHIKI;
                    tmpColorEdit[0].PK_ID_SUFFIX = tmpEditList[i].PK_ID_SUFFIX;
                    tmpColorEdit[0].VEHICLE_COLOR_CODE = tmpEditList[i].VEHICLE_COLOR_CODE;
                    tmpColorEdit[0].IS_ACTIVE = true;
                    tmpColorEdit[0].UPDATE_BY = tmpEditList[i].UPDATE_BY;
                    tmpColorEdit[0].UPDATE_DATE = DateTime.Now;

                    rc = dbc.Save(ref errorMessage, ref tmpColorEdit);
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
