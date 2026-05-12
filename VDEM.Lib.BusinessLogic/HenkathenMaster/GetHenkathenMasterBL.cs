using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkatenDetails;
using VDEM.Lib.Interface.HenkathenMaster;
using Task = System.Threading.Tasks.Task;

namespace VDEM.Lib.BusinessLogic.HenkathenMaster
{
    public class GetHenkathenMasterBL : BusinessLogicBC
    {
        public GetHenkathenMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int GetHenkathenMaster(ref GetHenkathenMasterIP ip, ref GetHenkathenMasterOP op)
        {
            List<HenkatenVehicleDetail> VehicleDetails = new List<HenkatenVehicleDetail>();

            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PLANT_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;

            List<TB_M_DIVISION_MASTER> tmpDivision = new List<TB_M_DIVISION_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DIVISION_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionMaster = tmpDivision;

            List<TB_M_LINE_MASTER> tmpLine  = new List<TB_M_LINE_MASTER>();
            whereCondition = "Where PK_ID>0 and IS_ACTIVE=1 ORDER BY DISPLAY_SEQUENCE";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineMaster = tmpLine;

            List<TB_M_GROUP_MASTER> tmpgroup = new List<TB_M_GROUP_MASTER>();
            whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpgroup);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.groupMaster = tmpgroup;

            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = "Where PK_ID>0 and IS_ACTIVE=1 ORDER BY PROCESS_CODE";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.processMaster = tmpProcess;

            List<TB_M_SHIFT_MASTER> tmpshift = new List<TB_M_SHIFT_MASTER>();
            whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpshift);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.shiftMaster = tmpshift;

            List<TB_M_HENKATHEN_CATEGORY> tmpCategory = new List<TB_M_HENKATHEN_CATEGORY>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PK_ID ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCategory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.henkathenCategory = tmpCategory;

            List<TB_M_PROCESS_GROUP_MAP> tmpprocessgroupmap = new List<TB_M_PROCESS_GROUP_MAP>();
            whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpprocessgroupmap);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }
            op.processGroupMapMaster= tmpprocessgroupmap;

            List<TB_M_DEFINED_HENKATHEN> tmppredefinedhktn = new List<TB_M_DEFINED_HENKATHEN>();
            whereCondition = "Where PK_ID>0 AND IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmppredefinedhktn);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }
            if (ip.isRequired)
            {
                var tasks = new List<Task>();
                foreach (var predefinedhktn in tmppredefinedhktn)
                {
                    if (!string.IsNullOrWhiteSpace(predefinedhktn.PHOTO_PATH))
                    {
                        //System.IO.FileInfo syncFile = new System.IO.FileInfo(predefinedhktn.PHOTO_PATH);

                        //if (syncFile.Exists)
                        //{
                        //    byte[] filebyteArr = System.IO.File.ReadAllBytes(predefinedhktn.PHOTO_PATH);
                        //    predefinedhktn.PHOTO_PATH = Convert.ToBase64String(filebyteArr);
                        //}
                        tasks.Add(Task.Run(async () =>
                        {
                            try
                            {
                                System.IO.FileInfo syncFile = new System.IO.FileInfo(predefinedhktn.PHOTO_PATH);

                                if (syncFile.Exists)
                                {
                                    byte[] filebyteArr = await System.IO.File.ReadAllBytesAsync(predefinedhktn.PHOTO_PATH);
                                    predefinedhktn.PHOTO_PATH = Convert.ToBase64String(filebyteArr);
                                }
                            }
                            catch (Exception ex)
                            {
                                log.Error($"Error retreiving the file {predefinedhktn.PHOTO_PATH}: {ex.Message}");
                            }
                        }));
                    }
                }
            }
            
            op.DefinedhktnMaster = tmppredefinedhktn;

            List<TB_M_HENKATHEN_CONDITION> tmphktnCondition = new List<TB_M_HENKATHEN_CONDITION>();
            whereCondition = "Where PK_ID>0 AND IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmphktnCondition);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }
            op.henkathenCondition = tmphktnCondition;

            if (ip.isRequired == true)
            {
                List<TB_M_LINE_SFX_MAP> LinesfxMap = new List<TB_M_LINE_SFX_MAP>();
                whereCondition = "Where IS_ACTIVE=1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref LinesfxMap);
                if (rc < 0)
                {
                    log.Error("error:" + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                op.LinesfxMap = LinesfxMap ;
                List<TB_M_SUFFIX_MASTER> suffixdata = new List<TB_M_SUFFIX_MASTER>();
                whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref suffixdata);
                if (rc < 0)
                {
                    log.Error("error:" + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                op.suffixdata = suffixdata;

                List<TB_M_MODEL_MASTER> modelmaster = new List<TB_M_MODEL_MASTER> ();
                whereCondition = "Where PK_ID>0 and IS_ACTIVE=1 order by MODEL_NAME";
                rc = dbc.Select(ref errorMessage, whereCondition, ref modelmaster);
                if (rc < 0)
                {
                    log.Error("error:" + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                op.modelmaster = modelmaster;
                List<TB_M_MANUAL_SFX_MAP> tmpMan = new List<TB_M_MANUAL_SFX_MAP>();
                whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by VEHICLE_MANUAL_CODE ASC";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMan);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                foreach (var item in tmpMan)
                {
                    item.VEHICLE_MANUAL_CODE = suffixdata.FirstOrDefault(x => x.PK_ID == item.PK_ID_SUFFIX).VEHICLE_SUFFIX_CODE + item.VEHICLE_MANUAL_CODE;
                }
                op.tmpMaster = tmpMan.OrderBy(x => x.VEHICLE_MANUAL_CODE).ToList();

                if (ip.hekatenId != null)
                {
                    List<TB_R_HENKATEN_DETAILS> tmphenkaten = new List<TB_R_HENKATEN_DETAILS>();
                    whereCondition = "Where PK_ID>0 AND PK_ID=" + ip.hekatenId;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmphenkaten);
                    if (rc < 0)
                    {
                        log.Error("Error:" + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                    if (!string.IsNullOrWhiteSpace(tmphenkaten[0].PHOTO_PATH))
                    {
                        System.IO.FileInfo syncFile = new System.IO.FileInfo(tmphenkaten[0].PHOTO_PATH);

                        if (syncFile.Exists)
                        {
                            byte[] filebyteArr = System.IO.File.ReadAllBytes(tmphenkaten[0].PHOTO_PATH);
                            tmphenkaten[0].PHOTO_PATH = Convert.ToBase64String(filebyteArr);
                        }
                    }
                    op.Henkatendetails = tmphenkaten;
                    TB_M_USER_MASTER userdetail = new TB_M_USER_MASTER();
                    whereCondition = "Where USER_ID='"+ tmphenkaten[0].Created_By+ "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref userdetail);
                    if (rc < 0)
                    {
                        log.Error("Error:" + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                    op.userdetail = userdetail;
                    List<TB_R_HENKATEN_VEHICLE_MAP> tmphktnvehmap = new List<TB_R_HENKATEN_VEHICLE_MAP>();
                    whereCondition = "where PK_ID>0 AND PK_ID_HENKATEN=" + ip.hekatenId;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmphktnvehmap);
                    if (rc < 0)
                    {
                        log.Error("Error:" + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                    List<decimal?> vehicleId = tmphktnvehmap.Select(x => x.PK_ID_VEHICLE).ToList();
                    List<Vehicledata> tmprvehicle = new List<Vehicledata>();
                    string sqlquery = "select PK_ID,SUFFIX_CD,COLOR_CD,BODY_NO,VIN,KAKU_STATUS,ASSEMBLY_SEQ_NO from VW_R_VEHICLE";
                    DataTable ovehicledata = new DataTable();
                    rc = dbc.ExecuteSql(ref errorMessage, sqlquery, ref ovehicledata);
                    if (rc < 0)
                    {
                        log.Error("Error:" + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                    if (ovehicledata.Rows.Count > 0)
                    {
                        tmprvehicle = ovehicledata.AsEnumerable()
                            .Select(row => new Vehicledata
                            {
                                PK_ID = row.Field<decimal>("PK_ID"),
                                SUFFIX_CD = row.Field<string>("SUFFIX_CD"),
                                COLOR_CD = row.Field<string>("COLOR_CD"),
                                BODY_NO = row.Field<string>("BODY_NO"),
                                VIN = row.Field<string>("VIN"),
                                KAKU_STATUS = row.Field<bool>("KAKU_STATUS"),
                                ASSEMBLY_SEQ_NO = row.IsNull("ASSEMBLY_SEQ_NO") ? 0 : row.Field<decimal>("ASSEMBLY_SEQ_NO"),
                            })
                            .ToList();
                    }
                    List<string> henkatenvehicles = tmprvehicle.Where(x => vehicleId.Contains((decimal?)x.PK_ID)).Select(x => x.VIN).ToList();
                    op.henkatenvehicles = henkatenvehicles;
                }
            }
            return rc;
        }
    }
}
