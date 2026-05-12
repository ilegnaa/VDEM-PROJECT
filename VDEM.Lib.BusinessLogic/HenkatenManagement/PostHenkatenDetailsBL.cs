using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HenkatenManagement;
using System.Data;
using VDEM.Lib.Database;
using System.IO;
using System.Net.Mail;
using DocumentFormat.OpenXml.Wordprocessing;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace VDEM.Lib.BusinessLogic.HenkatenManagement
{
    
    public class PostHenkatenDetailsBL : BusinessLogicBC
    {
        public PostHenkatenDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic to save defect details
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>

        public int InsertHenkatenDetails(ref AddHenkatenIP ip, ref AddHenkatenOP op)
        {
            try
            {
                TB_M_PROCESS_MASTER tbmProcessDtls = new TB_M_PROCESS_MASTER();
                TB_M_HENKATHEN_CATEGORY tbmCategoryDtls = new TB_M_HENKATHEN_CATEGORY();
                TB_M_HENKATHEN_CONDITION tbmConditionDtls = new TB_M_HENKATHEN_CONDITION();
                string SqlInsertQueryTemplate = string.Empty;
                string oTempFilePath = string.Empty;
                List<String> QuerLists = new List<String>();
                List<String> sParam= new List<String>();
                List<String> CriticalQuerLists = new List<String>();
                string SqlQuery = string.Empty;
                List<string> sParamValues = new List<string>();
                DataTable dataTable = new DataTable();
                int PK_ID_HENKATEN = 0;
                TB_M_SUFFIX_MASTER tB_M_SUFFIX_MASTER = new TB_M_SUFFIX_MASTER();
                TB_M_MODEL_COLOR tB_M_MODEL_COLOR = new TB_M_MODEL_COLOR();
                TB_M_MANUAL_SFX_MAP tB_M_MANUAL_SFX_MAP = new TB_M_MANUAL_SFX_MAP();
                string SUFFIX_CD = string.Empty;
                string COLOR_CD = string.Empty;
                string MANUAL_CD = string.Empty;
                string PHOTO_PATH = string.Empty;
                string KATASHIKI_CD = string.Empty;
                List<int> insertedPkIds = new List<int>();
                TB_R_VEHICLE tmpVehicleDetails = new TB_R_VEHICLE();
                TB_R0_VEHICLE tmpR0Vehicle = new TB_R0_VEHICLE();
                TB_R_SUBASSEMBLY tmpSubAssembly = new TB_R_SUBASSEMBLY();
                TB_R0_SUBASSEMBLY tmpR0SubAssy = new TB_R0_SUBASSEMBLY();
                DataSet oDsResults = new DataSet();
                string SqlMasterDataTemplate = string.Empty;
                string CriticalInsertQuery = string.Empty;
                string CriticalSqlQuery = string.Empty;
                string SqlQry = "";
                Dictionary<string, (decimal PK_ID, decimal SUFFIX_ID, decimal COLOR_ID,decimal MANUAL_ID)> vehicleDetailsDict = new Dictionary<string, (decimal, decimal, decimal,decimal)>();
                Dictionary<string, (decimal PK_ID,decimal PK_ID_VEHICLE, decimal SUFFIX_ID, decimal COLOR_ID, decimal MANUAL_ID)> subAssyDetailsDict = new Dictionary<string, (decimal,decimal, decimal, decimal, decimal)>();

                if (ip != null)
                {
                    whereCondition = " WHERE PK_ID = '" + ip.PK_ID_PROCESS + "' AND IS_ACTIVE = 1";
                    tbmProcessDtls = new TB_M_PROCESS_MASTER();
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tbmProcessDtls);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = -2;
                        return -2;
                    }
                    ip.PROCESS_NAME = tbmProcessDtls.PROCESS_NAME;
                    #region ShiftDetails
                    if (!string.IsNullOrEmpty(ip.UserId))
                    {
                        DataTable oDtShiftDetails = new DataTable();
                        SqlQuery = @"DECLARE @PK_ID_SHIFT_TIMING INT
                            SELECT @PK_ID_SHIFT_TIMING = PK_ID FROM TB_M_SHIFT_TIMING_MASTER WHERE Convert(Time, GetDate()) >= FROM_TIME AND 
                            Convert(Time, GetDate()) <= TO_TIME AND SHIFT_YEAR = YEAR(GETDATE())

                            SELECT UM.USER_ID,SHIFT_DETAILS.PK_ID PK_ID_SHIFT,SHIFT_DETAILS.SHIFT_NAME FROM TB_M_USER_MASTER UM
                            JOIN TB_M_SHIFT_MASTER SM ON UM.PK_ID_SHIFT = SM.PK_ID
                            JOIN TB_M_PLANT_MASTER PM ON UM.PK_ID_PLANT = PM.PK_ID
                            OUTER APPLY
								(
									SELECT SM.PK_ID,SM.SHIFT_NAME FROM TB_M_CALENDER_MASTER CM
									JOIN TB_M_SHIFT_MASTER SM ON SM.PK_ID = CM.PK_ID_SHIFT
									WHERE CM.PK_ID_PLANT = UM.PK_ID_PLANT AND GETDATE() >= FROM_DATE AND GETDATE() <= TO_DATE AND PK_ID_SHIFT_TIMING = @PK_ID_SHIFT_TIMING
								) SHIFT_DETAILS
                                WHERE UM.USER_ID = '{0}' ";

                        List<string> sParams = new List<string>();
                        sParams.Add(ip.UserId.ToString());
                        SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtShiftDetails);
                        if (oDtShiftDetails != null && oDtShiftDetails.Rows.Count > 0)
                        {
                            int shiftId = 0;
                            int.TryParse(oDtShiftDetails.Rows[0]["PK_ID_SHIFT"].ToString(), out shiftId);
                            ip.ShiftId = shiftId;
                            ip.SHIFT_NAME = oDtShiftDetails.Rows[0]["SHIFT_NAME"].ToString();
                        }
                    }
                    #endregion

                    #region Inspection process check
                    if (ip.PK_ID_PROCESS != 0 && ip.HENKATEN_ACTION=="NOT MANAGED")
                    {                       
                        TB_M_PROCESS_MASTER tmpprocess = new TB_M_PROCESS_MASTER();
                        whereCondition = "Where PK_ID=" + ip.PK_ID_PROCESS;
                        rc = dbc.Select(ref errorMessage, whereCondition,ref tmpprocess);
                        if (rc < 0)
                        {
                            log.Error("Error:" + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        if(tmpprocess.PROCESS_CATEGORY =="Inspection Process")
                        {
                            op.returnValue = 10;
                            op.returnMessage = "Declare the Inspection Process as Pending. Currently Declared as Not Managed due to Henkaten";
                            return rc = 10;
                        }
                    }
                    #endregion

                    #region ValidateVehicle 
                    if (!string.IsNullOrWhiteSpace(ip.SUB_ASSY_PARTNUMBER))
                    {
                        whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.SUB_ASSY_PARTNUMBER + "' OR SUB_ASSY_QR_CODE='"+ip.SUB_ASSY_PARTNUMBER+"' ";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSubAssembly);
                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        if (tmpSubAssembly.PK_ID_VEHICLE != 0)
                        {
                            VW_R_VEHICLE tmpvehicle = new VW_R_VEHICLE();
                            whereCondition = " where PK_ID = "+ tmpSubAssembly.PK_ID_VEHICLE;
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            if(tmpvehicle.KAKU_STATUS== true)
                            {
                                op.returnMessage = "KAKU completed Docking VIN Nos identified";
                                op.returnValue = -2;
                            }
                        }
                        if (tmpSubAssembly == null || tmpSubAssembly.PK_ID == 0)
                        {

                            whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.SUB_ASSY_PARTNUMBER + "'  OR SUB_ASSY_QR_CODE='"+ip.SUB_ASSY_PARTNUMBER+"' ";
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpR0SubAssy);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            if (tmpR0SubAssy != null && tmpR0SubAssy.PK_ID > 0)
                            {
                                op.returnMessage = "KAKU completed Docking VIN Nos identified";//"Vehicle KAKU completed. No Henkaten Addition possible.";
                                op.returnValue = -2;
                                return rc;
                            }
                            else
                            {
                                op.returnMessage = "Sub Assembly Part doesn't exist in VDEM";
                                op.returnValue = -2;
                                return rc;
                            }

                        }

                    }
                    else if (ip.Vehicles.Count != 0)
                    {
                        #region excel upload
                        List<TB_M_SUFFIX_MASTER> sfxmaster = new List<TB_M_SUFFIX_MASTER>();
                        List<TB_M_MANUAL_SFX_MAP> manualsfxmap = new List<TB_M_MANUAL_SFX_MAP>();
                        List<TB_M_MODEL_COLOR> modelcolor = new List<TB_M_MODEL_COLOR>();
                        List<TB_M_KATASHIKI_MASTER> katmaster = new List<TB_M_KATASHIKI_MASTER> ();

                        whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref sfxmaster);
                        rc = dbc.Select(ref errorMessage, whereCondition, ref manualsfxmap);
                        rc = dbc.Select(ref errorMessage, whereCondition, ref modelcolor);
                        rc = dbc.Select(ref errorMessage, whereCondition, ref katmaster);

                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        var katDict = katmaster.ToDictionary(x => x.PK_ID, x => x.KATASHIKI_CD);
                        var sfxMasterDict = sfxmaster.Where(sfx => katDict.ContainsKey(sfx.PK_ID_KATASHIKI)).GroupBy(x => (x.VEHICLE_SUFFIX_CODE, katDict[x.PK_ID_KATASHIKI])).ToDictionary(g => g.Key, g => g.First().PK_ID);
                        var SuffixOnlyDict = sfxmaster.GroupBy(sfx => sfx.VEHICLE_SUFFIX_CODE).ToDictionary(g => g.Key, g => g.First().PK_ID);
                        var manualSfxMapDict = manualsfxmap.GroupBy(x => (x.VEHICLE_MANUAL_CODE, x.PK_ID_SUFFIX)).ToDictionary(g => g.Key, g => g.First().PK_ID);
                        var modelColorDict = modelcolor.GroupBy(x => (x.VEHICLE_COLOR_CODE, x.PK_ID_SUFFIX)).ToDictionary(g => g.Key, g => g.First().PK_ID);
                        if (ip.IsSubAssy)
                        {
                            List<TB_R_SUBASSEMBLY> tmpsubassy = new List<TB_R_SUBASSEMBLY>();
                            string VIN = string.Join(",", ip.Vehicles.Select(v => $"'{v}'"));
                            string whereCondition = $"WHERE SUB_ASSEMBLY_PART_NUMBER IN ({VIN}) OR SUB_ASSY_QR_CODE IN ({VIN})";
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpsubassy);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            var startVehicle = tmpsubassy.OrderBy(v => v.PK_ID).FirstOrDefault();
                            if (startVehicle != null)
                            {
                                tmpSubAssembly.PK_ID = startVehicle.PK_ID;
                            }
                            string vehicles = string.Join(",", tmpsubassy.Where(x => x.PK_ID_VEHICLE != 0).Select(x => x.PK_ID_VEHICLE).Distinct());
                            if (vehicles != "")
                            {
                                List<TB_R_VEHICLE> tmpvehicle = new List<TB_R_VEHICLE>();
                                whereCondition = "WHERE PK_ID IN (" + vehicles + ")";
                                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle);
                                if (rc < 0)
                                {
                                    op.returnMessage = errorMessage;
                                    op.returnValue = rc;
                                    return rc;
                                }
                                if (tmpvehicle.Any(v => v.KAKU_STATUS==true))
                                {
                                    op.returnMessage = "KAKU completed VIN Nos identified";
                                    op.returnValue = -1;
                                    return rc;
                                }
                            }
                            foreach (var subassypart in tmpsubassy)
                            {
                                if (!subAssyDetailsDict.ContainsKey(subassypart.SUB_ASSEMBLY_PART_NUMBER))
                                {
                                    string katcd = subassypart.KATASHIKI_CD?.Replace("-", "").Trim();
                                    decimal suffixId = !string.IsNullOrEmpty(katcd) && sfxMasterDict.ContainsKey((subassypart.SUFFIX_CD, katcd)) ? sfxMasterDict[(subassypart.SUFFIX_CD, katcd)] 
                                                       : SuffixOnlyDict.ContainsKey(subassypart.SUFFIX_CD) ? SuffixOnlyDict[subassypart.SUFFIX_CD] : 0;
                                    decimal colorId = modelColorDict.ContainsKey((subassypart.COLOR_CD, suffixId)) ? modelColorDict[(subassypart.COLOR_CD, suffixId)] : 0;
                                    decimal manualId = manualSfxMapDict.ContainsKey((subassypart.MANUAL_CD, suffixId)) ? manualSfxMapDict[(subassypart.MANUAL_CD, suffixId)] : 0;
                                    subAssyDetailsDict.Add(subassypart.SUB_ASSEMBLY_PART_NUMBER, (subassypart.PK_ID, subassypart.PK_ID_VEHICLE,suffixId, colorId, manualId));
                                }
                            }
                        }
                        else
                        {
                            List<TB_R_VEHICLE> tmpvehicle = new List<TB_R_VEHICLE>();
                            string VIN = string.Join(",", ip.Vehicles.Select(v => $"'{v}'"));
                            string whereCondition = $"WHERE VIN IN ({VIN})";
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }

                            var startVehicle = tmpvehicle.OrderBy(v => v.PK_ID).FirstOrDefault();
                            if (startVehicle != null)
                            {
                                tmpVehicleDetails.PK_ID = startVehicle.PK_ID;
                            }                            
                            if (tmpvehicle.Any(v => v.KAKU_STATUS == true))
                            {
                                op.returnMessage = "KAKU completed VIN Nos identified";
                                op.returnValue = -1;
                                return rc;
                            }
                            foreach (var vehicle in tmpvehicle)
                            {
                                if (!vehicleDetailsDict.ContainsKey(vehicle.VIN))
                                {
                                    string katcd = vehicle.MODEL_CD?.Replace("-", "").Trim();
                                    decimal suffixId = !string.IsNullOrEmpty(katcd) && sfxMasterDict.ContainsKey((vehicle.SUFFIX_CD, katcd)) ? sfxMasterDict[(vehicle.SUFFIX_CD, katcd)]
                                                       : SuffixOnlyDict.ContainsKey(vehicle.SUFFIX_CD) ? SuffixOnlyDict[vehicle.SUFFIX_CD] : 0;
                                    decimal colorId = modelColorDict.ContainsKey((vehicle.COLOR_CD, suffixId)) ? modelColorDict[(vehicle.COLOR_CD, suffixId)] : 0;
                                    decimal manualId = manualSfxMapDict.ContainsKey((vehicle.MANUAL_CD, suffixId)) ? manualSfxMapDict[(vehicle.MANUAL_CD, suffixId)] : 0;
                                    vehicleDetailsDict.Add(vehicle.VIN, (vehicle.PK_ID, suffixId, colorId, manualId));
                                }
                            }
                        }
                        #endregion
                    }
                    else
                    {
                        whereCondition = " where  VIN = '" + ip.VIN + "'";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleDetails);
                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        if (tmpVehicleDetails == null || tmpVehicleDetails.PK_ID == 0)
                        {
                            whereCondition = " where  VIN = '" + ip.VIN + "'";
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpR0Vehicle);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            if(tmpR0Vehicle == null || tmpR0Vehicle.PK_ID == 0)
                            {
                                op.returnMessage = "VIN No doesn't exist in VDEM";
                                op.returnValue = -1;
                                return rc;
                            }
                            else
                            {
                                op.returnMessage = "KAKU completed VIN Nos identified";//"Vehicle KAKU completed. No Henkaten Addition possible.";
                                op.returnValue = -1;
                                return rc;

                            }
                            
                        }
                        else if(tmpVehicleDetails.KAKU_STATUS == true)
                        {
                            op.returnMessage = "KAKU completed VIN Nos identified";//"Vehicle KAKU completed. No Henkaten Addition possible.";
                            op.returnValue = -1;
                            return rc;
                        }

                    }
                    #endregion
                    #region start vehicle Multiline Check
                    if (tbmProcessDtls.PK_ID_DIVISION == 2 && tmpVehicleDetails.PK_ID!=0)
                    {
                        DataTable StartVehicleResult = new DataTable();
                        string Startvehiclequery = @"   DECLARE @IS_MULTILINE bit
                                                        DECLARE @LINE_NAME Varchar(100)
                                                        SELECT @IS_MULTILINE = IS_MULTILINE,@LINE_NAME=LINE_NAME FROM TB_M_LINE_MASTER WHERE PK_ID = " + tbmProcessDtls .PK_ID_LINE+ @"
                                                        IF ( SELECT COUNT(DISTINCT LINE_CODE) FROM TB_R_VEH_PR_SCAN_HIST 
                                                                WHERE PK_ID_LINE = "+ tbmProcessDtls .PK_ID_LINE+ @" AND PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID+ @"
                                                            ) > 1 AND @IS_MULTILINE=1
                                                            BEGIN
                                                                SELECT 'NG' AS RESULT,@LINE_NAME AS LINE_NAME;
                                                                RETURN;
                                                            END
                                                        SELECT 'OK' AS RESULT,@LINE_NAME AS LINE_NAME
                                                    ";
                        rc = dbc.ExecuteSql(ref errorMessage, Startvehiclequery, ref StartVehicleResult);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        if(StartVehicleResult.Rows[0]["RESULT"].ToString() == "NG")
                        {
                            op.returnMessage = $"Start Vehicle:{tmpVehicleDetails.VIN} has been scanned in more than one line of {StartVehicleResult.Rows[0]["LINE_NAME"]}";
                            op.returnValue = 10;
                            return 10;
                        }
                    }

                    #endregion
                    #region DefinedHenkaten

                    if (!ip.IsPredefinedHenkaten)
                    {
                        if (ip.HENKATEN_IMAGE_IN_BYTE == null)
                        {
                            op.returnMessage = "Please add Henkaten Photo";
                            op.returnValue = -1;
                            return rc;
                        }
                        List<TB_M_DEFINED_HENKATHEN> tmpDefinedDuplicate = new List<TB_M_DEFINED_HENKATHEN>();
                        whereCondition = "Where DEFINED_HENKATHEN_NAME= '" + ip.HENKATEN_NAME + "' AND PK_ID_DIVISION=" + tbmProcessDtls.PK_ID_DIVISION;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefinedDuplicate);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        if (tmpDefinedDuplicate.Count !=0)
                        {
                            op.returnMessage = "Defined henkaten with same name already exists";
                            op.returnValue = -1;
                            return rc;
                        }

                        List<TB_M_DEFINED_HENKATHEN> tmpDefinedHenkathen = new List<TB_M_DEFINED_HENKATHEN>();
                        TB_M_DEFINED_HENKATHEN tB_M_DEFINED_HENKATHEN = new TB_M_DEFINED_HENKATHEN();
                        tB_M_DEFINED_HENKATHEN.PK_ID_PLANT = tbmProcessDtls.PK_ID_PLANT;
                        tB_M_DEFINED_HENKATHEN.PK_ID_DIVISION = tbmProcessDtls.PK_ID_DIVISION;
                        tB_M_DEFINED_HENKATHEN.PK_ID_HENKATHEN_CATEGORY = Convert.ToDecimal(ip.PK_ID_CATEGORY);
                        tB_M_DEFINED_HENKATHEN.PK_ID_HENKATHEN_CONDITION = Convert.ToDecimal(ip.PK_ID_CONDITION);
                        tB_M_DEFINED_HENKATHEN.HENKATHEN_DESCRIPTION = ip.HENKATEN_DESCRIPTION;
                        tB_M_DEFINED_HENKATHEN.IS_ACTIVE = true;
                        tB_M_DEFINED_HENKATHEN.PHOTO_PATH = "";
                        tB_M_DEFINED_HENKATHEN.CREATED_BY = ip.UserId;
                        tB_M_DEFINED_HENKATHEN.DEFINED_HENKATHEN_NAME = ip.HENKATEN_NAME;
                        tB_M_DEFINED_HENKATHEN.CREATED_DATE = DateTime.Now;
                        tB_M_DEFINED_HENKATHEN.IS_MOBILE_STATUS = true;
                        tmpDefinedHenkathen.Add(tB_M_DEFINED_HENKATHEN);

                        log.Info("SavingObject :  " + Serialize(tmpDefinedHenkathen));
                        rc = dbc.Save(ref errorMessage, ref tmpDefinedHenkathen);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }

                    }
                    List<TB_M_DEFINED_HENKATHEN> Definedhenkatendetail = new List<TB_M_DEFINED_HENKATHEN>();
                    whereCondition = "Where DEFINED_HENKATHEN_NAME= '" + ip.HENKATEN_NAME + "' AND PK_ID_DIVISION=" + tbmProcessDtls.PK_ID_DIVISION;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref Definedhenkatendetail);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if (!ip.IsPredefinedHenkaten)
                    {
                       string odefinedhktpath = ip.ImagePath + Definedhenkatendetail[0].PK_ID + ".jpg";
                        if (!string.IsNullOrWhiteSpace(odefinedhktpath))
                        {
                            //System.IO.FileInfo definedhktFile = new System.IO.FileInfo(ip.ImagePath);
                            //if (definedhktFile.Exists)
                            //{
                                System.IO.FileInfo ActualFile = new System.IO.FileInfo(odefinedhktpath);
                                if (!ActualFile.Exists)
                                {
                                    System.IO.File.WriteAllBytes(odefinedhktpath, ip.HENKATEN_IMAGE_IN_BYTE);
                                }
                           // }

                        }
                        string definedhenkathenImagepath = "UPDATE TB_M_DEFINED_HENKATHEN SET PHOTO_PATH='" + ip.ImagePath + Definedhenkatendetail[0].PK_ID + ".jpg" + "' where PK_ID IN (" + Definedhenkatendetail[0].PK_ID + ")";
                        rc = dbc.ExecuteSql(ref errorMessage, definedhenkathenImagepath);
                        if (rc < 0)
                        {
                            log.Error("Error: Photo path updation" + errorMessage);
                            op.returnValue = rc;
                            op.returnMessage = errorMessage;
                            return rc;
                        }
                    }

                    #endregion

                    whereCondition = " WHERE PK_ID = '" + ip.PK_ID_CATEGORY + "' AND IS_ACTIVE = 1";
                    tbmCategoryDtls = new TB_M_HENKATHEN_CATEGORY();
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tbmCategoryDtls);
                    if (rc < 0)
                    {
                        op.returnValue = -2;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                    ip.HENKATHEN_CATEGORY_NAME = tbmCategoryDtls.HENKATHEN_CATEGORY_NAME;
                    whereCondition = " WHERE PK_ID = '" + ip.PK_ID_CONDITION + "' AND IS_ACTIVE = 1";
                    tbmConditionDtls = new TB_M_HENKATHEN_CONDITION();
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tbmConditionDtls);
                    ip.HENKATHEN_CONDITION_NAME=tbmConditionDtls.HENKATHEN_CONDITION_NAME;
                    if (rc < 0)
                    {
                        op.returnValue = -2;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                    #region HenkatenInsertDetails
                    SqlInsertQueryTemplate = @"DECLARE @PK_ID_PLANT NUMERIC(18,0)
                                        DECLARE @PK_ID_LINE NUMERIC(18,0)
                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                        DECLARE @PK_ID_SHIFT NUMERIC(18,0)
                                        DECLARE @IS_HENKATEN_DECLARED BIT
                                        DECLARE @PK_ID_HENKATEN_CATEGORY NUMERIC(18,0)
                                        DECLARE @PK_ID_HENKATEN_CONDITION NUMERIC(18,0)
                                        DECLARE @HENKATEN_DESCRIPTION VARCHAR(400)
                                        DECLARE @HENKATEN_ACTION varchar(50)
                                        DECLARE @SELECTION_CRITERIA NUMERIC(1,0)
                                        DECLARE @PHOTO_PATH VARCHAR(250)
                                        DECLARE @START_PK_ID_VEHICLE NUMERIC(18,0)
                                        DECLARE @START_PK_ID_SUBASSY NUMERIC(18,0)
                                        DECLARE @CREATED_BY VARCHAR(20)
                                        DECLARE @SELECTED_TYPES VARCHAR(600)
                                        DECLARE @USER_ID VARCHAR(20)
                                        DECLARE @TEMP_FILE_PATH VARCHAR(150)
                                        DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                        DECLARE @HENKATHEN_NAME VARCHAR(100)
                                        DECLARE @SOURCE NUMERIC(18,0)
                                        DECLARE @PK_ID_DEFINED_HENKATHEN NUMERIC(18,0)
                                        

                                        SET @PK_ID_PLANT = {0}
                                        SET @PK_ID_LINE = {1}
                                        SET @PK_ID_PROCESS = {2}
                                        SET @PK_ID_SHIFT = {3}
                                        SET @IS_HENKATEN_DECLARED = {4}
                                        SET @PK_ID_HENKATEN_CATEGORY = {6}
                                        SET @PK_ID_HENKATEN_CONDITION = {7}
                                        SET @HENKATEN_DESCRIPTION = '{8}'
                                        SET @HENKATEN_ACTION = '{9}'
                                        SET @SELECTION_CRITERIA = {10}
                                        SET @START_PK_ID_VEHICLE = {11}
                                        SET @START_PK_ID_SUBASSY = {12}
                                        SET @CREATED_BY = '{13}'
                                        SET @SELECTED_TYPES = '{14}'
                                        SET @TEMP_FILE_PATH = '{15}'
                                        SET @PK_ID_DIVISION = {16}
                                        SET @HENKATHEN_NAME = '{17}'
                                        SET @SOURCE = {18}
                                        SET @PK_ID_DEFINED_HENKATHEN = {19}
                                       

                                        INSERT INTO TB_R_HENKATEN_DETAILS(
                                        PK_ID_PLANT, PK_ID_LINE, PK_ID_PROCESS, PK_ID_SHIFT, IS_HENKATEN_DECLARED,PK_ID_HENKATEN_CATEGORY,PK_ID_HENKATEN_CONDITION,HENKATEN_DESCRIPTION,HENKATEN_ACTION,SELECTION_CRITERIA,
                                        START_PK_ID_VEHICLE,START_PK_ID_SUB_ASSY,CREATED_BY,CREATED_DATE,SELECTED_TYPES, PK_ID_DIVISION, HENKATHEN_NAME, SOURCE_TYPE,PK_ID_DEFINED_HENKATHEN)
                                        VALUES(@PK_ID_PLANT,@PK_ID_LINE,@PK_ID_PROCESS,@PK_ID_SHIFT,@IS_HENKATEN_DECLARED,@PK_ID_HENKATEN_CATEGORY,@PK_ID_HENKATEN_CONDITION,@HENKATEN_DESCRIPTION,@HENKATEN_ACTION,@SELECTION_CRITERIA,
                                        @START_PK_ID_VEHICLE,@START_PK_ID_SUBASSY,@CREATED_BY,GETDATE(),@SELECTED_TYPES, @PK_ID_DIVISION,@HENKATHEN_NAME, @SOURCE,@PK_ID_DEFINED_HENKATHEN)

                                        SELECT @@IDENTITY PK_ID_HENKATEN, @TEMP_FILE_PATH TEMP_PATH";
                    oTempFilePath = String.Empty;
                   
                        sParamValues = new List<String>();

                        if (ip.HENKATEN_IMAGE_IN_BYTE != null)
                        {
                            //guid is generated to avoid duplication of file name
                            Guid guid = Guid.NewGuid();
                            oTempFilePath = ip.ImagePath + "TempDefect\\" + DateTime.Now.ToString("yyyyMMddHHss") + "_" + guid.ToString("N").Substring(0, 10) + ".jpg";
                            System.IO.File.WriteAllBytes(oTempFilePath, ip.HENKATEN_IMAGE_IN_BYTE);
                        }
                        sParamValues.Add(tbmProcessDtls.PK_ID_PLANT.ToString());
                        sParamValues.Add(tbmProcessDtls.PK_ID_LINE.ToString());
                        sParamValues.Add(tbmProcessDtls.PK_ID.ToString());
                        sParamValues.Add(ip.ShiftId.ToString());
                        sParamValues.Add("1");
                        sParamValues.Add(tbmCategoryDtls.HENKATHEN_CATEGORY_NAME.ToString());
                        sParamValues.Add(ip.PK_ID_CATEGORY.ToString());
                        sParamValues.Add(ip.PK_ID_CONDITION.ToString());
                        sParamValues.Add(ip.HENKATEN_DESCRIPTION.ToString());
                        sParamValues.Add(ip.HENKATEN_ACTION.ToString());
                        sParamValues.Add(ip.SELECTED_CRITERIA.ToString());
                        if (ip.IsSubAssy)
                        {
                            sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE.ToString() == "0" ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString());
                        }
                        else
                        {
                            sParamValues.Add(tmpVehicleDetails.PK_ID.ToString() == "0" ? "NULL" : tmpVehicleDetails.PK_ID.ToString());
                        }
                        sParamValues.Add(tmpSubAssembly.PK_ID.ToString() == "0" ? "NULL" : tmpSubAssembly.PK_ID.ToString());
                        sParamValues.Add(ip.UserId.ToString());
                        sParamValues.Add(ip.SELECTED_TYPES?.ToString());
                        sParamValues.Add(oTempFilePath);
                        sParamValues.Add(tbmProcessDtls.PK_ID_DIVISION.ToString());
                        sParamValues.Add(ip.HENKATEN_NAME.ToString());
                        sParamValues.Add(ip.SOURCE.ToString());
                        sParamValues.Add(Definedhenkatendetail[0]?.PK_ID.ToString());
                        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());

                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dataTable);
                        if (rc >= 0)
                        {
                            if (dataTable != null && dataTable.Rows.Count > 0)
                            {

                                int.TryParse(dataTable.Rows[0]["PK_ID_HENKATEN"].ToString(), out PK_ID_HENKATEN);
                                insertedPkIds.Add(PK_ID_HENKATEN);

                                string defectNo = PK_ID_HENKATEN.ToString();
                                oTempFilePath = dataTable.Rows[0]["TEMP_PATH"].ToString();
                                //if (!string.IsNullOrWhiteSpace(oTempFilePath))
                                //{
                                //    System.IO.FileInfo defectFile = new System.IO.FileInfo(oTempFilePath);
                                //    // Check if file is there  
                                //    if (defectFile.Exists)
                                //    {
                                //        System.IO.FileInfo ActualFile = new System.IO.FileInfo(ip.ImagePath + defectNo + ".jpg");
                                //        if (!ActualFile.Exists)
                                //        {
                                //            //ActualFile.Delete();
                                //            string OrgFilepath = ip.ImagePath + defectNo + ".jpg";
                                //            defectFile.MoveTo(OrgFilepath);

                                //        }
                                //    }

                                //}
                            //PHOTO_PATH = ip.ImagePath + PK_ID_HENKATEN + ".jpg";
                            
                            PHOTO_PATH = ip.ImagePath + Definedhenkatendetail[0].PK_ID + ".jpg";

                            string filePathQuery = "UPDATE TB_R_HENKATEN_DETAILS SET PHOTO_PATH =  '" + PHOTO_PATH + "' where PK_ID IN(" + PK_ID_HENKATEN + ")";

                                rc = dbc.ExecuteSql(ref errorMessage, filePathQuery);
                                if (rc < 0)
                                {
                                    log.Error("Error: Photo path updation" + errorMessage);
                                    op.returnValue = rc;
                                    op.returnMessage = errorMessage;
                                    return rc;
                                }
                                string UpdationQuery = "WITH DivisionDetails AS (SELECT \r\n        DM.PK_ID AS DivisionID,\r\n        DRM.DEFECT_RESP_SHOP_CD AS ShopCode\r\n    FROM TB_M_DIVISION_MASTER DM\r\n    JOIN TB_M_DEFECT_RESP_MASTER DRM\r\n        ON DM.PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID\r\n),\r\nShiftDetails AS (\r\n    SELECT \r\n        SM.PK_ID AS ShiftID,\r\n        SM.SHIFT_NAME AS ShiftName\r\n    FROM TB_M_SHIFT_MASTER SM\r\n),\r\nHenkatenDetails AS (\r\n    SELECT \r\n        HD.PK_ID,\r\n        DD.ShopCode,\r\n        SD.ShiftName,\r\n        FORMAT(HD.Created_Date, 'ddMMyyyy') AS DateString,\r\n        ROW_NUMBER() OVER (PARTITION BY DD.ShopCode, SD.ShiftName, FORMAT(HD.Created_Date, 'ddMMyyyy') \r\n                           ORDER BY HD.Created_Date) AS SequenceNo\r\n    FROM TB_R_HENKATEN_DETAILS HD\r\n    JOIN DivisionDetails DD\r\n        ON HD.PK_ID_DIVISION = DD.DivisionID\r\n    JOIN ShiftDetails SD\r\n        ON HD.PK_ID_SHIFT = SD.ShiftID\r\n WHERE HD.IS_HENKATEN_DECLARED =1)\r\nUPDATE HD\r\nSET HENKATEN_REG_NO = CONCAT('IPCR-', ShopCode, '-', ShiftName, '-', DateString, '-', FORMAT(SequenceNo, '0000'))\r\nFROM TB_R_HENKATEN_DETAILS HD\r\nJOIN HenkatenDetails HH\r\n    ON HD.PK_ID = HH.PK_ID;\r\n";
                                UpdationQuery = string.Format(UpdationQuery, sParamValues.ToArray());

                                rc = dbc.ExecuteSql(ref errorMessage, UpdationQuery);
                                if (rc < 0)
                                {
                                    log.Error("Error: Henkaten No updation " + errorMessage);
                                    op.returnValue = rc;
                                    op.returnMessage = errorMessage;
                                    return rc;
                                }


                            }

                        }
                        else
                        {
                            File.Delete(oTempFilePath);
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        #endregion

                    #region HenkatenVehicleMap
                    if (ip.SELECTED_CRITERIA == 1)
                    {
                        if (ip.Vehicles.Count == 0)
                        {
                            SUFFIX_CD = tmpVehicleDetails.PK_ID > 0 ? tmpVehicleDetails.SUFFIX_CD : tmpSubAssembly.SUFFIX_CD;
                            COLOR_CD = tmpVehicleDetails.PK_ID > 0 ? tmpVehicleDetails.COLOR_CD : tmpSubAssembly.COLOR_CD;
                            MANUAL_CD = tmpVehicleDetails.PK_ID > 0 ? tmpVehicleDetails.MANUAL_CD : tmpSubAssembly.MANUAL_CD;
                            KATASHIKI_CD = tmpVehicleDetails.PK_ID > 0 ? tmpVehicleDetails.MODEL_CD : tmpSubAssembly.KATASHIKI_CD;
                            if (KATASHIKI_CD.Trim() != "")
                            {
                                TB_M_KATASHIKI_MASTER katmaster = new TB_M_KATASHIKI_MASTER();
                                string condition = "where KATASHIKI_CD='" + KATASHIKI_CD.Replace("-", "") + "' ";
                                rc = dbc.Select(ref errorMessage, condition, ref katmaster);
                                if (rc < 0)
                                {
                                    op.returnMessage = errorMessage;
                                    op.returnValue = -2;
                                    return rc;
                                }
                                if (!string.IsNullOrEmpty(katmaster.KATASHIKI_CD))
                                {
                                    whereCondition = " WHERE PK_ID_KATASHIKI="+katmaster.PK_ID+" AND VEHICLE_SUFFIX_CODE = '" + SUFFIX_CD + "' AND IS_ACTIVE = 1";
                                }
                                else
                                {
                                    whereCondition = " WHERE VEHICLE_SUFFIX_CODE = '" + SUFFIX_CD + "' AND IS_ACTIVE = 1";
                                }
                            }
                            else
                            {
                                whereCondition = " WHERE VEHICLE_SUFFIX_CODE = '" + SUFFIX_CD + "' AND IS_ACTIVE = 1";
                            }
                            tB_M_SUFFIX_MASTER = new TB_M_SUFFIX_MASTER();
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_SUFFIX_MASTER);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = -2;
                                return rc;
                            }

                            whereCondition = " WHERE VEHICLE_COLOR_CODE = '" + COLOR_CD + "' AND PK_ID_SUFFIX = " + tB_M_SUFFIX_MASTER.PK_ID + "AND IS_ACTIVE = 1";
                            tB_M_MODEL_COLOR = new TB_M_MODEL_COLOR();
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_MODEL_COLOR);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = -2;
                                return rc;
                            }

                            whereCondition = " WHERE VEHICLE_MANUAL_CODE = '" + MANUAL_CD + "' AND PK_ID_SUFFIX = " + tB_M_SUFFIX_MASTER.PK_ID + "AND IS_ACTIVE = 1";
                            tB_M_MANUAL_SFX_MAP = new TB_M_MANUAL_SFX_MAP();
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_MANUAL_SFX_MAP);
                            SqlInsertQueryTemplate = @"DECLARE @PK_ID_HENKATEN NUMERIC(18,0)
                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                        DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                        DECLARE @PK_ID_SUFFIX NUMERIC(18,0)
                                        DECLARE @PK_ID_COLOR NUMERIC(18,0)
                                        DECLARE @PK_ID_MANUAL NUMERIC(18,0)
                                        DECLARE @PK_ID_SUBASSY NUMERIC(18,0)
                                        DECLARE @CREATED_BY VARCHAR(400)
                                        DECLARE @PK_ID_SHIFT NUMERIC(18,0)
                                        DECLARE @IS_CRITICAL_REQUIRED NUMERIC(1,0)
                                        DECLARE @IS_CRITICAL_GENERATED NUMERIC(1,0)
                                        DECLARE @IS_ACTIVE NUMERIC(1,0)
    
                                        SET @PK_ID_HENKATEN = {0}
                                        SET @PK_ID_PROCESS = {1}
                                        SET @PK_ID_VEHICLE = {2}
                                        SET @PK_ID_SUFFIX = {3}
                                        SET @PK_ID_COLOR = {4}
                                        SET @PK_ID_MANUAL = {5}
                                        SET @PK_ID_SUBASSY = {6}
                                        SET @CREATED_BY = '{7}'
                                        SET @PK_ID_SHIFT = {8}
                                        SET @IS_CRITICAL_REQUIRED = {9}
                                        SET @IS_CRITICAL_GENERATED = {10}
                                        SET @IS_ACTIVE = {11}

                                        INSERT INTO TB_R_HENKATEN_VEHICLE_MAP(
                                        PK_ID_HENKATEN, PK_ID_PROCESS, PK_ID_VEHICLE, PK_ID_SUFFIX,PK_ID_COLOR,PK_ID_MANUAL,PK_ID_SUBASSY,Created_By,Created_Date,PK_ID_SHIFT,IS_CRITICAL_REQUIRED,IS_CRITICAL_GENERATED,IS_ACTIVE)
                                        VALUES(@PK_ID_HENKATEN,@PK_ID_PROCESS,@PK_ID_VEHICLE,@PK_ID_SUFFIX,@PK_ID_COLOR,@PK_ID_MANUAL,@PK_ID_SUBASSY,@CREATED_BY,GETDATE(),@PK_ID_SHIFT,@IS_CRITICAL_REQUIRED,@IS_CRITICAL_GENERATED,@IS_ACTIVE)
                                       ";
                            sParamValues = new List<String>();
                            sParamValues.Add(PK_ID_HENKATEN.ToString());
                            sParamValues.Add(tbmProcessDtls.PK_ID.ToString());
                            if (ip.IsSubAssy)
                            {
                                sParamValues.Add(tmpSubAssembly.PK_ID_VEHICLE == 0 ? "NULL" : tmpSubAssembly.PK_ID_VEHICLE.ToString());
                            }
                            else
                            {
                                sParamValues.Add(tmpVehicleDetails.PK_ID == 0 ? "NULL" : tmpVehicleDetails.PK_ID.ToString());
                            }
                            sParamValues.Add(tB_M_SUFFIX_MASTER.PK_ID.ToString());
                            sParamValues.Add(tB_M_MODEL_COLOR.PK_ID.ToString());
                            sParamValues.Add(tB_M_MANUAL_SFX_MAP.PK_ID.ToString());
                            sParamValues.Add(tmpSubAssembly.PK_ID == 0 ? "NULL" : tmpSubAssembly.PK_ID.ToString());
                            sParamValues.Add(ip.UserId);
                            sParamValues.Add(ip.ShiftId.ToString());
                            sParamValues.Add(ip.HENKATEN_ACTION == "NOT MANAGED" ? "1":"0");
                            sParamValues.Add("0");
                            sParamValues.Add("1");
                            SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dataTable);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = -2;
                                return rc;
                            }
                        }
                        else
                        {
                            DataSet oDsResultsveh = new DataSet();
                            List<String> QuerListsnew = new List<String>();
                           
                            SqlInsertQueryTemplate = @"DECLARE @PK_ID_HENKATEN NUMERIC(18,0)
                                    DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                    DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                    DECLARE @PK_ID_SUFFIX NUMERIC(18,0)
                                    DECLARE @PK_ID_COLOR NUMERIC(18,0)
                                    DECLARE @PK_ID_MANUAL NUMERIC(18,0)
                                    DECLARE @PK_ID_SUBASSY NUMERIC(18,0)
                                    DECLARE @CREATED_BY VARCHAR(400)
                                    DECLARE @PK_ID_SHIFT NUMERIC(18,0)
                                    DECLARE @IS_CRITICAL_REQUIRED NUMERIC(1,0)
                                    DECLARE @IS_CRITICAL_GENERATED NUMERIC(1,0)
                                    DECLARE @IS_ACTIVE NUMERIC(1,0)
    
                                    SET @PK_ID_HENKATEN = {0}
                                    SET @PK_ID_PROCESS = {1}
                                    SET @PK_ID_VEHICLE = {2}
                                    SET @PK_ID_SUFFIX = {3}
                                    SET @PK_ID_COLOR = {4}
                                    SET @PK_ID_MANUAL = {5}
                                    SET @PK_ID_SUBASSY = {6}
                                    SET @CREATED_BY = '{7}'
                                    SET @PK_ID_SHIFT = {8}
                                    SET @IS_CRITICAL_REQUIRED = {9}
                                    SET @IS_CRITICAL_GENERATED = {10}
                                    SET @IS_ACTIVE = {11}

                                    INSERT INTO TB_R_HENKATEN_VEHICLE_MAP(
                                    PK_ID_HENKATEN, PK_ID_PROCESS, PK_ID_VEHICLE, PK_ID_SUFFIX,PK_ID_COLOR,PK_ID_MANUAL,PK_ID_SUBASSY,Created_By,Created_Date,PK_ID_SHIFT,IS_CRITICAL_REQUIRED,IS_CRITICAL_GENERATED,IS_ACTIVE)
                                    VALUES(@PK_ID_HENKATEN,@PK_ID_PROCESS,@PK_ID_VEHICLE,@PK_ID_SUFFIX,@PK_ID_COLOR,@PK_ID_MANUAL,@PK_ID_SUBASSY,@CREATED_BY,GETDATE(),@PK_ID_SHIFT,@IS_CRITICAL_REQUIRED,@IS_CRITICAL_GENERATED,@IS_ACTIVE)
                                
                                        ";
                            if (!ip.IsSubAssy)
                            {
                                foreach (var vehicle in vehicleDetailsDict)
                                {
                                    var vehicledetails = vehicle.Value;
                                    sParamValues = new List<String>();
                                    sParamValues.Add(PK_ID_HENKATEN.ToString());
                                    sParamValues.Add(tbmProcessDtls.PK_ID.ToString());
                                    sParamValues.Add(vehicledetails.PK_ID == 0 ? "NULL" : vehicledetails.PK_ID.ToString());
                                    sParamValues.Add(vehicledetails.SUFFIX_ID.ToString());
                                    sParamValues.Add(vehicledetails.COLOR_ID.ToString());
                                    sParamValues.Add(vehicledetails.MANUAL_ID.ToString());
                                    sParamValues.Add(tmpSubAssembly.PK_ID == 0 ? "NULL" : tmpSubAssembly.PK_ID.ToString());
                                    sParamValues.Add(ip.UserId);
                                    sParamValues.Add(ip.ShiftId.ToString());
                                    sParamValues.Add(ip.HENKATEN_ACTION == "NOT MANAGED" ? "1" : "0");
                                    sParamValues.Add("0");
                                    sParamValues.Add("1");
                                    SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                                    QuerListsnew.Add(SqlQuery);
                                }
                            }
                            else
                            {
                                foreach (var subassy in subAssyDetailsDict)
                                {
                                    var vehicledetails = subassy.Value;
                                    sParamValues = new List<String>();
                                    sParamValues.Add(PK_ID_HENKATEN.ToString());
                                    sParamValues.Add(tbmProcessDtls.PK_ID.ToString());
                                    sParamValues.Add(vehicledetails.PK_ID_VEHICLE == 0 ? "NULL" : vehicledetails.PK_ID_VEHICLE.ToString());
                                    sParamValues.Add(vehicledetails.SUFFIX_ID.ToString());
                                    sParamValues.Add(vehicledetails.COLOR_ID.ToString());
                                    sParamValues.Add(vehicledetails.MANUAL_ID.ToString());
                                    sParamValues.Add(vehicledetails.PK_ID == 0 ? "NULL" : vehicledetails.PK_ID.ToString());
                                    sParamValues.Add(ip.UserId);
                                    sParamValues.Add(ip.ShiftId.ToString());
                                    sParamValues.Add(ip.HENKATEN_ACTION == "NOT MANAGED" ? "1" : "0");
                                    sParamValues.Add("0");
                                    sParamValues.Add("1");
                                    SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                                    QuerListsnew.Add(SqlQuery);
                                }
                            }

                            if (QuerListsnew.Count > 0)
                            {
                                rc = dbc.ExecuteSql(ref errorMessage, QuerListsnew, ref oDsResultsveh);
                                if (rc < 0)
                                {
                                    log.Error("Error:" + errorMessage);
                                    op.returnMessage = errorMessage;
                                    op.returnValue = -2;
                                    return rc;
                                }
                            }
                        }
                    }
                    else
                    {
                        if(ip.PK_ID_SUFFIX != null && ip.PK_ID_SUFFIX.Count > 0)
                        {
                            SqlInsertQueryTemplate = string.Empty;
                            SqlInsertQueryTemplate = @"
                                                        DECLARE @PK_ID_HENKATEN NUMERIC(18, 0);
                                                        DECLARE @PK_ID_PROCESS NUMERIC(18, 0);
                                                        DECLARE @CreatedBy VARCHAR(20);
                                                        DECLARE @SELECTION_CRITERIA NUMERIC(1, 0);
                                                        DECLARE @SuffixList NVARCHAR(MAX);
                                                        DECLARE @ColorList NVARCHAR(MAX);
                                                        DECLARE @ManualList NVARCHAR(MAX);

                                                        SET @PK_ID_HENKATEN = {0};
                                                        SET @PK_ID_PROCESS = {1};
                                                        SET @CreatedBy = '{2}';
                                                        SET @SELECTION_CRITERIA = {3};
                                                        SET @SuffixList = '{4}';
                                                        SET @ColorList = '{5}';
                                                        SET @ManualList = '{6}';

                                                        WITH SuffixTable AS (
                                                            SELECT VALUE AS PK_ID_SUFFIX
                                                            FROM STRING_SPLIT(@SuffixList, ',')
                                                        ),
                                                        ColorTable AS (
                                                            SELECT VALUE AS PK_ID_COLOR
                                                            FROM STRING_SPLIT(@ColorList, ',')
                                                        ),
                                                        ManualTable AS (
                                                            SELECT DISTINCT PK_ID_SUFFIX, PK_ID AS PK_ID_MANUAL
                                                            FROM TB_M_MANUAL_SFX_MAP 
                                                            WHERE IS_ACTIVE = 1 AND PK_ID IN (SELECT VALUE FROM STRING_SPLIT(@ManualList, ','))
                                                        ),
                                                        ManualColorTable AS (
                                                         {7}
                                                        )

                                                        INSERT INTO TB_R_HENKATEN_SFX_MAP (
                                                            PK_ID_HENKATEN,
                                                            PK_ID_PROCESS,
                                                            PK_ID_SUFFIX,
                                                            PK_ID_COLOR,
                                                            SELECTION_CRITERIA,
                                                            PK_ID_MANUAL,
                                                            Created_By,
                                                            Created_Date,
                                                            PK_ID_MODEL
                                                        )
                                                        SELECT 
                                                            @PK_ID_HENKATEN AS PK_ID_HENKATEN,
                                                            @PK_ID_PROCESS AS PK_ID_PROCESS,
                                                            MSFM.PK_ID_SUFFIX,
                                                            MCL.PK_ID_COLOR,
                                                            @SELECTION_CRITERIA AS SELECTION_CRITERIA,
                                                            MCL.PK_ID_MANUAL,
                                                            @CreatedBy AS Created_By,
                                                            GETDATE() AS Created_Date,
                                                            COLOR.PK_ID_MODEL
                                                        FROM 
                                                            ManualColorTable MCL
                                                        INNER JOIN TB_M_MANUAL_SFX_MAP MSFM ON MSFM.PK_ID = MCL.PK_ID_MANUAL
                                                        INNER JOIN 
                                                            TB_M_MODEL_COLOR COLOR 
                                                            ON COLOR.PK_ID = MCL.PK_ID_COLOR
                                                            AND COLOR.PK_ID_SUFFIX = MSFM.PK_ID_SUFFIX
                                                        ";

                            sParamValues = new List<string>();

                            // Join the suffix and color lists as comma-separated strings of IDs
                            string suffixList = string.Join(",", ip.PK_ID_SUFFIX.Select(x => x.ToString()));
                            string colorList = string.Join(",", ip.PK_ID_COLOR.Select(x => x.ToString()));
                            string ManualList = string.Join(",", ip.PK_ID_MANUAL.Select(x => x.ToString()));
                            var manualColor = string.Join("\nUNION ALL\n", ip.ManualColorList.Select(x => $"SELECT {x.manual} AS PK_ID_MANUAL, {x.color} AS PK_ID_COLOR"));

                            // Add all parameters to the list in the order required by the SQL template
                            sParamValues.Add(PK_ID_HENKATEN.ToString());            // {0}
                            sParamValues.Add(tbmProcessDtls.PK_ID.ToString());      // {1}
                            sParamValues.Add(ip.UserId.ToString());                 // {2}
                            sParamValues.Add(ip.SELECTED_CRITERIA.ToString());      // {3}
                            sParamValues.Add(suffixList);                           // {4}
                            sParamValues.Add(colorList);                            // {5}
                            sParamValues.Add(ManualList);
                            sParamValues.Add(manualColor);
                            // Format the final SQL query using the SQL template and parameter values
                            SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());

                            // Execute the query
                            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);

                            // Handle errors if execution fails
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = -2;
                                return rc;
                            }


                            // code for adding start vehicle
                            //SUFFIX_CD = tmpVehicleDetails.PK_ID > 0 ? tmpVehicleDetails.SUFFIX_CD : tmpSubAssembly.SUFFIX_CD;
                            //COLOR_CD = tmpVehicleDetails.PK_ID > 0 ? tmpVehicleDetails.COLOR_CD : tmpSubAssembly.COLOR_CD;
                            //MANUAL_CD = tmpVehicleDetails.PK_ID > 0 ? tmpVehicleDetails.MANUAL_CD : tmpSubAssembly.MANUAL_CD;

                            //whereCondition = " WHERE VEHICLE_SUFFIX_CODE = '" + SUFFIX_CD + "' AND IS_ACTIVE = 1";
                            //tB_M_SUFFIX_MASTER = new TB_M_SUFFIX_MASTER();
                            //rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_SUFFIX_MASTER);
                            //if (rc < 0)
                            //{
                            //    op.returnMessage = errorMessage;
                            //    op.returnValue = -2;
                            //    return rc;
                            //}

                            //whereCondition = " WHERE VEHICLE_COLOR_CODE = '" + COLOR_CD + "' AND PK_ID_SUFFIX = " + tB_M_SUFFIX_MASTER.PK_ID + "AND IS_ACTIVE = 1";
                            //tB_M_MODEL_COLOR = new TB_M_MODEL_COLOR();
                            //rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_MODEL_COLOR);
                            //if (rc < 0)
                            //{
                            //    op.returnMessage = errorMessage;
                            //    op.returnValue = -2;
                            //    return rc;
                            //}

                            //whereCondition = " WHERE VEHICLE_MANUAL_CODE = '" + MANUAL_CD + "' AND PK_ID_SUFFIX = " + tB_M_SUFFIX_MASTER.PK_ID + "AND IS_ACTIVE = 1";
                            //tB_M_MANUAL_SFX_MAP = new TB_M_MANUAL_SFX_MAP();
                            //rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_MANUAL_SFX_MAP);

                            //SqlInsertQueryTemplate = @"DECLARE @PK_ID_HENKATEN NUMERIC(18,0)
                            //            DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                            //            DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                            //            DECLARE @PK_ID_SUFFIX NUMERIC(18,0)
                            //            DECLARE @PK_ID_COLOR NUMERIC(18,0)
                            //            DECLARE @PK_ID_MANUAL NUMERIC(18,0)
                            //            DECLARE @PK_ID_SUBASSY NUMERIC(18,0)
                            //            DECLARE @CREATED_BY VARCHAR(400)
                            //            DECLARE @PK_ID_SHIFT NUMERIC(18,0)

                            //            SET @PK_ID_HENKATEN = {0}
                            //            SET @PK_ID_PROCESS = {1}
                            //            SET @PK_ID_VEHICLE = {2}
                            //            SET @PK_ID_SUFFIX = {3}
                            //            SET @PK_ID_COLOR = {4}
                            //            SET @PK_ID_MANUAL = {5}
                            //            SET @PK_ID_SUBASSY = {6}
                            //            SET @CREATED_BY = '{7}'
                            //            SET @PK_ID_SHIFT = {8}

                            //            INSERT INTO TB_R_HENKATEN_VEHICLE_MAP(
                            //            PK_ID_HENKATEN, PK_ID_PROCESS, PK_ID_VEHICLE, PK_ID_SUFFIX,PK_ID_COLOR,PK_ID_MANUAL,PK_ID_SUBASSY,Created_By,Created_Date,PK_ID_SHIFT)
                            //            VALUES(@PK_ID_HENKATEN,@PK_ID_PROCESS,@PK_ID_VEHICLE,@PK_ID_SUFFIX,@PK_ID_COLOR,@PK_ID_MANUAL,@PK_ID_SUBASSY,@CREATED_BY,GETDATE(),@PK_ID_SHIFT)
                            //           ";
                            //sParamValues = new List<String>();
                            //sParamValues.Add(PK_ID_HENKATEN.ToString());
                            //sParamValues.Add(tbmProcessDtls.PK_ID.ToString());
                            //sParamValues.Add(tmpVehicleDetails.PK_ID == 0 ? "NULL" : tmpVehicleDetails.PK_ID.ToString());
                            //sParamValues.Add(tB_M_SUFFIX_MASTER.PK_ID.ToString());
                            //sParamValues.Add(tB_M_MODEL_COLOR.PK_ID.ToString());
                            //sParamValues.Add(tB_M_MANUAL_SFX_MAP.PK_ID.ToString());
                            //sParamValues.Add(tmpSubAssembly.PK_ID == 0 ? "NULL" : tmpSubAssembly.PK_ID.ToString());
                            //sParamValues.Add(ip.UserId);
                            //sParamValues.Add(ip.ShiftId.ToString());
                            //SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                            //rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dataTable);
                            //if (rc < 0)
                            //{
                            //    op.returnMessage = errorMessage;
                            //    op.returnValue = -2;
                            //    return rc;
                            //}

                        }

                    }
                    #endregion

                    //#region DefinedHenkaten
                    //if (!ip.IsPredefinedHenkaten)
                    //{
                        
                    //    List<TB_M_DEFINED_HENKATHEN> tmpDefinedHenkathen = new List<TB_M_DEFINED_HENKATHEN>();
                    //    TB_M_DEFINED_HENKATHEN tB_M_DEFINED_HENKATHEN = new TB_M_DEFINED_HENKATHEN();
                    //    tB_M_DEFINED_HENKATHEN.PK_ID_PLANT = tbmProcessDtls.PK_ID_PLANT;
                    //    tB_M_DEFINED_HENKATHEN.PK_ID_DIVISION = tbmProcessDtls.PK_ID_DIVISION;
                    //    tB_M_DEFINED_HENKATHEN.PK_ID_HENKATHEN_CATEGORY = Convert.ToDecimal( ip.PK_ID_CATEGORY);
                    //    tB_M_DEFINED_HENKATHEN.PK_ID_HENKATHEN_CONDITION = Convert.ToDecimal( ip.PK_ID_CONDITION);
                    //    tB_M_DEFINED_HENKATHEN.HENKATHEN_DESCRIPTION = ip.HENKATEN_DESCRIPTION;
                    //    tB_M_DEFINED_HENKATHEN.IS_ACTIVE = true;
                    //    tB_M_DEFINED_HENKATHEN.PHOTO_PATH = PHOTO_PATH;
                    //    tB_M_DEFINED_HENKATHEN.CREATED_BY = ip.UserId;
                    //    tB_M_DEFINED_HENKATHEN.DEFINED_HENKATHEN_NAME = ip.HENKATEN_NAME;
                    //    tB_M_DEFINED_HENKATHEN.CREATED_DATE = DateTime.Now;
                    //    tmpDefinedHenkathen.Add(tB_M_DEFINED_HENKATHEN);

                    //    log.Info("SavingObject :  " + Serialize(tmpDefinedHenkathen));
                    //    rc = dbc.Save(ref errorMessage, ref tmpDefinedHenkathen);
                    //    if (rc < 0)
                    //    {
                    //        log.Error("Error: " + errorMessage);
                    //        op.returnMessage = errorMessage;
                    //        op.returnValue = rc;
                    //        return rc;
                    //    }

                    //}
                    //#endregion

                    # region Pending Inspection for Not Managed
                    if (ip.HENKATEN_ACTION.ToUpper() == "NOT MANAGED")
                    {
                        TB_M_DIVISION_MASTER tbmDivision = new TB_M_DIVISION_MASTER();
                        whereCondition = " WHERE PK_ID = " + tbmProcessDtls.PK_ID_DIVISION;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tbmDivision);
                        string emailList = tbmDivision.EMAIL;
                        SendEmail(ref ip, emailList);
                    }
                    #endregion

                    return rc;

                }
                else
                {
                    op.returnMessage = "Provided input not required for validation";
                    op.returnValue = -2;
                    return -2;
                }
                

                return rc;
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = -2;
                return -2;
            }


        }

        public void SendEmail(ref AddHenkatenIP ip, string bcpEmail)
        {
            string currentDateTime = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
            string excelDateTime = DateTime.Now.ToString("yyyyMMdd_HHmmss");

            log.Info("Sending mail initiated");

            try

            {
                string currentDate = DateTime.Now.ToString("dd-MM-yyyy");

                string Mailserverengine = "OutLook";

                if (Mailserverengine.Trim().ToUpper() == "OUTLOOK")

                {

                    string strMailServer = ip.ipAddress;

                    string strUserName = ip.UserName;

                    string strPassword = ip.Password;

                    string strMailFrom = ip.UserName;

                    int smptPortNo = int.Parse(ip.strMailPortNo);

                    bool smptSSL = bool.Parse(ip.SMTPEnableSSL);

                    string hTem = ip.htmlTemplate;


                    hTem = hTem.Replace("@USERNAME", ip.UserId);
                    hTem = hTem.Replace("@Date", currentDateTime);
                    hTem = hTem.Replace("@HenkatenName", ip.HENKATEN_NAME);
                    hTem = hTem.Replace("@ProcessName", ip.PROCESS_NAME);
                    hTem = hTem.Replace("@CategoryName", ip.HENKATHEN_CATEGORY_NAME);
                    hTem = hTem.Replace("@ConditionName", ip.HENKATHEN_CONDITION_NAME);
                    hTem = hTem.Replace("@CreatedShift", ip.SHIFT_NAME);
                    hTem = hTem.Replace("@CreatedDate", currentDateTime);
                    hTem = hTem.Replace("@ActionStatement", ip.HENKATEN_ACTION);

                    MailMessage mailMessage = new MailMessage();

                    SmtpClient smtpClient = new SmtpClient(strMailServer, smptPortNo);

                    System.Net.NetworkCredential networkCredential = new System.Net.NetworkCredential(strUserName, strPassword);

                    mailMessage.From = new System.Net.Mail.MailAddress(strMailFrom);

                    string[] arrMailTo = new string[] { bcpEmail };
                    //if (!string.IsNullOrEmpty(bcpEmail))
                    //{
                    //    arrMailTo = bcpEmail
                    //                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    //                .Select(email => email.Trim())
                    //                .ToArray();
                    //}

                    foreach (string MailTo in arrMailTo)

                    {

                        if (MailTo.Trim() != "")

                            mailMessage.To.Add(MailTo);

                    }

                    mailMessage.Subject = "Henkaten Management";

                    mailMessage.Body = @hTem;

                    

                    mailMessage.Priority = MailPriority.Normal;

                    mailMessage.BodyEncoding = System.Text.Encoding.Default;

                    mailMessage.IsBodyHtml = true;

                

                    smtpClient.EnableSsl = true;

                    smtpClient.UseDefaultCredentials = false;

                    smtpClient.Credentials = networkCredential;

                    try

                    {

                        
                        smtpClient.Send(mailMessage);

                        log.Info("Email sent successfully.");

                    }

                    catch (Exception ex)
                    {

                        log.Error("Mail sending failed : " + ex.Message);

                    }

                    log.Info("Mail sent");

                }

            }

            catch (Exception ex)

            {

                log.Error("An error occurred in SendEmail: " + ex.Message);

            }
        }


    }
}
