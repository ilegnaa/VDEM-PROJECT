using DocumentFormat.OpenXml.Office2019.Drawing.Model3D;
using DocumentFormat.OpenXml.Vml.Office;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.ScheduleMap;

namespace VDEM.Lib.BusinessLogic.ScheduleMap
{
    public class PutScheduleMapEditBL : BusinessLogicBC
    {
        public PutScheduleMapEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a Edit division.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// 
        public int PutScheduleMapEdit(ref PutScheduleMapEditIP ip, ref PutScheduleMapEditOP op)
        {
            if (ip.schedulemappingData.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.schedulemappingData.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_SCHEDULE> tmpSch = new List<TB_M_SCHEDULE>();
            whereCondition = "WHERE PK_ID = " + ip.schedulemappingData.PK_ID.ToString();

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSch);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSch.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.schedulemappingData.PK_ID.ToString();
                op.returnValue = -2;
                log.Error("Error: " + op.returnMessage);
                return -2;
            }

            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.schedulemappingData.PK_ID_PROCESS.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                log.Error("Error: " + errorMessage);
                return rc;
            }
            List<TB_M_MODEL_MASTER> tmpModel = new List<TB_M_MODEL_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.schedulemappingData.PK_ID_MODEL.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                log.Error("Error: " + errorMessage);
                return rc;
            }

            TB_M_SCHEDULE tmpSc2 = new TB_M_SCHEDULE();
            whereCondition = "WHERE PK_ID = (SELECT MAX(PK_ID) FROM TB_M_SCHEDULE WHERE PK_ID_MODEL = " + ip.schedulemappingData.PK_ID_MODEL + " AND PK_ID_PROCESS = " + ip.schedulemappingData.PK_ID_PROCESS + " AND IS_ACTIVE=1 AND PK_ID < " + ip.schedulemappingData.PK_ID.ToString() + ") ";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSc2);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<VW_R_VEHICLE> vehicle = new List<VW_R_VEHICLE>();
            if (!string.IsNullOrWhiteSpace(ip.VehicleVin))
            {

                whereCondition = $"WHERE VIN = '{ip.VehicleVin.Replace("'", "''")}'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref vehicle);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    log.Error("Error: " + errorMessage);
                    return rc;
                }
                if (vehicle.Count == 0)
                {
                    op.returnMessage = "Entered Vehicle Data Not Found(Verify H0 Entry)";
                    op.returnValue = -2;
                    log.Error("Error: " + op.returnMessage);
                    return -2;
                }

                List<TB_R_VEH_PR_SCAN_HIST> vehicleScanList = new List<TB_R_VEH_PR_SCAN_HIST>();
                whereCondition = $"WHERE PK_ID_VEHICLE = {vehicle[0].PK_ID} AND PK_ID_PROCESS = {ip.schedulemappingData.PK_ID_PROCESS}";
                rc = dbc.Select(ref errorMessage, whereCondition, ref vehicleScanList);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    log.Error("Error: " + errorMessage);
                    return rc;
                }

                if (vehicleScanList.Count > 0)
                {
                    op.returnMessage = $"Entered Vehicle has Passed the Inspection Process ({tmpProcess[0].PROCESS_NAME})";
                    op.returnValue = -2;
                    log.Error("Error: " + op.returnMessage);
                    return -2;
                }

                if (!string.IsNullOrWhiteSpace(vehicle[0].MODEL_CD))
                {
                    string modelCdCleaned = vehicle[0].MODEL_CD.Replace("-", "")  
                                            .Replace(" ", "").Trim().ToLower();

                    List<TB_M_KATASHIKI_MASTER> katList = new List<TB_M_KATASHIKI_MASTER>();
                    whereCondition = $"WHERE LOWER(LTRIM(RTRIM(KATASHIKI_CD))) = '{modelCdCleaned}'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref katList);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        log.Error("Error: " + errorMessage);
                        return rc;
                    }

                    if (katList.Count > 0)
                    {
                        var kat = katList[0];

                        List<TB_M_SUFFIX_MASTER> suffixList = new List<TB_M_SUFFIX_MASTER>();
                        whereCondition = $"WHERE VEHICLE_SUFFIX_CODE = '{vehicle[0].SUFFIX_CD}' AND PK_ID_KATASHIKI = {kat.PK_ID}";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref suffixList);
                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            log.Error("Error: " + errorMessage);
                            return rc;
                        }

                        if (suffixList.Count > 0)
                        {
                            var modelsuffix = suffixList[0];

                            if (modelsuffix.PK_ID_MODEL != ip.schedulemappingData.PK_ID_MODEL)
                            {
                                op.returnMessage = $"Entered Vehicle doesn't belong to ({tmpModel[0].MODEL_NAME}) model";
                                op.returnValue = -2;
                                log.Error("Error: " + op.returnMessage);
                                return -2;
                            }
                        }

                    }
                }

                if (vehicle[0].KAKU_STATUS == true || vehicle[0].GALC_RO_DATE.HasValue)
                {
                    op.returnMessage = "Entered vehicle KAKU is completed.";
                    op.returnValue = -2;
                    log.Error("Error: " + op.returnMessage);
                    return -2;
                }
                if (tmpSc2.PK_ID>0 && vehicle[0].PK_ID <= tmpSc2.PK_ID_VEHICLE)
                {
                    op.returnMessage = "Enter VIN must be the successor of the previous schedule's implemented VIN";
                    op.returnValue = -2;
                    log.Error("Error: " + op.returnMessage);
                    return -2;
                }

            }
            List<VW_R_SUBASSEMBLY> subAssembly = new List<VW_R_SUBASSEMBLY>();
            if (!string.IsNullOrWhiteSpace(ip.SubAssemblyPart))
            {

                whereCondition = $"WHERE SUB_ASSEMBLY_PART_NUMBER = '{ip.SubAssemblyPart.Replace("'", "''")}'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref subAssembly);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    log.Error("Error: " + errorMessage);
                    return rc;
                }
                if (subAssembly.Count == 0)
                {
                    op.returnMessage = "Entered Sub Assembly Data Not Found";
                    op.returnValue = -2;
                    log.Error("Error: " + op.returnMessage);
                    return -2;
                }

                List<VW_R_VEH_PR_SCAN_HIST> subAssemblyScanList = new List<VW_R_VEH_PR_SCAN_HIST>();
                whereCondition = $"WHERE PK_ID_SUBASSEMBLY = {subAssembly[0].PK_ID} AND PK_ID_PROCESS = {ip.schedulemappingData.PK_ID_PROCESS}";
                rc = dbc.Select(ref errorMessage, whereCondition, ref subAssemblyScanList);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    log.Error("Error: " + errorMessage);
                    return rc;
                }

                if (subAssemblyScanList.Count > 0)
                {
                    op.returnMessage = $"Entered Sub Assembly Part has Passed the Inspection Process ({tmpProcess[0].PROCESS_NAME})";
                    op.returnValue = -2;
                    log.Error("Error: " + op.returnMessage);
                    return -2;
                }

                if (!string.IsNullOrWhiteSpace(ip.VehicleVin) &&!string.IsNullOrWhiteSpace(vehicle[0].MODEL_CD))
                {
                    string modelCdCleaned = subAssembly[0].KATASHIKI_CD.Replace("-", "")
                                            .Replace(" ", "").Trim().ToLower();

                    List<TB_M_KATASHIKI_MASTER> katList = new List<TB_M_KATASHIKI_MASTER>();
                    whereCondition = $"WHERE LOWER(LTRIM(RTRIM(KATASHIKI_CD))) = '{modelCdCleaned}'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref katList);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        log.Error("Error: " + errorMessage);
                        return rc;
                    }

                    if (katList.Count > 0)
                    {
                        var kat = katList[0];

                        List<TB_M_SUFFIX_MASTER> suffixList = new List<TB_M_SUFFIX_MASTER>();
                        whereCondition = $"WHERE VEHICLE_SUFFIX_CODE = '{subAssembly[0].SUFFIX_CD}' AND PK_ID_KATASHIKI = {kat.PK_ID}";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref suffixList);
                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            log.Error("Error: " + errorMessage);
                            return rc;
                        }

                        if (suffixList.Count > 0)
                        {
                            var modelsuffix = suffixList[0];

                            if (modelsuffix.PK_ID_MODEL != ip.schedulemappingData.PK_ID_MODEL)
                            {
                                op.returnMessage = $"Entered Sub Assembly doesn't belong to ({tmpModel[0].MODEL_NAME}) model";
                                op.returnValue = -2;
                                log.Error("Error: " + op.returnMessage);
                                return -2;
                            }
                        }

                    }
                }

                if (subAssembly[0].PK_ID_VEHICLE>0)
                {
                    op.returnMessage = "The Entered sub-assembly has already been docked to a vin.";
                    op.returnValue = -2;
                    log.Error("Error: " + op.returnMessage);
                    return -2;
                }
                if (tmpSc2.PK_ID > 0 && subAssembly[0].PK_ID <= tmpSc2.PK_ID_SUBASSY)
                {
                    op.returnMessage = "Enter part number must be the successor of the previous schedule's implemented part number";
                    op.returnValue = -2;
                    log.Error("Error: " + op.returnMessage);
                    return -2;
                }

            }
            if(ip.schedulemappingData.MOBILE_SYNCH_DATETIME != null) { 
                tmpSch[0].PK_ID_PLANT = ip.schedulemappingData.PK_ID_PLANT;
                tmpSch[0].PK_ID_DIVISION = ip.schedulemappingData.PK_ID_DIVISION;
                tmpSch[0].PK_ID_PROCESS = ip.schedulemappingData.PK_ID_PROCESS;
                tmpSch[0].PK_ID_MODEL = ip.schedulemappingData.PK_ID_MODEL;
                tmpSch[0].SCHEDULE_YEAR = ip.schedulemappingData.SCHEDULE_YEAR;
                tmpSch[0].SCHEDULE_SEQUENCE = ip.schedulemappingData.SCHEDULE_SEQUENCE;
                tmpSch[0].MOBILE_SYNCH_DATETIME = ip.schedulemappingData.MOBILE_SYNCH_DATETIME;
                tmpSch[0].SCHEDULE_IMPLIMENT_DATE = ip.schedulemappingData.SCHEDULE_IMPLIMENT_DATE;
                tmpSch[0].SCHEDULE_IMPLIMENT_TIME = ip.schedulemappingData.SCHEDULE_IMPLIMENT_TIME;
                //tmpSch[0].PK_ID_VEHICLE = ip.schedulemappingData.PK_ID_VEHICLE;
                if (vehicle.Count > 0 && vehicle[0].PK_ID != 0)
                {
                    tmpSch[0].PK_ID_VEHICLE = vehicle[0].PK_ID;
                }
                else
                {
                    tmpSch[0].PK_ID_VEHICLE = null;
                }
                if (subAssembly.Count > 0 && subAssembly[0].PK_ID != 0)
                {
                    tmpSch[0].PK_ID_SUBASSY = subAssembly[0].PK_ID;
                }
                else
                {
                    tmpSch[0].PK_ID_SUBASSY = null;
                }

                //tmpSch[0].PK_ID_SUBASSY = ip.schedulemappingData.PK_ID_SUBASSY;
                tmpSch[0].IS_ACTIVE = ip.schedulemappingData.IS_ACTIVE;
            }
            tmpSch[0].SCHEDULE_DESCRIPTION = ip.schedulemappingData.SCHEDULE_DESCRIPTION;
            tmpSch[0].UPDATE_BY = ip.schedulemappingData.UPDATE_BY;
            tmpSch[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpSch);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.schedulemappingData = tmpSch[0];

            return rc;
        }
    }
}