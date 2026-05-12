using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.Models;
using VDEM.Lib.Database;
using Xamarin.Forms;
using VDEM.Lib.Interface.DefectDetails;
using Prism.Mvvm;
using VDEM.Lib.Interface.DefectDetailsInlineRepair;
using SQLitePCL;
using Android.Media.Effect;
using static Android.Graphics.ColorSpace;
using static Android.Content.ClipData;
using VDEM.Lib.Interface.MasterData;

namespace VDEM.Mobile.Database
{
    public class DBConnection : BindableBase
    {
        private readonly SQLiteConnection _sqlConn;
        private decimal _katashikiId;
        public decimal katashikiId
        {
            get { return _katashikiId; }
            set { SetProperty(ref _katashikiId, value); }
        }
        private decimal _suffixId;
        public decimal SuffixId
        {
            get { return _suffixId; }
            set { SetProperty(ref _suffixId, value); }
        }
        private decimal _processId;
        public decimal ProcessId
        {
            get { return _processId; }
            set { SetProperty(ref _processId, value); }
        }
        private decimal _colorId;
        public decimal ColorId
        {
            get { return _colorId; }
            set { SetProperty(ref _colorId, value); }
        }
        private decimal _manualId;
        public decimal ManualId
        {
            get { return _manualId; }
            set { SetProperty(ref _manualId, value); }
        }
        private List<TB_M_DEFECT_PRIORITY_MASTER> _defectPriority;
        public List<TB_M_DEFECT_PRIORITY_MASTER> DefectPriority
        {
            get { return _defectPriority; }
            set { SetProperty(ref _defectPriority, value); }
        }
        public class ProcessDetails
        {
            public string ProcessName { get; set; }
            public string ProcessCode { get; set; }
            //public decimal LineId { get; set; }    
            //public string LineCode { get; set; }
            public bool IsRabbitChase { get; set; }
            public bool IsLastProcess { get; set; }
        }
        public class DataCounts
        {
            public int MasterDataCount { get; set; }
            public int MappedDataCount { get; set; }
            public int LastSchedulePkId { get; set; }
            public int LastModifiedSchedulePkId { get; set; }
        }
        


        public DBConnection()
        {
            _sqlConn = DependencyService.Get<ISqlConnection>().Connection();
            var CreateCriticalPart = "CREATE TABLE IF NOT EXISTS TB_M_CRITICAL_PART (ENG_NO VARCHAR(30), VIN VARCHAR(30), KEY_NO VARCHAR(30), ENG_PREFIX VARCHAR(30), CNG_TANKID VARCHAR(30), FUEL_TYPE VARCHAR(30), VINMS VARCHAR(50))";
            ExecuteQueries(CreateCriticalPart);

            //To add zome master in local DB
            var CreateZoneMaster = "CREATE TABLE IF NOT EXISTS TB_M_ZONE_MASTER (PK_ID NUMERIC, ZONE_CODE TEXT, ZONE_NAME TEXT, IS_ACTIVE INTEGER, PRIMARY KEY(PK_ID));";
            ExecuteQueries(CreateZoneMaster);

            var InsertZoneQuery = "INSERT OR IGNORE INTO TB_M_ZONE_MASTER VALUES(1,'VZ01','Zone A',1),(2,'VZ02','Zone B',1), (3,'VZ06','Zone Otr C',1),(5,'VZ08','Zone Otr D',1),(6,'VZ03','Zone Inr C',1),(8,'VZ05','Zone Inr D',1)";
            ExecuteQueries(InsertZoneQuery);
            try
            {
                var AddImageColumn = "ALTER TABLE TB_R_VEH_DEFECT_H ADD COLUMN DEFECT_IMAGE_IN_BYTE TEXT";
                ExecuteQueries(AddImageColumn);
            }
            catch
            {
            }
            try
            {
                var AddImageBoolColumn = "ALTER TABLE TB_R_VEH_DEFECT_H ADD COLUMN IS_CHECKITEM_DEFECT INTEGER";
                ExecuteQueries(AddImageBoolColumn);
            }
            catch
            {
            }
            try
            {
                var AddImageBoolColumn = "ALTER TABLE TB_R_VEH_DEFECT_H ADD COLUMN CHECKDEFECT_IMAGE_IN_BYTE TEXT";
                ExecuteQueries(AddImageBoolColumn);
            }
            catch
            {
            }
            try
            {
                var AddZoneIdColumn = "ALTER TABLE TB_R_VEH_DEFECT_H ADD COLUMN PK_ID_ZONE INTEGER";
                ExecuteQueries(AddZoneIdColumn);
            }
            catch
            {
            }
            try
            {
                var AddZoneIdColumn = "ALTER TABLE TB_M_CRITICAL_PART ADD COLUMN VINMS VARCHAR(50)";
                ExecuteQueries(AddZoneIdColumn);
            }
            catch
            {
            }
            ClearAllDefects();
            ClearAllDefectForInlineRepair();
            DeletePendingVehicleMiss();
            ClearHenkatenDetails();
        }
        public void ClearAllDefects()
        {
            _sqlConn.DeleteAll<TB_R_VEH_DEFECT_H>();
            _sqlConn.DeleteAll<DefectInfo>();
            if (GlobalSettings.Instance.IsPendingInspectionMain)
            {
                // Check if TB_M_PENDING_SELECTED is empty
                var pendingSelectedCount = _sqlConn.Table<TB_M_PENDING_SELECTED>().Count();
                if (pendingSelectedCount == 0)
                {
                    _sqlConn.DeleteAll<TB_M_CRITICAL_PART>();
                }
            }
            else
            {
                _sqlConn.DeleteAll<TB_M_CRITICAL_PART>();
            }
           
        }
        public void ClearAllDefects_RabbitChase()
        {
            _sqlConn.DeleteAll<TB_R_VEH_DEFECT_H>();
            _sqlConn.DeleteAll<DefectInfo>();
            //_sqlConn.DeleteAll<TB_M_CRITICAL_PART>();
          
        }
        public void ClearPendingDefects()
        {
            _sqlConn.DeleteAll<TB_M_PENDING_SELECTED>();
        } 
        public void DeleteDefects()
        {
            _sqlConn.DeleteAll<TB_R_DEFECT_DETAILS>();
        }
        public void ClearAllDefectForInlineRepair()
        {
            _sqlConn.DeleteAll<TB_R_VEH_DEFECT_H>();
            _sqlConn.DeleteAll<DefectInfo>();
            _sqlConn.DeleteAll<TB_M_CRITICAL_PART>();
            _sqlConn.DeleteAll<TB_R_DEFECT_SUMMARY>();
            _sqlConn.DeleteAll<TB_R_DEFECT_DETAILS>();
            
        }

    
        public void ClearHenkatenDetails()
        {
            try
            {
                _sqlConn.DeleteAll<TB_R_ADDHENKATEN_DETAILS>();
                _sqlConn.DeleteAll<TB_R_HENKATEN_COLOR_DETAILS>();
                _sqlConn.DeleteAll<TB_R_HENKATEN_SUFFIX_DETAILS>();
            }
            catch(Exception ex)
            {

            }
            

        }
        #region Rabbit Chase
        public bool IsFamilyFirstProcess(string processCode)
        {
            // Step 1: Get the PK_ID of the process based on the provided processCode
            var processId = _sqlConn.Table<TB_M_PROCESS_MASTER>()
                .Where(x => x.PROCESS_CODE.Equals(processCode) && x.IS_ACTIVE == true)
                .Select(x => x.PK_ID)
                .FirstOrDefault();

            // Step 2: Check if the processId is valid
            if (processId != null)
            {
                // Step 3: Query the TB_M_RABBITCHASE_FAMILY table to check for PROCESS_ORDER = 1
                var isFamilyFirst = _sqlConn.Table<TB_M_RABBITCHASE_FAMILY>()
                    .Any(x => x.PK_ID_PROCESS == processId && x.PROCESS_ORDER == 1 && x.IS_ACTIVE == true); // Assuming PK_ID_LINE relates to the processId

                return isFamilyFirst; // Return true if found, otherwise false
            }

            return false; // Return false if no matching processId was found
        }

        public void SaveVehicleInfo(string vehicleInfoCode)
        {
            var vehicleData = _sqlConn.Table<TB_R_VEHICLE>().ToList();

            if (vehicleData.Count > 0)
            {
                var existingVehicle = _sqlConn.Table<TB_R_VEHICLE>().FirstOrDefault(x => x.PK_ID == 1);
                if (existingVehicle != null)
                {
                    string updateQuery = "UPDATE TB_R_VEHICLE SET VEHICLE_INFO_CODE = ? WHERE PK_ID = ?";
                    _sqlConn.Execute(updateQuery, vehicleInfoCode, 1);
                }
            }
            else
            {
                _sqlConn.Insert(new TB_R_VEHICLE
                {
                    PK_ID = 1,
                    VEHICLE_INFO_CODE = vehicleInfoCode
                });
            }
        }


        public void CopyFamilyRecordsToProcessTable(string processCode)
        {
            // Step 1: Get the PK_ID of the process based on the provided processCode
            var processId = _sqlConn.Table<TB_M_PROCESS_MASTER>()
                .Where(x => x.PROCESS_CODE.Equals(processCode) && x.IS_ACTIVE == true)
                .Select(x => x.PK_ID)
                .FirstOrDefault();

            // Step 2: Check if the processId is valid
            if (processId != null)
            {
                // Step 3: Check if it's the first family process (PROCESS_ORDER = 1)
                var familyName = _sqlConn.Table<TB_M_RABBITCHASE_FAMILY>()
                    .Where(x => x.PK_ID_PROCESS == processId && x.PROCESS_ORDER == 1 && x.IS_ACTIVE == true)
                    .Select(x => x.FAMILY_NAME)
                    .FirstOrDefault();

                // Step 4: If a familyName is found, get all records with that familyName
                if (!string.IsNullOrEmpty(familyName))
                {
                    var familyRecords = _sqlConn.Table<TB_M_RABBITCHASE_FAMILY>()
                        .Where(x => x.FAMILY_NAME.Equals(familyName) && x.IS_ACTIVE == true)
                        .ToList();

                    // Step 5: Ensure the target table exists before inserting records
                    CreateAndInsertFamilyProcessRecords(familyRecords);
                }
            }
        }

        private void CreateAndInsertFamilyProcessRecords(List<TB_M_RABBITCHASE_FAMILY> familyRecords)
        {
            // Step 1: Check if the table exists in the database
            var tableExists = _sqlConn.GetTableInfo("TB_M_RABBITCHASE_FAMILY_PROCESS").Any();

            // Step 2: If the table does not exist, create it
            if (!tableExists)
            {
                _sqlConn.Execute(@"
                                    CREATE TABLE TB_M_RABBITCHASE_FAMILY_PROCESS (
                                        PK_ID INTEGER PRIMARY KEY,
                                        PK_ID_PLANT INTEGER,
                                        PK_ID_DIVISION INTEGER,
                                        PK_ID_DEPARTMENT INTEGER,
                                        PK_ID_LINE INTEGER,
                                        PK_ID_PROCESS INTEGER,
                                        FAMILY_NAME TEXT,
                                        PROCESS_ORDER INTEGER,
                                        SL_NO INTEGER,
                                        IS_ACTIVE BOOLEAN
                                    );
                                ");
            }

            // Step 3: Check if the table is empty
            var isTableEmpty = !_sqlConn.Table<TB_M_RABBITCHASE_FAMILY_PROCESS>().Any();

            // Step 4: Insert records only if the table is empty
            if (isTableEmpty)
            {
                foreach (var record in familyRecords)
                {
                    var newProcessRecord = new TB_M_RABBITCHASE_FAMILY_PROCESS
                    {
                        PK_ID = record.PK_ID,
                        PK_ID_PLANT = record.PK_ID_PLANT,
                        PK_ID_DIVISION = record.PK_ID_DIVISION,
                        PK_ID_DEPARTMENT = record.PK_ID_DEPARTMENT,
                        PK_ID_LINE = record.PK_ID_LINE,
                        PK_ID_PROCESS = record.PK_ID_PROCESS,
                        FAMILY_NAME = record.FAMILY_NAME,
                        PROCESS_ORDER = record.PROCESS_ORDER,
                        SL_NO = record.SL_NO,
                        IS_ACTIVE = record.IS_ACTIVE
                    };

                    _sqlConn.Insert(newProcessRecord);
                }
            }
        }
        public ProcessDetails GetNextProcess()
        {
            var processDetails = new ProcessDetails();
            var nextProcessRecord = _sqlConn.Table<TB_M_RABBITCHASE_FAMILY_PROCESS>()
                .Where(x => x.PROCESS_ORDER > 1 && x.IS_ACTIVE == true)
                .OrderBy(x => x.PROCESS_ORDER)
                .FirstOrDefault();

            processDetails.IsRabbitChase = true;

            if (nextProcessRecord == null)
            {
                nextProcessRecord = _sqlConn.Table<TB_M_RABBITCHASE_FAMILY_PROCESS>()
                    .Where(x => x.PROCESS_ORDER == 1 && x.IS_ACTIVE == true)
                    .FirstOrDefault();
                processDetails.IsRabbitChase = false;
            }


            if (nextProcessRecord != null)
            {
                ProcessId = nextProcessRecord.PK_ID_PROCESS;

                processDetails.ProcessName = _sqlConn.Table<TB_M_PROCESS_MASTER>()
                    .Where(x => x.PK_ID == ProcessId && x.IS_ACTIVE == true)
                    .Select(x => x.PROCESS_NAME)
                    .FirstOrDefault();

                processDetails.ProcessCode = _sqlConn.Table<TB_M_PROCESS_MASTER>()
                    .Where(x => x.PK_ID == ProcessId && x.IS_ACTIVE == true)
                    .Select(x => x.PROCESS_CODE)
                    .FirstOrDefault();
                //processDetails.LineId = _sqlConn.Table<TB_M_PROCESS_MASTER>()
                //    .Where(x => x.PK_ID == ProcessId && x.IS_ACTIVE == true)
                //    .Select(x => x.PK_ID_LINE)
                //    .FirstOrDefault();
                //processDetails.LineCode = _sqlConn.Table<TB_M_LINE_MASTER>()
                //    .Where(x => x.PK_ID == processDetails.LineId && x.IS_ACTIVE == true)
                //    .Select(x => x.LINE_CODE)
                //    .FirstOrDefault();
                if (!processDetails.IsRabbitChase)
                {
                    
                    processDetails.IsLastProcess = true;
                }

                string deleteQuery = "DELETE FROM TB_M_RABBITCHASE_FAMILY_PROCESS WHERE PK_ID = ?";

                _sqlConn.Execute(deleteQuery, nextProcessRecord.PK_ID);
            }

            return processDetails;
        }

        public bool ValueOfFamilyRecords()
        {
            var hasRecords = _sqlConn.Table<TB_M_RABBITCHASE_FAMILY_PROCESS>()
                     .Any(x => x.IS_ACTIVE == true);
            return hasRecords;
        }

        public void DeleteAllFamilyProcessRecords()
        {
            try
            {
                _sqlConn.DeleteAll<TB_M_RABBITCHASE_FAMILY_PROCESS>();
            }
            catch(Exception ex)
            {

            }
            
        }

        public void AbortIsRabbitChase()
        {
            try
            {
                if(_sqlConn.Table<TB_M_RABBITCHASE_FAMILY_PROCESS>().Count() > 0)
                {
                    var processDetails = new ProcessDetails();

                    var nextProcessRecord = _sqlConn.Table<TB_M_RABBITCHASE_FAMILY_PROCESS>()
                            .Where(x => x.PROCESS_ORDER == 1 && x.IS_ACTIVE == true)
                            .FirstOrDefault();
                    var ProcessId = nextProcessRecord.PK_ID_PROCESS;

                    processDetails.ProcessName = _sqlConn.Table<TB_M_PROCESS_MASTER>()
                            .Where(x => x.PK_ID == ProcessId && x.IS_ACTIVE == true)
                            .Select(x => x.PROCESS_NAME)
                            .FirstOrDefault();

                    processDetails.ProcessCode = _sqlConn.Table<TB_M_PROCESS_MASTER>()
                        .Where(x => x.PK_ID == ProcessId && x.IS_ACTIVE == true)
                        .Select(x => x.PROCESS_CODE)
                        .FirstOrDefault();

                    GlobalSettings.Instance.GlobalProcessCode = processDetails.ProcessCode;
                    GlobalSettings.Instance.GlobalProcessName = processDetails.ProcessName;
                }
                
            }
            catch(Exception ex)
            {

            }
            

        }


        #endregion
        #region VHMS
        public List<TB_M_MODEL_MASTER> GetModelMasterList()
        {
            return _sqlConn.Table<TB_M_MODEL_MASTER>()
                   .Where(x => x.IS_ACTIVE == true)
                   .OrderBy(x => x.MODEL_NAME)
                   .ToList();
        }
        public List<TB_M_TYPEMASTER> GetTypeMasterList()
        {
            return _sqlConn.Table<TB_M_TYPEMASTER>()
                   .Where(x => x.Is_Active == true)
                   .OrderBy(x => x.PK_ID)
                   .ToList();
        }
        public class DynamicResult
        {
            public string Value { get; set; }
        }

        public bool GetLineIsHenkatenMandatory(decimal lineCode)
        {
            var recordExists = _sqlConn.Table<TB_M_LINE_MASTER>()
                    .Any(x => x.PK_ID == lineCode && x.IS_HENKATEN_MANDATORY == true && x.IS_ACTIVE == true);
            return recordExists;
        }
        public bool GetGroupIsHenkatenMandatory(decimal groupCode)
        {
            var lineIds = _sqlConn.Table<TB_M_GROUP_MASTER>()
              .Where(g => g.PK_ID == groupCode)
              .Select(g => g.PK_ID_LINE)
              .FirstOrDefault();

            var recordExists = _sqlConn.Table<TB_M_LINE_MASTER>()
                .Any(line => line.PK_ID == lineIds &&
                             line.IS_HENKATEN_MANDATORY == true &&
                             line.IS_ACTIVE == true);
            return recordExists;
        }
        public bool GetProcessIsHenkatenMandatory(decimal Processcode)
        {
            var lineIds = _sqlConn.Table<TB_M_PROCESS_MASTER>()
                .Where(p => p.PK_ID == Processcode)
                .Select(p => p.PK_ID_LINE)
                .FirstOrDefault();

            var recordExists = _sqlConn.Table<TB_M_LINE_MASTER>()
                .Any(line => line.PK_ID == lineIds &&
                             line.IS_HENKATEN_MANDATORY == true &&
                             line.IS_ACTIVE == true);
            return recordExists;
        }

        #endregion
        public List<TB_M_LINE_MASTER> GetLineList()
        {
            var data = _sqlConn.Table<TB_M_LINE_MASTER>().Where(x => x.IS_ACTIVE == true).ToList();
            return data;
        }
        public TB_M_DIVISION_MASTER GetDivisionByShopId(int shopId)
        {
            var data = _sqlConn.Table<TB_M_DIVISION_MASTER>()
                               .FirstOrDefault(x => x.IS_ACTIVE == true && x.PK_ID_DEFECT_RESP_SHOP == shopId);
            return data;
        }

        public string GetDivisionCode(int divId)
        {
            string shop_cd = string.Empty;
            try
            {
                shop_cd = _sqlConn.Table<TB_M_DIVISION_MASTER>().Where(x => x.PK_ID == divId).FirstOrDefault().DIVISION_CODE;

            }
            catch (Exception ex)
            {
                shop_cd = "";
            }
            return shop_cd;

        }
        public List<TB_M_LINE_PITCH_MASTER> GetLinePitchList()
        {
            var data = _sqlConn.Table<TB_M_LINE_PITCH_MASTER>()
                               .Where(x => x.IS_ACTIVE == true)
                               .ToList();
            return data;
        }

        public List<TB_M_PROCESS_MASTER> GetProcessList()
        {
            var data = _sqlConn.Table<TB_M_PROCESS_MASTER>().Where(x => x.IS_ACTIVE == true).ToList();
            return data;
        }
        public TB_M_HENKATEN_DETAILS GetHenkatenList()
        {
            // Return the queryable data directly
            return _sqlConn.Table<TB_M_HENKATEN_DETAILS>().FirstOrDefault();
        }
        public List<TB_M_CRITICAL_CHECKITEMS> GetCriticalCheckItems()
        {
            var data = _sqlConn.Table<TB_M_CRITICAL_CHECKITEMS>().ToList();
            return data;
        }
        public string GetProcessCategoryById(decimal processId)
        {
            try
            {
                var data = _sqlConn.Table<TB_M_PROCESS_MASTER>()
                               .FirstOrDefault(x => x.PK_ID == processId);

                return data?.PROCESS_CATEGORY ?? string.Empty;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }


        public int GetProcessPendingIdFromConfiguration(string plantCode)
        {
            try
            {
                var config = _sqlConn.Table<TB_M_CONFIGURATION>()
                                 .FirstOrDefault(x => x.PLANT_CODE == plantCode);

                return config != null ? Convert.ToInt32(config.PK_ID_PROCESS_PENDING) : 0;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public List<TB_M_CRITICAL_CHECKITEMS> GetAbnormalCondition(decimal pkIdCheckItem, decimal pkIdPrblemsource)
        {
            // Use LINQ to filter data from the table based on the provided parameters
            var data = _sqlConn
                .Table<TB_M_CRITICAL_CHECKITEMS>()
                .Where(item => item.PK_ID_CHECKITEM == pkIdCheckItem && item.PK_ID_PROBLEM_SOURCE == pkIdPrblemsource)
                .ToList();

            return data;
        }
        public bool IsColorRequired(decimal PK_ID_LINE)
        {
            var data = _sqlConn.Table<TB_M_LINE_MASTER>().Where(x => x.IS_ACTIVE == true && x.PK_ID == PK_ID_LINE).FirstOrDefault();
            return Convert.ToBoolean(data?.IS_COLOR_REQUIRED);
        }
        public void SaveMarriageDefects(SubAssyMarriageModel subAssyMarriageModel)
        {
            var specdata = _sqlConn.Table<TB_R_VEH_DEFECT_H>().ToList();
            if (specdata.Count > 0)
            {

                var data = _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => (x.DECLARATION_TYPE == 9) && x.PK_ID_SUB_ASSY_PART_MASTER == subAssyMarriageModel.PK_ID_SUB_ASSY_MASTER).ToList().FirstOrDefault();
                if (data == null)
                {
                    _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = specdata[specdata.Count - 1].PK_ID + 1, PK_ID_SUB_ASSY_PART_MASTER = subAssyMarriageModel.PK_ID_SUB_ASSY_MASTER, DECLARATION_TYPE = 9, DEFECT_DESCRIPTION = subAssyMarriageModel.DefectDescrip, SUB_ASSY_PART_NUMBER = subAssyMarriageModel.SUB_ASSY_PART_NUMBER });
                }
                else
                {

                    _sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(x => x.PK_ID == data.PK_ID);
                    _sqlConn.Insert(new TB_R_VEH_DEFECT_H
                    {
                        PK_ID = data.PK_ID,
                        PK_ID_SUB_ASSY_PART_MASTER = subAssyMarriageModel.PK_ID_SUB_ASSY_MASTER,
                        DECLARATION_TYPE = 9,
                        DEFECT_DESCRIPTION = subAssyMarriageModel.DefectDescrip,
                        SUB_ASSY_PART_NUMBER = subAssyMarriageModel.SUB_ASSY_PART_NUMBER

                    });
                }
            }
            else
            {
                _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = 1, PK_ID_SUB_ASSY_PART_MASTER = subAssyMarriageModel.PK_ID_SUB_ASSY_MASTER, DECLARATION_TYPE = 9, DEFECT_DESCRIPTION = subAssyMarriageModel.DefectDescrip, SUB_ASSY_PART_NUMBER = subAssyMarriageModel.SUB_ASSY_PART_NUMBER });
            }
        }
        public List<TB_M_SUB_ASSEMBLY_PART_MASTER> GetMarriageItems()
        {
            App.Database.GetPr_Sfx_ClrId();
            decimal pk_ID_Suffix = 0;
            var mainList = _sqlConn.Table<TB_M_SUB_ASSEMBLY_PART_MASTER>().Where(x => x.PK_ID_PROCESS_MASTER == ProcessId && x.IS_ACTIVE == true).OrderBy(x => x.MARRIAGE_DISPLAY_ORDER).ToList();
            var SpecIdList = mainList.Select(x => x.PK_ID).ToList();
           
            if (!string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalKatashikiCode))
            {
                var katashikiId = _sqlConn.Table<TB_M_KATASHIKI_MASTER>().Where(x => x.KATASHIKI_CD == GlobalSettings.Instance.GlobalKatashikiCode && x.IS_ACTIVE == true ).FirstOrDefault().PK_ID;
                pk_ID_Suffix = _sqlConn.Table<TB_M_SUFFIX_MASTER>().Where(x => x.VEHICLE_SUFFIX_CODE == GlobalSettings.Instance.GlobalVehicleSuffix && x.IS_ACTIVE == true && x.PK_ID_KATASHIKI == katashikiId).FirstOrDefault().PK_ID;
            }
            else
            {
                pk_ID_Suffix = _sqlConn.Table<TB_M_SUFFIX_MASTER>().Where(x => x.VEHICLE_SUFFIX_CODE == GlobalSettings.Instance.GlobalVehicleSuffix && x.IS_ACTIVE == true).FirstOrDefault().PK_ID;
            }
            var filteredSfxList = App.Database.GetSfxMap(SpecIdList, pk_ID_Suffix);
            mainList = mainList.Where(x => filteredSfxList.Contains(x.PK_ID)).ToList();


            return mainList;

        }
        public List<decimal> GetSfxMap (List<decimal> specItemId, decimal PK_ID_SUFFIX)
        {
            List<decimal> sfxList = new List<decimal>();
            try
            {
                var list = _sqlConn.Table<TB_M_SUB_ASSEMBLY_SFX_MAP>().ToList();
                var filteredlist = _sqlConn.Table<TB_M_SUB_ASSEMBLY_SFX_MAP>().Where(x => specItemId.Contains(x.PK_ID_SUB_ASSEMBLY) && x.IS_ACTIVE == true && x.PK_ID_SUFFIX == PK_ID_SUFFIX).ToList();
                sfxList = filteredlist.Select(x => x.PK_ID_SUB_ASSEMBLY).ToList();

            }
            catch(Exception ex)
            {

            }
            return sfxList;
        }
        public void SaveMarriage_SpecPending(decimal subAssyMasterID, int reasonId)
        {
            var tabledata = _sqlConn.Table<TB_R_VEH_DEFECT_H>().ToList();
            if (tabledata.Count > 0)
            {
                var data = _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 11 && x.PK_ID_SUB_ASSY_PART_MASTER == subAssyMasterID).ToList().FirstOrDefault();
                if (data == null)
                {
                    _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = tabledata[tabledata.Count - 1].PK_ID + 1, PK_ID_SUB_ASSY_PART_MASTER = subAssyMasterID, DECLARATION_TYPE = 11, REASON_PK_ID = reasonId });
                }
                else
                {
                    _sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(x => x.PK_ID == data.PK_ID);
                    _sqlConn.Insert(new TB_R_VEH_DEFECT_H
                    {
                        PK_ID = data.PK_ID,
                        PK_ID_SUB_ASSY_PART_MASTER = subAssyMasterID,
                        DECLARATION_TYPE = 11,
                        REASON_PK_ID = reasonId
                    });
                }
            }
            else
            {
                _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = 1, PK_ID_SUB_ASSY_PART_MASTER = subAssyMasterID, DECLARATION_TYPE = 11, REASON_PK_ID = reasonId });
            }
        }
        public TB_M_SUB_ASSEMBLY_PART_MASTER GetMarriageItemsBasedonId(decimal subassyPartId, decimal PK_ID_PROCESS)
        {
            if(Convert.ToInt32(PK_ID_PROCESS) == 0)
            {
                var mainList = _sqlConn.Table<TB_M_SUB_ASSEMBLY_PART_MASTER>().Where(x => x.PK_ID_PROCESS_MASTER == ProcessId && x.IS_ACTIVE == true && x.PK_ID == subassyPartId).OrderBy(x => x.MARRIAGE_DISPLAY_ORDER).FirstOrDefault();

                return mainList;
            }
            else
            {
                var mainList = _sqlConn.Table<TB_M_SUB_ASSEMBLY_PART_MASTER>().Where(x => x.PK_ID_PROCESS_MASTER == PK_ID_PROCESS && x.IS_ACTIVE == true && x.PK_ID == subassyPartId).OrderBy(x => x.MARRIAGE_DISPLAY_ORDER).FirstOrDefault();

                return mainList;
            }
        }
        public List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> GetAbnormalConditionTolerance(decimal pkIdCheckItem, IEnumerable<decimal> pkIdAbnormalConditions)
        {
            // Ensure pkIdAbnormalConditions is not null or empty
            if (pkIdAbnormalConditions == null || !pkIdAbnormalConditions.Any())
                return new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();

            // Filter data based on PK_ID_CHECKITEM and PK_ID_ABNORMAL_CONDITION values
            var data = _sqlConn
                .Table<TB_M_CHKITEM_GR_ABNORML_CON_MAP>()
                .Where(item => item.PK_ID_INSP_CHEKITEM == pkIdCheckItem && pkIdAbnormalConditions.Contains(item.PK_ID_ABNORMAL_CONDITION) && item.IS_ACTIVE == true)
                .ToList();

            return data;
        }


        public List<decimal> GetLineIdForGroup(decimal groupId)
        {
            var lineId = _sqlConn.Table<TB_M_PROCESS_GROUP_MAP>()
                             .Where(x => x.IS_ACTIVE == true && x.PK_ID_GROUP == groupId)
                             .Select(x => x.PK_ID_PROCESS).ToList(); 

            return lineId;
        }
        public List<TB_R_VEH_DEFECT_H> GetAll_MarriageDefects()
        {
            List<TB_R_VEH_DEFECT_H> marriagedefects = new List<TB_R_VEH_DEFECT_H>();
            try
            {
                marriagedefects = _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 9).ToList();
            }
            catch (Exception ex)
            {

            }
            return marriagedefects;
        }
        public List<TB_R_VEH_DEFECT_H> GetAll_MarriagePending()
        {
            List<TB_R_VEH_DEFECT_H> marriagedefects = new List<TB_R_VEH_DEFECT_H>();
            try
            {
                marriagedefects = _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 11).ToList();
            }
            catch (Exception ex)
            {

            }
            return marriagedefects;
        }

        public void GetPr_Sfx_ClrId()
        {
            if (!string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalKatashikiCode))
            {
                katashikiId = _sqlConn.Table<TB_M_KATASHIKI_MASTER>().Where(x => x.KATASHIKI_CD == GlobalSettings.Instance.GlobalKatashikiCode && x.IS_ACTIVE == true).Select(x => x.PK_ID).FirstOrDefault();
                SuffixId = _sqlConn.Table<TB_M_SUFFIX_MASTER>().Where(x => x.VEHICLE_SUFFIX_CODE == GlobalSettings.Instance.GlobalVehicleSuffix && x.IS_ACTIVE == true && x.PK_ID_KATASHIKI == katashikiId).Select(x => x.PK_ID).FirstOrDefault();
            }
            else
            {
                SuffixId = _sqlConn.Table<TB_M_SUFFIX_MASTER>().Where(x => x.VEHICLE_SUFFIX_CODE == GlobalSettings.Instance.GlobalVehicleSuffix && x.IS_ACTIVE == true).Select(x => x.PK_ID).FirstOrDefault();
            }

            ColorId = _sqlConn.Table<TB_M_MODEL_COLOR>().Where(x => x.VEHICLE_COLOR_CODE == GlobalSettings.Instance.GlobalVehicleColorCode && x.PK_ID_SUFFIX == SuffixId && x.IS_ACTIVE == true).Select(x => x.PK_ID).FirstOrDefault();
            ProcessId = _sqlConn.Table<TB_M_PROCESS_MASTER>().Where(x => x.PROCESS_CODE.Equals(GlobalSettings.Instance.GlobalProcessCode) && x.IS_ACTIVE == true).Select(x => x.PK_ID).FirstOrDefault();
            ManualId = _sqlConn.Table<TB_M_MANUAL_SFX_MAP>().Where(x => x.VEHICLE_MANUAL_CODE.Equals(GlobalSettings.Instance.GlobalManualCode) && x.PK_ID_SUFFIX == SuffixId && x.IS_ACTIVE == true).Select(x => x.PK_ID).FirstOrDefault();
        }
        public List<TB_M_DEFECT_CATAGORY_MASTER> GetCategoryList()
        {
            var data = _sqlConn.Table<TB_M_DEFECT_CATAGORY_MASTER>().Where(x => x.IS_ACTIVE == true).OrderBy(x => x.DEFECT_CATAGORY_NAME).ToList();
            return data;
        }
        public List<TB_M_DEFECT_RESP_MASTER> GetShopList()
        {
            var data = _sqlConn.Table<TB_M_DEFECT_RESP_MASTER>().Where(x => x.IS_ACTIVE == true).ToList();
            var ordered = data.OrderBy(x => x.DISPLAY_SEQUENCE).ToList();
            if (data.SequenceEqual(ordered))
                ordered = data.OrderBy(x => x.DEFECT_RESP_SHOP_NAME).ToList();
            return ordered;
        }
        public List<TB_M_HENKATHEN_CATEGORY> GetHenkatenCategoryList()
        {
            List<TB_M_HENKATHEN_CATEGORY> henkatenCategoryList = new List<TB_M_HENKATHEN_CATEGORY>();
            try
            {
                henkatenCategoryList = _sqlConn.Table<TB_M_HENKATHEN_CATEGORY>().Where(x => x.IS_ACTIVE == true).ToList();
               
            }
            catch(Exception ex)
            {

            }
            return henkatenCategoryList;
            
        }
        public List<TB_M_HENKATHEN_CONDITION> GetHenkatenConditionList()
        {
            List<TB_M_HENKATHEN_CONDITION> henkatenConditionList = new List<TB_M_HENKATHEN_CONDITION>();
            try
            {
                henkatenConditionList = _sqlConn.Table<TB_M_HENKATHEN_CONDITION>().Where(x => x.IS_ACTIVE == true).ToList();

            }
            catch (Exception ex)
            {

            }
            return henkatenConditionList;

        }
        public List<TB_M_HENKATEN_ACTION_CONDITION> GetHenkatenActionConditionList()
        {
            List<TB_M_HENKATEN_ACTION_CONDITION> henkatenConditionList = new List<TB_M_HENKATEN_ACTION_CONDITION>();
            try
            {
                henkatenConditionList = _sqlConn.Table<TB_M_HENKATEN_ACTION_CONDITION>().Where(x => x.IS_ACTIVE == true).ToList();

            }
            catch (Exception ex)
            {

            }
            return henkatenConditionList;

        }
        public List<TB_M_DEFINED_HENKATHEN> GetPreDefinedHenkatenList()
        {
            List<TB_M_DEFINED_HENKATHEN> henkatenConditionList = new List<TB_M_DEFINED_HENKATHEN>();
            try
            {
                var pkIdDivision = _sqlConn.Table<TB_M_MASTER_DATA_SYNC_COUNT>()
                                   .Select(x => x.PK_ID_DIVISION)
                                   .FirstOrDefault();
                henkatenConditionList = _sqlConn.Table<TB_M_DEFINED_HENKATHEN>()
                                        .Where(x => x.IS_ACTIVE == true && x.PK_ID_DIVISION == pkIdDivision && x.IS_MOBILE_STATUS == true).ToList();

            }
            catch (Exception ex)
            {

            }
            return henkatenConditionList;

        }
        public List<TB_M_AREA_MAIN> GetAreaList()
        {
            var data = _sqlConn.Table<TB_M_AREA_MAIN>().Where(x => x.IS_ACTIVE == true).ToList();
            return data;
        }
        public List<TB_M_DEFECT_RANK_MASTER> GetRankList()
        {
            var data = _sqlConn.Table<TB_M_DEFECT_RANK_MASTER>().Where(x => x.IS_ACTIVE == true).OrderBy(x => x.DISPLAY_SEQUENCE).ToList();
            return data;
        }
        public TB_M_PENDING_SELECTED GetPrblmSrcId()
        {
            // Fetch the first record where DECLARATION_TYPE is 8
            var data = _sqlConn.Table<TB_M_PENDING_SELECTED>()
                               .Where(x => x.DECLARATION_TYPE == 8)
                               .FirstOrDefault();
            return data;
        }


        public TB_M_PROCESS_MASTER GetAllProcessQRCode(string processCode, int divisionId)
        {
            var data = _sqlConn.Table<TB_M_PROCESS_MASTER>().Where(x => x.PROCESS_CODE == processCode && x.PK_ID_DIVISION == divisionId).ToList();
            return data.FirstOrDefault();
        }
        public void InsertDefect(DefectInfo obj)
        {
            _sqlConn.Insert(new DefectInfo { declarationType = obj.declarationType, shopId = obj.shopId, categoryId = obj.categoryId, areaId = obj.areaId, rankId = obj.rankId, defectDescription = obj.defectDescription, defectImageInByte = obj.defectImageInByte, filePath = obj.filePath, lineId = Convert.ToInt32(obj?.lineId),processId = Convert.ToInt32( obj?.processId)});
        }
        public List<DefectInfo> GetAllDefects()
        {
            return _sqlConn.Table<DefectInfo>().ToList();
        }
        public int Get_ShopId()
        {
            var data = _sqlConn.Table<TB_M_MASTER_DATA_SYNC_COUNT>().Select(x => x.PK_ID_DIVISION).FirstOrDefault();
            return data;
        }
        public bool ValidateSubAssyLine(decimal lineCode)
        {
            bool IsSubAssyLine = false;
            try
            {
                IsSubAssyLine = _sqlConn.Table<TB_M_LINE_MASTER>().Where(x => x.PK_ID == lineCode).FirstOrDefault().IS_SUBLINE;
                return IsSubAssyLine;
            }
            catch (Exception ex)
            {
                return IsSubAssyLine;
            }


        }
        public bool ValidateLineQR(string lineCode)
        {
           
            bool result = false;
            try
            {
                result = _sqlConn.Table<TB_M_LINE_MASTER>().Any(x => x.LINE_CODE == lineCode && x.PK_ID_DIVISION != Convert.ToDecimal(GlobalSettings.Instance.UserDivId));
                return result;
                
            }
            catch (Exception ex)
            {
                return result;
            }
        }
        public bool ValidateGroupQR(string grpCode)
        {
           
            bool result = false;
            try
            {
                result = _sqlConn.Table<TB_M_GROUP_MASTER>().Any(x => x.GROUP_CODE == grpCode && x.PK_ID_DIVISION != Convert.ToDecimal(GlobalSettings.Instance.UserDivId));
                return result;

            }
            catch (Exception ex)
            {
                return result;
            }
        }
        public bool ValidateProcessQR(string processCode)
        {
        
            bool result = false;
            try
            {
                result = _sqlConn.Table<TB_M_PROCESS_MASTER>().Any(x => x.PROCESS_CODE == processCode && x.PK_ID_DIVISION != Convert.ToDecimal( GlobalSettings.Instance.UserDivId));
                return result;

            }
            catch (Exception ex)
            {
                return result;
            }
        }
        public TB_M_LINE_MASTER GetAllLineQRCode(string lineCode, int divisionId)
        {
            TB_M_LINE_MASTER tB_M_LINE_MASTER = new TB_M_LINE_MASTER();
            try
            {
                tB_M_LINE_MASTER = _sqlConn.Table<TB_M_LINE_MASTER>().Where(x => x.LINE_CODE == lineCode && x.PK_ID_DIVISION == divisionId).FirstOrDefault();
                return tB_M_LINE_MASTER;
            }
            catch (Exception ex)
            {
                return tB_M_LINE_MASTER;
            }
        }
        public bool GetIsColorRequired(string lineCode)
        {
            try
            {
                var recordExists = _sqlConn.Table<TB_M_LINE_MASTER>()
                    .Any(x => x.LINE_CODE == lineCode && x.IS_SUBLINE == true && (x.IS_COLOR_REQUIRED == true || x.IS_COLOR_REQUIRED == null));

                return recordExists;
            }
            catch (Exception)
            {
                return false;
            }
        }

   
        public decimal GetLineId(string processCode, string scannedvariable)
        {
            decimal lineId = 0;
            try
            {
                if (scannedvariable == "process")
                {
                    lineId = _sqlConn.Table<TB_M_PROCESS_MASTER>().Where(x => x.PROCESS_CODE == processCode).FirstOrDefault().PK_ID_LINE;
                }
                else if (scannedvariable == "group")
                {
                    lineId = _sqlConn.Table<TB_M_GROUP_MASTER>().Where(x => x.GROUP_CODE == processCode).FirstOrDefault().PK_ID_LINE;
                }
                else if (scannedvariable == "line")
                {

                    lineId = _sqlConn.Table<TB_M_LINE_MASTER>().Where(x => x.LINE_CODE == processCode && x.IS_SUBLINE).FirstOrDefault().PK_ID;
                }
                return lineId;
            }
            catch (Exception ex)
            {
                return lineId;
            }


        }
        public bool GetSubAssyLine(string processCode, string scannedvariable)
        {
            bool lineRequired = false;
            try
            {
                if(scannedvariable == "process")
                {
                    var lineid = _sqlConn.Table<TB_M_PROCESS_MASTER>().Where(x => x.PROCESS_CODE == processCode).FirstOrDefault().PK_ID_LINE;
                    lineRequired = _sqlConn.Table<TB_M_LINE_MASTER>().Where(x => x.PK_ID == lineid && x.IS_SUBLINE).FirstOrDefault().IS_COLOR_REQUIRED;
                }
                else if(scannedvariable == "group")
                {
                    var lineid = _sqlConn.Table<TB_M_GROUP_MASTER>().Where(x => x.GROUP_CODE == processCode).FirstOrDefault().PK_ID_LINE;
                    lineRequired = _sqlConn.Table<TB_M_LINE_MASTER>().Where(x => x.PK_ID == lineid && x.IS_SUBLINE).FirstOrDefault().IS_COLOR_REQUIRED;
                }
                else if(scannedvariable == "line")
                {

                    lineRequired = _sqlConn.Table<TB_M_LINE_MASTER>().Where(x => x.LINE_CODE == processCode && x.IS_SUBLINE).FirstOrDefault().IS_COLOR_REQUIRED;
                }
                return lineRequired;
            }
            catch (Exception ex)
            {
                return lineRequired;
            }


        }
        public TB_M_GROUP_MASTER GetAllGroupQRCode(string grpCode, int divisionId)
        {
            TB_M_GROUP_MASTER tB_M_GROUP_MASTER = new TB_M_GROUP_MASTER();
            try
            {
                tB_M_GROUP_MASTER = _sqlConn.Table<TB_M_GROUP_MASTER>().Where(x => x.GROUP_CODE == grpCode && x.PK_ID_DIVISION == divisionId).FirstOrDefault();
                return tB_M_GROUP_MASTER;
            }
            catch (Exception ex)
            {
                return tB_M_GROUP_MASTER;
            }
        }
        public string GetLineCode(int grpid)
        {
            TB_M_GROUP_MASTER tB_M_GROUP_MASTER = new TB_M_GROUP_MASTER();
            try
            {
                var line = _sqlConn.Table<TB_M_GROUP_MASTER>().Where(x => x.PK_ID == grpid).FirstOrDefault().PK_ID_LINE;
                return _sqlConn.Table<TB_M_LINE_MASTER>().Where(x => x.PK_ID == line).FirstOrDefault().LINE_CODE;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }


        }
        public string GetProcessCode(decimal id)
        {
            var data = _sqlConn.Table<TB_M_PROCESS_MASTER>().Where(x => x.IS_ACTIVE == true && x.PK_ID == id).FirstOrDefault()?.PROCESS_CODE;
            return data;
        }
        public string GetShopCode(int shopId)
        {
            string shop_cd = string.Empty;
            TB_M_DEFECT_RESP_MASTER tB_M_DEFECT_RESP_MASTER = new TB_M_DEFECT_RESP_MASTER();
            try
            {
                shop_cd = _sqlConn.Table<TB_M_DEFECT_RESP_MASTER>().Where(x => x.PK_ID == shopId).FirstOrDefault().DEFECT_RESP_SHOP_CD;
                
            }
            catch (Exception ex)
            {
                shop_cd = "";
            }
            return shop_cd;

        }

        public void DeleteAllDefects()
        {
            _sqlConn.DeleteAll<DefectInfo>();
        }
        public void ExecuteQueries(string query)
        {
            try
            {
                SQLiteCommand cmd = _sqlConn.CreateCommand(query);
                //_sqlConn.BeginTransaction();
                var result = cmd.ExecuteNonQuery();
                //_sqlConn.Commit();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }



        }
        public void ExecuteQueries(string query1, string query2)
        {
            try
            {
                SQLiteCommand cmd = _sqlConn.CreateCommand(query1);
                SQLiteCommand cmd2 = _sqlConn.CreateCommand(query2);
                _sqlConn.BeginTransaction();
                var result = cmd.ExecuteNonQuery();
                var res = cmd2.ExecuteNonQuery();
                _sqlConn.Commit();

            }
            catch (Exception ex)
            {
                _sqlConn.Rollback();
                throw ex;
            }

        }

        public void DeleteRepairDefects(double PK_ID_VEH_DEFECT_H)
        {
            _sqlConn.DeleteAll<TB_R_DEFECT_DETAILS>();
            _sqlConn.Table<TB_R_DEFECT_SUMMARY>().Delete(x => x.PK_ID_VEH_DEFECT_H == PK_ID_VEH_DEFECT_H);
        }

        public void DeletePendingSelectedItems()
        {
            // Retrieve the PK_ID_VEH_DEFECT_H from TB_M_PENDING_SELECTED
            var selectedItem = _sqlConn.Table<TB_M_PENDING_SELECTED>().FirstOrDefault();

            if (selectedItem != null)
            {
                // Delete the record from TB_M_PENDING_SELECTED
                _sqlConn.DeleteAll<TB_M_PENDING_SELECTED>();

                // Delete the corresponding record from TB_M_PENDING_SUMMARY based on PK_ID_VEH_DEFECT_H
                _sqlConn.Table<TB_M_PENDING_SUMMARY>().Delete(x => x.PK_ID_VEH_DEFECT_H == selectedItem.PK_ID_VEH_DEFECT_H);
            }
        }
        public void DeleteDefectSummary()
        {
            _sqlConn.DeleteAll<TB_R_DEFECT_SUMMARY>();
        }
         public void DeletehenkatenDetails()
        {
            _sqlConn.DeleteAll<TB_M_HENKATEN_DETAILS>();
        }


        public void DeletePendingSummary()
        {
            _sqlConn.DeleteAll<TB_M_PENDING_SUMMARY>();
            _sqlConn.DeleteAll<TB_M_PENDING_ABNORMAL_CONDITIONS>();
        } 
        public void DeleteCheckitem()
        {
            _sqlConn.DeleteAll<TB_M_CRITICAL_CHECKITEMS>();
        }
        public void DeletePendingSelected()
        {
            _sqlConn.DeleteAll<TB_M_PENDING_SELECTED>();
        }
        public void DeletePendingVehicleMiss()
        {
            _sqlConn.DeleteAll<TB_R_INSP_MISS_VEHICLES>();
        }
        public List<TB_R_DEFECT_SUMMARY> GetDefectSummary(string VIN)
        {
            List<TB_R_DEFECT_SUMMARY> defectSummary = new List<TB_R_DEFECT_SUMMARY>();
            try
            {
                if (GlobalSettings.Instance.IsSubAssyLine)
                {
                    defectSummary = _sqlConn.Table<TB_R_DEFECT_SUMMARY>().Where(x => x.SUB_ASSEMBLY_PART_NUMBER == VIN).ToList();
                }
                else
                {
                    defectSummary = _sqlConn.Table<TB_R_DEFECT_SUMMARY>().Where(x => x.VIN_NO == VIN).ToList();
                }

            }
            catch (Exception ex)
            {

            }
            
            return defectSummary;
        }

        public List<TB_M_PENDING_SUMMARY> GetPendingSummary(string identifier, bool isSubAssy)
        {
            if (string.IsNullOrWhiteSpace(identifier))
                return new List<TB_M_PENDING_SUMMARY>();

            if (isSubAssy)
            {
                return _sqlConn.Table<TB_M_PENDING_SUMMARY>()
                               .Where(x => x.SUB_ASSEMBLY_PART_NUMBER == identifier)
                               .ToList();
            }
            else
            {
                return _sqlConn.Table<TB_M_PENDING_SUMMARY>()
                               .Where(x => x.VIN_NO == identifier)
                               .ToList();
            }
        }
        public TB_M_PENDING_SELECTED GetPendingSelected(string identifier, bool isSubAssy)
        {
            if (string.IsNullOrWhiteSpace(identifier))
                return null;

            if (isSubAssy)
            {
                return _sqlConn.Table<TB_M_PENDING_SELECTED>()
                               .FirstOrDefault(x => x.SUB_ASSEMBLY_PART_NUMBER == identifier);
            }
            else
            {
                return _sqlConn.Table<TB_M_PENDING_SELECTED>()
                               .FirstOrDefault(x => x.VIN_NO == identifier);
            }
        }



        public List<TB_R_DEFECT_SUMMARY> GetFilteredDefectSummary()
        {
            if (GlobalSettings.Instance.IsSubAssyLine)
            {
                var vin = App.Database.Get_CriticalPartData().SUB_ASSY_PART_NUMBER;
                return _sqlConn.Table<TB_R_DEFECT_SUMMARY>().Where(x => x.SUB_ASSEMBLY_PART_NUMBER == vin).ToList();
            }
            else
            {
                var vin = App.Database.Get_CriticalPartData().VIN;
                return _sqlConn.Table<TB_R_DEFECT_SUMMARY>().Where(x => x.VIN_NO == vin).ToList();
            }
          
        }

        public List<TB_M_PENDING_SUMMARY> GetFilteredPendingSummary()
        {

            if (GlobalSettings.Instance.IsSubAssyLine)
            {
                var vin = App.Database.Get_CriticalPartData().SUB_ASSY_PART_NUMBER;
                var data= _sqlConn.Table<TB_M_PENDING_SUMMARY>().Where(x => x.SUB_ASSEMBLY_PART_NUMBER == vin).ToList();
                return data;
            }
            else
            {
                var vin = App.Database.Get_CriticalPartData().VIN;
                return _sqlConn.Table<TB_M_PENDING_SUMMARY>().Where(x => x.VIN_NO == vin).ToList();
            }
           
        }

        public string Get_DeefectPriority(decimal prId)
        {
            //var prId = _sqlConn.Table<TB_M_INSP_CHECKITEM>().Where(x => x.PK_ID == checkItemId && x.IS_ACTIVE == true).Select(x => x.PK_ID_DEFECT_PRIORITY).FirstOrDefault();
            return _sqlConn.Table<TB_M_DEFECT_PRIORITY_MASTER>().Where(x => x.PK_ID == prId && x.IS_ACTIVE == true).FirstOrDefault()?.PHOTO_PATH;
        }

        public List<TB_M_PROCESS_MASTER> GetAllProcessMasterSync()
        {
            var data = _sqlConn.Table<TB_M_PROCESS_MASTER>().ToList();
            return data;
        }
        //get vehicle color code
        public TB_M_MODEL_COLOR GetAllVehicleColorCode(string colorCode, string suffixCode, string katashikiCode)
        {
            TB_M_MODEL_COLOR tB_M_MODEL_COLOR = new TB_M_MODEL_COLOR();
            TB_M_SUFFIX_MASTER tB_M_SUFFIX_MASTER = new TB_M_SUFFIX_MASTER();
            try
            {
                if (!string.IsNullOrWhiteSpace(katashikiCode))
                {
                    var katashikiId = _sqlConn.Table<TB_M_KATASHIKI_MASTER>().Where(x => x.KATASHIKI_CD == katashikiCode && x.IS_ACTIVE == true).FirstOrDefault();
                    if (katashikiId != null)
                    {
                        tB_M_SUFFIX_MASTER = _sqlConn.Table<TB_M_SUFFIX_MASTER>().Where(x => x.IS_ACTIVE == true && x.VEHICLE_SUFFIX_CODE == suffixCode && x.PK_ID_KATASHIKI == katashikiId.PK_ID).FirstOrDefault();
                    }
                }
                else
                {
                    tB_M_SUFFIX_MASTER = _sqlConn.Table<TB_M_SUFFIX_MASTER>().Where(x => x.IS_ACTIVE == true && x.VEHICLE_SUFFIX_CODE == suffixCode).FirstOrDefault();
                }


                tB_M_MODEL_COLOR = _sqlConn.Table<TB_M_MODEL_COLOR>().Where(x => x.IS_ACTIVE == true && x.PK_ID_SUFFIX == tB_M_SUFFIX_MASTER.PK_ID && x.VEHICLE_COLOR_CODE == colorCode).FirstOrDefault();
                return tB_M_MODEL_COLOR;

            }
            catch (Exception ex)
            {
                return tB_M_MODEL_COLOR;
            }
        }
        //get vehicle suffix code
        public TB_M_SUFFIX_MASTER GetAllVehicleSuffixCode(string suffixCode, string katashikiCode)
        {
            TB_M_SUFFIX_MASTER tB_M_SUFFIX_MASTER = new TB_M_SUFFIX_MASTER();
            try
            {
                if (!string.IsNullOrWhiteSpace(katashikiCode))
                {
                    var katashikiId = _sqlConn.Table<TB_M_KATASHIKI_MASTER>().Where(x => x.KATASHIKI_CD == katashikiCode && x.IS_ACTIVE == true).FirstOrDefault();
                    if (katashikiId != null)
                    {
                        tB_M_SUFFIX_MASTER = _sqlConn.Table<TB_M_SUFFIX_MASTER>().Where(x => x.IS_ACTIVE == true && x.VEHICLE_SUFFIX_CODE == suffixCode && x.PK_ID_KATASHIKI == katashikiId.PK_ID).FirstOrDefault();
                    }
                }
                else
                {
                    tB_M_SUFFIX_MASTER = _sqlConn.Table<TB_M_SUFFIX_MASTER>().Where(x => x.IS_ACTIVE == true && x.VEHICLE_SUFFIX_CODE == suffixCode).FirstOrDefault();
                }

                return tB_M_SUFFIX_MASTER;

            }
            catch (Exception ex)
            {
                return tB_M_SUFFIX_MASTER;
            }

        }
        public decimal GetModelCode(string katashikiCode, string suffixCode)
        {
            try
            {
                decimal modelId = 0;
                if (!string.IsNullOrWhiteSpace(katashikiCode))
                {
                    modelId = _sqlConn.Table<TB_M_KATASHIKI_MASTER>()
                                     .Where(x => x.KATASHIKI_CD == katashikiCode && x.IS_ACTIVE == true)
                                     .Select(x => x.PK_ID_MODEL)
                                     .FirstOrDefault();

                }
                else
                {
                    modelId = _sqlConn.Table<TB_M_SUFFIX_MASTER>()
                                     .Where(x => x.VEHICLE_SUFFIX_CODE == suffixCode && x.IS_ACTIVE == true)
                                     .Select(x => x.PK_ID_MODEL)
                                     .FirstOrDefault();


                }

                return modelId; // If no match, FirstOrDefault() will return 0 for decimal type.
            }
            catch (Exception ex)
            {
                // Log the error if needed
                return 0;
            }
        }
        public TB_M_MANUAL_SFX_MAP GetAllManualCode(string suffixCode, string manualCode, string katashikiCode)
        {
            TB_M_MANUAL_SFX_MAP tB_M_MANUAL = new TB_M_MANUAL_SFX_MAP();
            TB_M_SUFFIX_MASTER tB_M_SUFFIX_MASTER = new TB_M_SUFFIX_MASTER();
            try
            {
                if (!string.IsNullOrWhiteSpace(katashikiCode))
                {
                    var katashikiId = _sqlConn.Table<TB_M_KATASHIKI_MASTER>().Where(x => x.KATASHIKI_CD == katashikiCode && x.IS_ACTIVE == true).FirstOrDefault();
                    if (katashikiId != null)
                    {
                        tB_M_SUFFIX_MASTER = _sqlConn.Table<TB_M_SUFFIX_MASTER>().Where(x => x.IS_ACTIVE == true && x.VEHICLE_SUFFIX_CODE == suffixCode && x.PK_ID_KATASHIKI == katashikiId.PK_ID).FirstOrDefault();
                    }
                }
                else
                {
                    tB_M_SUFFIX_MASTER = _sqlConn.Table<TB_M_SUFFIX_MASTER>().Where(x => x.IS_ACTIVE == true && x.VEHICLE_SUFFIX_CODE == suffixCode).FirstOrDefault();
                }


                tB_M_MANUAL = _sqlConn.Table<TB_M_MANUAL_SFX_MAP>().Where(x => x.IS_ACTIVE == true && x.PK_ID_SUFFIX == tB_M_SUFFIX_MASTER.PK_ID && x.VEHICLE_MANUAL_CODE == manualCode).FirstOrDefault();
                return tB_M_MANUAL;
            }
            catch (Exception ex)
            {
                return tB_M_MANUAL;

            }


        }

        public TB_M_SUFFIX_MASTER GetAllKatashikiCode( string katashikiCode)
        {
            var katashikiId = _sqlConn.Table<TB_M_KATASHIKI_MASTER>().Where(x => x.KATASHIKI_CD == katashikiCode && x.IS_ACTIVE == true).Select(x => x.PK_ID).FirstOrDefault();
            var data = _sqlConn.Table<TB_M_SUFFIX_MASTER>().Where(x => x.IS_ACTIVE == true && x.PK_ID_KATASHIKI == katashikiId ).FirstOrDefault();
            return data;
        }
        //Area Inspection
        public List<TB_M_CHECK_ITEM_SFX_PR_MAP> GetAreaInspecItems()
        {
            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tB_M_CHECK_ITEM_SFX_PR_MAPs = new List<TB_M_CHECK_ITEM_SFX_PR_MAP> ();

            var applicableId = GlobalSettings.Instance.IsSubAssyLine
    ? _sqlConn.Table<TB_M_CRITICAL_PART>()
        .Where(cp => cp.SUB_ASSY_PART_NUMBER == GlobalSettings.Instance.ScannedVIN)
        .Select(cp => cp.APPLICABLE_ID)
        .FirstOrDefault()
    : _sqlConn.Table<TB_M_CRITICAL_PART>()
        .Where(cp => cp.VIN == GlobalSettings.Instance.ScannedVIN)
        .Select(cp => cp.APPLICABLE_ID)
        .FirstOrDefault();


            if (!string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalKatashikiCode))
            {
                tB_M_CHECK_ITEM_SFX_PR_MAPs = _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>()
                .Where(x =>
                   
                    x.PK_ID_SUFFIX == SuffixId &&
                    x.PK_ID_COLOR == ColorId &&
                    x.PK_ID_PROCESS == ProcessId &&
                    x.PK_ID_MANUAL == ManualId &&
                    x.START_SCHEDULE_PK_ID <= applicableId && x.PK_ID_KATASHIKI  == katashikiId &&
                    (x.END_SCHEDULE_PK_ID == null || x.END_SCHEDULE_PK_ID > applicableId))
                .OrderBy(x => x.AREA_SEQUENCE)
                .ToList();

            }
            else
            {
                tB_M_CHECK_ITEM_SFX_PR_MAPs = _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>()
                .Where(x =>
                    
                    x.PK_ID_SUFFIX == SuffixId &&
                    x.PK_ID_COLOR == ColorId &&
                    x.PK_ID_PROCESS == ProcessId &&
                    x.PK_ID_MANUAL == ManualId &&
                    x.START_SCHEDULE_PK_ID <= applicableId &&
                    (x.END_SCHEDULE_PK_ID == null || x.END_SCHEDULE_PK_ID > applicableId))
                .OrderBy(x => x.AREA_SEQUENCE)
                .ToList();

            }
            
            return tB_M_CHECK_ITEM_SFX_PR_MAPs;
        }
        public Tuple<string, string> GetAreaBasedOnId(decimal areaId)
        {
            string areaName = string.Empty; var photoPath = string.Empty;
            var data = _sqlConn.Table<TB_M_AREA_MASTER>().Where(x => x.PK_ID == areaId && x.IS_ACTIVE == true).FirstOrDefault();
            if (data != null)
            {
                areaName = data.AREA_NAME; photoPath = data.PHOTO_PATH;
            }
            return new Tuple<string, string>(areaName, photoPath);
        }

        public TB_M_PENDING_SELECTED GetPendingSelectedData()
        {
            // Use `FirstOrDefault()` to fetch a single record matching the VIN
            var data = _sqlConn.Table<TB_M_PENDING_SELECTED>().FirstOrDefault();
            return data;
        }
        public List<TB_M_INSP_CHECKITEM> GetInspecCheckItems(decimal vehicleAreaId)
        {
            List<TB_M_CHECK_ITEM_SFX_PR_MAP> mappingList = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            var applicableId = GlobalSettings.Instance.IsSubAssyLine
     ? _sqlConn.Table<TB_M_CRITICAL_PART>()
         .Where(cp => cp.SUB_ASSY_PART_NUMBER == GlobalSettings.Instance.ScannedVIN)
         .Select(cp => cp.APPLICABLE_ID)
         .FirstOrDefault()
     : _sqlConn.Table<TB_M_CRITICAL_PART>()
         .Where(cp => cp.VIN == GlobalSettings.Instance.ScannedVIN)
         .Select(cp => cp.APPLICABLE_ID)
         .FirstOrDefault();

            //var filteredList = GetAreaInspecItems();
            var checkItemList = new List<TB_M_INSP_CHECKITEM>();
            if (!string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalKatashikiCode))
            {
                mappingList = _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>().Where(x => x.PK_ID_AREA == vehicleAreaId && SuffixId == x.PK_ID_SUFFIX && ColorId == x.PK_ID_COLOR && ProcessId == x.PK_ID_PROCESS  && x.PK_ID_KATASHIKI == katashikiId &&
                    x.PK_ID_MANUAL == ManualId &&
                    x.START_SCHEDULE_PK_ID <= applicableId &&
                    (x.END_SCHEDULE_PK_ID == null || x.END_SCHEDULE_PK_ID > applicableId)).OrderBy(x => x.INSP_CHECK_ITEM_SEQUENCE).ToList();
            }
            else
            {
                  mappingList = _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>().Where(x => x.PK_ID_AREA == vehicleAreaId && SuffixId == x.PK_ID_SUFFIX && ColorId == x.PK_ID_COLOR && ProcessId == x.PK_ID_PROCESS &&
                   x.PK_ID_MANUAL == ManualId &&
                   x.START_SCHEDULE_PK_ID <= applicableId &&
                   (x.END_SCHEDULE_PK_ID == null || x.END_SCHEDULE_PK_ID > applicableId)).OrderBy(x => x.INSP_CHECK_ITEM_SEQUENCE).ToList();
            }
            
            var dictinctItems = mappingList.GroupBy(x => new
            {
                x.PK_ID_PROCESS,
                x.PK_ID_MODEL,
                x.PK_ID_SUFFIX,
                x.PK_ID_KATASHIKI,
                x.PK_ID_COLOR,
                x.PK_ID_AREA,
                x.AREA_SEQUENCE,
                x.PK_ID_INSP_CHECK_ITEM,
                x.INSP_CHECK_ITEM_SEQUENCE
            }).Select(s => s.First()).ToList();
            dictinctItems.ForEach(x => { var s = _sqlConn.Table<TB_M_INSP_CHECKITEM>().Where(y => y.PK_ID == x.PK_ID_INSP_CHECK_ITEM ).FirstOrDefault(); if (s is object) { checkItemList.Add(s); } });
            return checkItemList;
            // return _sqlConn.Table<TB_M_INSP_CHECKITEM>().ToList().Where(x => x.PK_ID_VEHICLE_AREA == vehicleAreaId && x.IS_ACTIVE == true).ToList();
        }
        public string GetInspecCheckItems_Priority(decimal vehicleAreaId)
        {
            List<TB_M_CHECK_ITEM_SFX_PR_MAP> mappingList = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            var checkItemList = new List<TB_M_INSP_CHECKITEM>();
            if (!string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalKatashikiCode))
            {
                mappingList = _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>().Where(x => x.PK_ID_AREA == vehicleAreaId && SuffixId == x.PK_ID_SUFFIX && ColorId == x.PK_ID_COLOR && ProcessId == x.PK_ID_PROCESS &&  x.PK_ID_KATASHIKI == katashikiId).OrderBy(x => x.INSP_CHECK_ITEM_SEQUENCE).ToList();
            }
            else
            {
                mappingList = _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>().Where(x => x.PK_ID_AREA == vehicleAreaId && SuffixId == x.PK_ID_SUFFIX && ColorId == x.PK_ID_COLOR && ProcessId == x.PK_ID_PROCESS).OrderBy(x => x.INSP_CHECK_ITEM_SEQUENCE).ToList();
            }
           
            mappingList.ForEach(x => { var s = _sqlConn.Table<TB_M_INSP_CHECKITEM>().Where(y => y.PK_ID == x.PK_ID_INSP_CHECK_ITEM && y.IS_ACTIVE == true).FirstOrDefault(); if (s is object) { checkItemList.Add(s); } });
            var sequenceList = new List<decimal>();
            checkItemList.ForEach(y => { var d = _sqlConn.Table<TB_M_DEFECT_PRIORITY_MASTER>().Where(x => x.PK_ID == y.PK_ID_DEFECT_PRIORITY && x.IS_ACTIVE == true).Select(s => s.DISPLAY_SEQUENCE).FirstOrDefault(); sequenceList.Add(d); });
            var minValue = sequenceList.Min();
            return _sqlConn.Table<TB_M_DEFECT_PRIORITY_MASTER>().Where(x => x.DISPLAY_SEQUENCE == minValue && x.IS_ACTIVE == true).Select(x => x.PHOTO_PATH).FirstOrDefault();
            //return checkItemList;
            // return _sqlConn.Table<TB_M_INSP_CHECKITEM>().ToList().Where(x => x.PK_ID_VEHICLE_AREA == vehicleAreaId && x.IS_ACTIVE == true).ToList();
            var query = "";
            SQLiteCommand cmd = _sqlConn.CreateCommand(query);
            List<AreaPageResponse> result = cmd.ExecuteQuery<AreaPageResponse>();
        }
        public void GetDefectPriorityList()
        {
            DefectPriority = _sqlConn.Table<TB_M_DEFECT_PRIORITY_MASTER>().Where(x => x.IS_ACTIVE == true).ToList();
        }
        public string GetPriorityImage_ForArea(List<decimal> checkItemIdList)
        {
            var filteredList = new List<TB_M_DEFECT_PRIORITY_MASTER>();
            checkItemIdList.ForEach(x =>
            {
                var s = _sqlConn.Table<TB_M_INSP_CHECKITEM>().Where(y => y.PK_ID == x && y.IS_ACTIVE == true).Select(z => z.PK_ID_DEFECT_PRIORITY).FirstOrDefault();
                if (s != 0)
                {
                    var def = DefectPriority.Where(d => d.PK_ID == s).FirstOrDefault();
                    if (def is object)
                        filteredList.Add(def);
                }
            });
            if (filteredList.Count > 0)
            {
                decimal min = filteredList.Min(x => x.DISPLAY_SEQUENCE);
                return DefectPriority.Where(x => x.DISPLAY_SEQUENCE == min).Select(x => x.PHOTO_PATH).FirstOrDefault();
            }
            else
                return null;
        }
        public decimal GetCheckItemSequence(decimal CheckItemId)
        {
            return _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>().Where(x => (x.PK_ID_INSP_CHECK_ITEM == CheckItemId) && x.IS_ACTIVE == true).Select(x => x.INSP_CHECK_ITEM_SEQUENCE).FirstOrDefault();
        }
        public List<TB_M_CHECK_ITEM_SFX_PR_MAP> GetCheckItemSequenceList(List<decimal> CheckItemId)
        {
            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tB_M_CHECK_ITEM_SFX_PR_MAPs = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            var applicableId = GlobalSettings.Instance.IsSubAssyLine
     ? _sqlConn.Table<TB_M_CRITICAL_PART>()
         .Where(cp => cp.SUB_ASSY_PART_NUMBER == GlobalSettings.Instance.ScannedVIN)
         .Select(cp => cp.APPLICABLE_ID)
         .FirstOrDefault()
     : _sqlConn.Table<TB_M_CRITICAL_PART>()
         .Where(cp => cp.VIN == GlobalSettings.Instance.ScannedVIN)
         .Select(cp => cp.APPLICABLE_ID)
         .FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalKatashikiCode))
            {
                tB_M_CHECK_ITEM_SFX_PR_MAPs = _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>().Where(x => CheckItemId.Contains(x.PK_ID_INSP_CHECK_ITEM) && x.PK_ID_PROCESS == ProcessId && x.PK_ID_SUFFIX == SuffixId && x.PK_ID_COLOR == ColorId  && x.PK_ID_KATASHIKI == katashikiId &&
                    x.PK_ID_MANUAL == ManualId &&
                    x.START_SCHEDULE_PK_ID <= applicableId &&
                    (x.END_SCHEDULE_PK_ID == null || x.END_SCHEDULE_PK_ID > applicableId)).ToList();

            }
            else
            {
                tB_M_CHECK_ITEM_SFX_PR_MAPs = _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>().Where(x => CheckItemId.Contains(x.PK_ID_INSP_CHECK_ITEM) && x.PK_ID_PROCESS == ProcessId && x.PK_ID_SUFFIX == SuffixId && x.PK_ID_COLOR == ColorId &&
                    x.PK_ID_MANUAL == ManualId &&
                    x.START_SCHEDULE_PK_ID <= applicableId &&
                    (x.END_SCHEDULE_PK_ID == null || x.END_SCHEDULE_PK_ID > applicableId)).ToList();
            }
            return tB_M_CHECK_ITEM_SFX_PR_MAPs;
        }
        public int GetConditions_CheckItems(decimal checkItemId)
        {

            return _sqlConn.Table<TB_M_CHKITEM_GR_ABNORML_CON_MAP>().Where(x => x.PK_ID_INSP_CHEKITEM == checkItemId && x.IS_ACTIVE == true).ToList().Count();
        }
        public string GetGroupNamesBasedOnGroupId(decimal abnormalId)
        {
            return _sqlConn.Table<TB_M_ABNORMAL_GROUP>().Where(x => x.PK_ID == abnormalId && x.IS_ACTIVE == true).Select(x => x.ABNORMAL_GROUP_NAME).FirstOrDefault();
        }
        public List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> GetAbnormalConditions(decimal checkItemId, List<TB_M_PENDING_ABNORMAL_CONDITIONS> aBProblemSource = null)
        {
            // Declare query variable
            var query = _sqlConn.Table<TB_M_CHKITEM_GR_ABNORML_CON_MAP>().Where(x => x.IS_ACTIVE == true);

            // If problem source is provided, filter by abnormal conditions
            if (aBProblemSource != null && aBProblemSource.Any())
            {
                var problemSourceIds = aBProblemSource
                    .Select(p => p.PK_ID_ABNORMAL_CONDITION)
                    .Distinct()
                    .ToList();

                query = query
                            .Where(x => x.PK_ID_INSP_CHEKITEM == checkItemId) 
                            .Where(x => problemSourceIds.Contains(x.PK_ID_ABNORMAL_CONDITION));
            }
            else
            {
                // Filter by checkItemId when problem source is not provided
                query = query.Where(x => x.PK_ID_INSP_CHEKITEM == checkItemId);
            }

            // Always order by DISPLAY_SEQUENCE regardless of the condition
            var resultList = query.OrderBy(x => x.DISPLAY_SEQUENCE).ToList();

            // Log or inspect the filtered results
            foreach (var item in resultList)
            {
                Console.WriteLine($"PK_ID: {item.PK_ID}, PK_ID_ABNORMAL_CONDITION: {item.PK_ID_ABNORMAL_CONDITION}, DISPLAY_SEQUENCE: {item.DISPLAY_SEQUENCE}");
            }

            // Return the list
            return resultList;
        }



        public List<TB_M_PENDING_ABNORMAL_CONDITIONS> GetAbnormalConditionById(decimal checkItemId, decimal problemSourceId)
        {
            return _sqlConn.Table<TB_M_PENDING_ABNORMAL_CONDITIONS>()
                .Where(x => x.PK_ID_CHECK_ITEM == checkItemId && x.PK_ID_PROBLEM_SRC == problemSourceId)
                .ToList();

        }

        public string GetAbnormalCon_Names(decimal abnormalId)
        {
            return _sqlConn.Table<TB_M_ABNORMAL_CONDITION>().Where(x => x.PK_ID == abnormalId && x.IS_ACTIVE == true).Select(y => y.ABNORMAL_CONDITION_NAME).FirstOrDefault();
        }
        //Save Area Inspection
        public void SaveAreaInspec(General_AssemblyModel defect)
        {
            try
            {
                var areadata = _sqlConn.Table<TB_R_VEH_DEFECT_H>().ToList();
                if (areadata.Count > 0)
                {
                    var data = _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 1 && x.PK_ID_CHEKITEM_GR_ABR_CON == defect.Ab_con_Id && x.PK_ID_AREA == defect.areaId).ToList().FirstOrDefault();
                    if (data == null)
                    {
                        _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = areadata[areadata.Count - 1].PK_ID + 1, PK_ID_CHEKITEM_GR_ABR_CON = defect.Ab_con_Id, PK_ID_AREA = defect.areaId, ACTUAL_VALUE = defect.Ab_Con_ActualValue, DEFECT_PROIRITY = defect.DefectPriority, DECLARATION_TYPE = 1 });
                    }
                    else
                    {
                        _sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(x => x.PK_ID == data.PK_ID);
                        _sqlConn.Insert(new TB_R_VEH_DEFECT_H
                        {
                            PK_ID = data.PK_ID,
                            PK_ID_CHEKITEM_GR_ABR_CON = defect.Ab_con_Id,
                            PK_ID_AREA = defect.areaId,
                            ACTUAL_VALUE = defect.Ab_Con_ActualValue,
                            DEFECT_PROIRITY = defect.DefectPriority,
                            DECLARATION_TYPE = 1
                        });
                    }
                }
                else
                {
                    _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = 1, PK_ID_CHEKITEM_GR_ABR_CON = defect.Ab_con_Id, PK_ID_AREA = defect.areaId, ACTUAL_VALUE = defect.Ab_Con_ActualValue, DEFECT_PROIRITY = defect.DefectPriority, DECLARATION_TYPE = 1 });
                }
            }
            catch(Exception ex)
            { }
            
        }
        //GetAll Area Inspection Defects
        public List<TB_R_VEH_DEFECT_H> Get_AreaInspecDefects(decimal areaId)
        {
            return _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 1 && x.PK_ID_CHEKITEM_GR_ABR_CON != 0 && x.PK_ID_AREA == areaId).ToList();

        }

        public List<TB_R_VEH_DEFECT_H> GetAll_AreaInspecDefects()
        {
            return _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 1 && x.PK_ID_CHEKITEM_GR_ABR_CON != 0).ToList();

        }
        public List<TB_R_VEH_DEFECT_H> GetAll_Area_WholeArea_Defects()
        {
            return _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 1).ToList();

        }
        //Delete Area Inspection defects
        public void Delete_AreaInspecDefects()
        {
            var data = _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 1 && x.PK_ID_CHEKITEM_GR_ABR_CON != 0).Select(x => x.PK_ID).ToList();
            data.ForEach(x => _sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(y => y.PK_ID == x));
        }
        public void Delete_AreaInspecDefect_BasedOnConditionId(decimal areaId, decimal conditionId)
        {
            var data = _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 1 && x.PK_ID_AREA == areaId && x.PK_ID_CHEKITEM_GR_ABR_CON == conditionId).Select(x => x.PK_ID).ToList();
            data.ForEach(x => _sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(y => y.PK_ID == x));
        }
        //Spec Inspection

        public List<TB_M_SPEC_CHECKLIST_MAPPING> GetSpecMapping()
        {
            List<TB_M_SPEC_CHECKLIST_MAPPING> mainList = new List<TB_M_SPEC_CHECKLIST_MAPPING>();


            var applicableId = GlobalSettings.Instance.IsSubAssyLine
    ? _sqlConn.Table<TB_M_CRITICAL_PART>()
        .Where(cp => cp.SUB_ASSY_PART_NUMBER == GlobalSettings.Instance.ScannedVIN)
        .Select(cp => cp.APPLICABLE_ID)
        .FirstOrDefault()
    : _sqlConn.Table<TB_M_CRITICAL_PART>()
        .Where(cp => cp.VIN == GlobalSettings.Instance.ScannedVIN)
        .Select(cp => cp.APPLICABLE_ID)
        .FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalKatashikiCode))
            {
                mainList = _sqlConn.Table<TB_M_SPEC_CHECKLIST_MAPPING>()
       .Where(x => x.PK_ID_PROCESS == ProcessId
                   && x.PK_ID_SUFFIX == SuffixId
                   && x.PK_ID_COLOR == ColorId
                   && x.PK_ID_MANUAL == ManualId
                   && x.PK_ID_KATASHIKI == katashikiId

                   && x.START_SCHEDULE_PK_ID <= applicableId
                   && (x.END_SCHEDULE_PK_ID == null || x.END_SCHEDULE_PK_ID > applicableId))
       .Distinct()
       .OrderBy(x => x.SPEC_CHECK_ITEM_SEQUENCE)
       .ToList();

            }
            else
            {
                mainList = _sqlConn.Table<TB_M_SPEC_CHECKLIST_MAPPING>()
         .Where(x => x.PK_ID_PROCESS == ProcessId
                     && x.PK_ID_SUFFIX == SuffixId
                     && x.PK_ID_COLOR == ColorId
                     && x.PK_ID_MANUAL == ManualId
                     && x.START_SCHEDULE_PK_ID <= applicableId
                     && (x.END_SCHEDULE_PK_ID == null || x.END_SCHEDULE_PK_ID > applicableId))
         .Distinct()
         .OrderBy(x => x.SPEC_CHECK_ITEM_SEQUENCE)
         .ToList();
            }
             

            // Get the main IDs list from the filtered main list
            var MainIdsList = mainList.Select(x => x.PK_ID_SPEC_CHECK_ITEM).ToList();

            // Fetch conditions list using the IDs
            var conditionsList = GetSpecInspec_CheckItemsList(MainIdsList);

            // Get condition list IDs for filtering
            var conditionListIds = conditionsList.Select(x => x.PK_ID_SPEC_CHECKITEM).ToList();

            // Filter the main list further based on conditions list IDs
            mainList = mainList.Where(x => conditionListIds.Contains(x.PK_ID_SPEC_CHECK_ITEM)).ToList();

            return mainList;

        }
        public string GetSpecInspecName(decimal specId)
        {
            return _sqlConn.Table<TB_M_SPEC_CHECKLIST_MASTER>().Where(x => x.PK_ID == specId && x.IS_ACTIVE == true).Select(x => x.SPEC_CHECK_ITEM_NAME).FirstOrDefault();
        }
        public List<TB_M_SPEC_CHECKLIST_MASTER> GetSpecInspecNameList(List<decimal> specId)
        {
            return _sqlConn.Table<TB_M_SPEC_CHECKLIST_MASTER>().Where(x => specId.Contains(x.PK_ID) && x.IS_ACTIVE == true).ToList();
        }
        public List<TB_M_SPECITEM_FAMILY> GetSpecFamilyNameList(List<decimal> specId, string globalVehicleSuffix)
        {
            try
            {
                var modelCode = App.Database.GetModelCode(GlobalSettings.Instance.GlobalKatashikiCode, GlobalSettings.Instance.GlobalVehicleSuffix);
                return _sqlConn.Table<TB_M_SPECITEM_FAMILY>().Where(x => specId.Contains(x.PK_ID_SPECITEM) && x.IS_ACTIVE == true && x.SUFFIX_NAME == globalVehicleSuffix && x.PK_ID_MODEL == modelCode).ToList();

            }
            catch(Exception ex)
            {
                List<TB_M_SPECITEM_FAMILY> specfamily = new List<TB_M_SPECITEM_FAMILY>();
                return specfamily;
            }
        }
        public List<TB_M_SPEC_CONDITION> GetSpecInspec_CheckItems(decimal specItemId)
        {
            return _sqlConn.Table<TB_M_SPEC_CONDITION>().Where(x => x.PK_ID_SPEC_CHECKITEM == specItemId && x.IS_ACTIVE == true).ToList();
        }
        public List<TB_M_SPEC_CONDITION> GetSpecInspec_CheckItemsList(List<decimal> specItemId)
        {
            return _sqlConn.Table<TB_M_SPEC_CONDITION>().Where(x => specItemId.Contains(x.PK_ID_SPEC_CHECKITEM) && x.IS_ACTIVE == true).OrderBy(x => x.DISPLAY_SEQUENCE).ToList();
        }
        //Spec Inspection Save details
        public void SaveSpecDefects(decimal specId, decimal selectedConditionId, string defectDesc, int declaration_type = 2, string FamilyName = "", bool base_value = false, string std_Base_Value = "", bool is_COND_MISMATCH = false)
        {
            decimal Declaration_Type = declaration_type;
            var specdata = _sqlConn.Table<TB_R_VEH_DEFECT_H>().ToList();
            if (specdata.Count > 0)
            {

                var data = _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => (x.DECLARATION_TYPE == 2 || x.DECLARATION_TYPE == 10) && x.PK_ID_SPEC_CHECK_ITEM_MAP == specId).ToList().FirstOrDefault();
                if (data == null)
                {
                    _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = specdata[specdata.Count - 1].PK_ID + 1, PK_ID_SPEC_CHECK_ITEM_MAP = specId, PK_ID_SELECTED_SPEC_CON = selectedConditionId, DECLARATION_TYPE = Declaration_Type, DEFECT_DESCRIPTION = defectDesc, FAMILY_NAME = FamilyName, IS_BASE_VALUE = base_value, STD_BASE_VALUE = std_Base_Value, IS_STD_VALUE_MISMATCH = is_COND_MISMATCH });
                }
                else
                {

                    _sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(x => x.PK_ID == data.PK_ID);
                    _sqlConn.Insert(new TB_R_VEH_DEFECT_H
                    {
                        PK_ID = data.PK_ID,
                        PK_ID_SPEC_CHECK_ITEM_MAP = specId,
                        PK_ID_SELECTED_SPEC_CON = selectedConditionId,
                        DECLARATION_TYPE = Declaration_Type,
                        DEFECT_DESCRIPTION = defectDesc,
                        FAMILY_NAME = FamilyName,
                        IS_BASE_VALUE = base_value,
                        STD_BASE_VALUE = std_Base_Value,
                        IS_STD_VALUE_MISMATCH = is_COND_MISMATCH
                    });
                }
            }
            else
            {
                _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = 1, PK_ID_SPEC_CHECK_ITEM_MAP = specId, PK_ID_SELECTED_SPEC_CON = selectedConditionId, DECLARATION_TYPE = Declaration_Type, DEFECT_DESCRIPTION = defectDesc, FAMILY_NAME = FamilyName, IS_BASE_VALUE = base_value, STD_BASE_VALUE = std_Base_Value, IS_STD_VALUE_MISMATCH = is_COND_MISMATCH });
            }
        }
        //Get All Spec Inspec Defects
        public List<TB_R_VEH_DEFECT_H> GetAll_SpecDefects()
        {
            return _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => (x.DECLARATION_TYPE == 2 || x.DECLARATION_TYPE == 10)).ToList();
        }
        //Delete SPec Inspec Defects
        public void Delete_SpecInspecDefects()
        {
            var data = _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 2).Select(x => x.PK_ID).ToList();
            data.ForEach(x => _sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(y => y.PK_ID == x));
        }
        public void DeleteSpecDefect_BasedOnMappingId(decimal mappingId)
        {
            _sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(x => x.DECLARATION_TYPE == 2 && x.PK_ID_SPEC_CHECK_ITEM_MAP == mappingId);
        }

        /// To get summary details
        public int Get_TotalChecksCount()
        {
            var data = _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>().Where(x => x.IS_ACTIVE == true).ToList();
            return data.Count;
        }
        // To get total Spec items
        public int Get_TotalSpecItems()
        {
            var data = _sqlConn.Table<TB_M_SPEC_CHECKLIST_MAPPING>().Where(x => x.IS_ACTIVE == true).ToList();
            return data.Count;
        }
        // To check for existing defects
        public decimal Get_InspCheckId_BasedOnConMap(decimal conditionId)
        {
            return _sqlConn.Table<TB_M_CHKITEM_GR_ABNORML_CON_MAP>().Where(x => x.PK_ID == conditionId && x.IS_ACTIVE == true).Select(x => x.PK_ID_INSP_CHEKITEM).FirstOrDefault();
        }
        public List<decimal> Get_InspCheckIds_BasedOnAbnormalCondition(decimal conditionId)
        {
            return _sqlConn.Table<TB_M_CHKITEM_GR_ABNORML_CON_MAP>()
                           .Where(x => x.PK_ID == conditionId && x.IS_ACTIVE == true)
                           .Select(x => x.PK_ID_INSP_CHEKITEM)
                           .ToList();
        }
        //To get Area based on Insp Check Id
        public decimal Get_AreadId_BasedOnInspCheckId(decimal InspCheckId)
        {
            return _sqlConn.Table<TB_M_INSP_CHECKITEM>().Where(x => x.PK_ID == InspCheckId && x.IS_ACTIVE == true).Select(x => x.PK_ID_VEHICLE_AREA).FirstOrDefault();
        }
        //To get priority names
        public string Get_PriorityName(decimal priorityId)
        {
            return _sqlConn.Table<TB_M_DEFECT_PRIORITY_MASTER>().Where(x => x.PK_ID == priorityId && x.IS_ACTIVE == true).Select(x => x.DEFECT_PRIORITY_NAME).FirstOrDefault();
        }
        public void ClearCriticalCheckItemDefects()
        {
            var existingdefects = _sqlConn.Table<TB_R_VEH_DEFECT_H>()
      .Where(x => x.DECLARATION_TYPE == 1 && x.PK_ID_CHEKITEM_GR_ABR_CON != 0)
      .ToList();

            var criticalCheckItemList = App.Database.GetCriticalCheckItems();

            if (criticalCheckItemList != null && criticalCheckItemList.Count > 0)
            {
              
                var criticalCheckItemIds = new HashSet<decimal>(criticalCheckItemList.Select(x => x.PK_ID_CHECKITEM));

                foreach (var item in existingdefects)
                {
                    // Fetch the corresponding check item ID
                    var checkitemid = _sqlConn.Table<TB_M_CHKITEM_GR_ABNORML_CON_MAP>()
                        .Where(x => x.PK_ID == item.PK_ID_CHEKITEM_GR_ABR_CON)
                        .Select(x => x.PK_ID_INSP_CHEKITEM)
                        .FirstOrDefault();

                    try
                    {
                        _sqlConn.Execute("DELETE FROM TB_R_VEH_DEFECT_H WHERE DECLARATION_TYPE = ? AND PK_ID_CHEKITEM_GR_ABR_CON = ?", item.DECLARATION_TYPE, item.PK_ID_CHEKITEM_GR_ABR_CON);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error while deleting record with ID {item.PK_ID}: {ex.Message}");
                       
                    }
                }
            }

            // Now `existingdefects` contains only non-critical items


        }
        public string Get_PriorityImageForArea(List<TB_M_INSP_CHECKITEM> checkItemList)
        {
            var checkItems = checkItemList.Where(x => x.PK_ID_DEFECT_PRIORITY != 0).ToList();
            var sequenceList = new List<decimal>();
            checkItems.ForEach(y => { var d = _sqlConn.Table<TB_M_DEFECT_PRIORITY_MASTER>().Where(x => x.PK_ID == y.PK_ID_DEFECT_PRIORITY && x.IS_ACTIVE == true).Select(s => s.DISPLAY_SEQUENCE).FirstOrDefault(); sequenceList.Add(d); });
            var minValue = sequenceList.Min();
            return _sqlConn.Table<TB_M_DEFECT_PRIORITY_MASTER>().Where(x => x.DISPLAY_SEQUENCE == minValue && x.IS_ACTIVE == true).Select(x => x.PHOTO_PATH).FirstOrDefault();
        }
        public string Get_PriorityForCheckItem(decimal prId)
        {
            try
            {
                DefectPriority = _sqlConn.Table<TB_M_DEFECT_PRIORITY_MASTER>().Where(x => x.IS_ACTIVE == true).ToList();

                if (DefectPriority == null)
                    return null;
                var p = DefectPriority
                    .Where(x => x.PK_ID == prId && x.IS_ACTIVE == true)
                    .Select(x => x.PHOTO_PATH)
                    .FirstOrDefault();

                return p;
            }
            catch (Exception ex)
            {
                // Optional: log or handle the exception
                App.WriteLog.Log($"Error in Get_PriorityForCheckItem: {ex.Message}", ex.Source, GlobalSettings.Instance.GlobalUserID);
                return null;
            }
        }


        public List<TB_M_MANUAL_SFX_MAP> GetManualCodesBySuffixId(List<decimal> suffixIds)
        {
            List<TB_M_MANUAL_SFX_MAP> manualCodes = new List<TB_M_MANUAL_SFX_MAP>();

            try
            {
                manualCodes = _sqlConn.Table<TB_M_MANUAL_SFX_MAP>()
                    .Where(x => x.IS_ACTIVE == true && suffixIds.Contains(x.PK_ID_SUFFIX))
                    .ToList();
            }
            catch (Exception ex)
            {
                // Log or handle exception
            }

            return manualCodes;
        }

        public (decimal PriorityId, string PhotoPath, bool IsPhotogrid) GetPriorityDetails(decimal pkIdCheckItem)
        {
            // Fetch the data from TB_M_INSP_CHECKITEM based on the provided PK_ID_CHECKITEM
            var data = _sqlConn
                .Table<TB_M_INSP_CHECKITEM>()
                .FirstOrDefault(item => item.PK_ID == pkIdCheckItem);

            // Return PriorityId and PhotoPath; use default values if data is not found
            return data != null ? (data.PK_ID_DEFECT_PRIORITY, data.PHOTO_PATH, data.IS_PHOTOGRID) : (0, string.Empty, false);
        }

        public decimal GetAreaId(decimal pkIdCheckItem)
        {
            // Use LINQ to filter data from the table based on the provided PK_ID_CHECKITEM
            var data = _sqlConn
                .Table<TB_M_CHECK_ITEM_SFX_PR_MAP>()
                .FirstOrDefault(item => item.PK_ID_INSP_CHECK_ITEM == pkIdCheckItem);

            // Return the PriorityId if the item is found, otherwise return 0 or a default value
            return data?.PK_ID_AREA ?? 0;
        }

        //// TO get the masterDataCount
        //public int Get_MasterDataCount()
        //{
        //    var data = _sqlConn.Table<TB_M_MASTER_DATA_SYNC_COUNT>().Select(x => x.MASTER_DATA_COUNT).FirstOrDefault();
        //    return data;
        //}
        //get image count
        public int Get_ImageCount()
        {
            var data = _sqlConn.Table<TB_M_MASTER_DATA_SYNC_COUNT>().Select(x => x.IMAGE_COUNT).FirstOrDefault();
            return data;
        }
        public int Get_PkIdDivision()
        {
            var data = _sqlConn.Table<TB_M_MASTER_DATA_SYNC_COUNT>().Select(x => x.PK_ID_DIVISION).FirstOrDefault();
            return data;
        }
        ////get Mapped Data Count
        //public int Get_MappedDataCount()
        //{
        //    var data = _sqlConn.Table<TB_M_MASTER_DATA_SYNC_COUNT>().Select(x => x.MAPPED_DATA_COUNT).FirstOrDefault();
        //    return data;
        //}
        /////get plant code

        public DataCounts GetAllDataCounts()
        {
            var data = _sqlConn.Table<TB_M_MASTER_DATA_SYNC_COUNT>()
                               .Select(x => new DataCounts
                               {
                                   MasterDataCount = x.MASTER_DATA_COUNT
                                  
                               })
                               .FirstOrDefault();
            return data; 
        }
        public List<ScheduleResult> GetSchedulesForSync(DateTime serverDateTime)
        {
            try
            {
                // Convert server datetime to 24-hour format string
                string serverDateTimeStr = serverDateTime.ToString("yyyy-MM-dd HH:mm:ss");

                // Direct concatenation of datetime into SQL
                string query =
                "WITH RankedSchedule AS (" +
                "    SELECT " +
                "        PK_ID, MAPPED_DATA_COUNT, PK_ID_PROCESS, PK_ID_MODEL, " +
                "        ROW_NUMBER() OVER ( " +
                "            PARTITION BY PK_ID_PROCESS, PK_ID_MODEL " +
                "            ORDER BY PK_ID DESC " +
                "        ) AS rn_not_null " +
                "    FROM TB_M_SCHEDULE " +
                "    WHERE IS_ACTIVE = 1 " +
                "      AND MAPPED_DATA_COUNT IS NOT NULL AND TRIM(MAPPED_DATA_COUNT) <> '' " +
                "      AND MOBILE_SYNCH_DATETIME IS NOT NULL AND TRIM(MOBILE_SYNCH_DATETIME) <> '' " +
                "      AND MOBILE_SYNCH_DATETIME <= '" + serverDateTimeStr + "' " +
                "), " +
                "LatestNonNull AS ( " +
                "    SELECT PK_ID, MAPPED_DATA_COUNT " +
                "    FROM RankedSchedule " +
                "    WHERE rn_not_null = 1 " +
                "), " +
                "NullSynchRecords AS ( " +
                "    SELECT PK_ID, MAPPED_DATA_COUNT " +
                "    FROM TB_M_SCHEDULE " +
                "    WHERE IS_ACTIVE = 1 " +
                "          AND (MAPPED_DATA_COUNT IS NULL OR TRIM(MAPPED_DATA_COUNT) = '') " +
                "      AND MOBILE_SYNCH_DATETIME IS NOT NULL AND TRIM(MOBILE_SYNCH_DATETIME) <> '' " +
                "      AND MOBILE_SYNCH_DATETIME <= '" + serverDateTimeStr + "' " +
                ") " +
                "SELECT PK_ID AS SCHEDULE_PK_ID, " +
                "       COALESCE(NULLIF(MAPPED_DATA_COUNT, ''), 0) AS LastSyncedPK_ID " +
                "FROM NullSynchRecords " +
                "UNION " +
                "SELECT PK_ID AS SCHEDULE_PK_ID, " +
                "       COALESCE(NULLIF(MAPPED_DATA_COUNT, ''), 0) AS LastSyncedPK_ID " +
                "FROM LatestNonNull;";

                System.Diagnostics.Debug.WriteLine("Executing SQL: " + query);

                return _sqlConn.Query<ScheduleResult>(query);
            }
            catch (SQLiteException ex)
            {
                Console.WriteLine($"SQLite error: {ex.Message}");
                return new List<ScheduleResult>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General error: {ex.Message}");
                return new List<ScheduleResult>();
            }
        }







        public string Get_PlantCode()
        {
            var data = _sqlConn.Table<TB_M_MASTER_DATA_SYNC_COUNT>().Select(x => x.PLANT_CODE).FirstOrDefault();
            return data;
        }
        public int Get_DivisionID()
        {
            var data = _sqlConn.Table<TB_M_MASTER_DATA_SYNC_COUNT>().Select(x => x.PK_ID_DIVISION).FirstOrDefault();
            return data;
        }
       

        public List<int> GetSchedulePKIDs()
        {
            List<int> schedulePKIDs = new List<int>();
            try
            {
                var allSchedules = _sqlConn.Table<TB_M_SCHEDULE>().ToList();

                schedulePKIDs = allSchedules
                    .Where(x =>
                    {
                        bool isValidDateTime = DateTime.TryParse(x.MOBILE_SYNCH_DATETIME, out DateTime mobileSyncDateTime);

                        return isValidDateTime &&
                               mobileSyncDateTime <= GlobalSettings.Instance.ServerDateTime &&
                               (string.IsNullOrEmpty(x.MOBILE_SYNCH_STATUS) || x.MOBILE_SYNCH_STATUS == null);
                    })
                    .Select(x => x.PK_ID)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching schedule PK_IDs: {ex.Message}");
            }

            return schedulePKIDs;
        }
        public List<int> GetModifiedSchedulePKID()
        {
            List<int> schedulePKIDs = new List<int>();
            try
            {
                var allSchedules = _sqlConn.Table<TB_M_SCHEDULE>().ToList();

                schedulePKIDs = allSchedules
                    .Where(x => x.MOBILE_SYNCH_STATUS == "Y")

                    .Select(x => x.PK_ID).OrderBy(x => x)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching schedule PK_IDs: {ex.Message}");
            }

            return schedulePKIDs;
        }



        public bool HasPendingSchedules()
        {
            try
            {
                return _sqlConn.Table<TB_M_SCHEDULE>().Any(x =>
                    DateTime.TryParse(x.MOBILE_SYNCH_DATETIME, out DateTime mobileSyncDateTime) &&
                    mobileSyncDateTime <= GlobalSettings.Instance.ServerDateTime &&
                    (string.IsNullOrEmpty(x.MOBILE_SYNCH_STATUS) || x.MOBILE_SYNCH_STATUS == null)
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking for pending schedules: {ex.Message}");
                return false;
            }
        }

        //public bool HasPendingSchedules()
        //{
        //    try
        //    {
        //        var allSchedules = _sqlConn.Table<TB_M_SCHEDULE>().ToList();

        //        return allSchedules.Any(x =>
        //        {
        //            bool isValidDate = DateTime.TryParseExact(
        //                x.SCHEDULE_IMPLIMENT_DATE,
        //                "dd/MM/yyyy",
        //                System.Globalization.CultureInfo.InvariantCulture,
        //                System.Globalization.DateTimeStyles.None,
        //                out DateTime scheduleDate);

        //            bool isValidTime = TimeSpan.TryParse(x.SCHEDULE_IMPLIMENT_TIME, out TimeSpan scheduleTime);

        //            return isValidDate && scheduleDate <= GlobalSettings.Instance.ServerDate &&
        //                   isValidTime && scheduleTime <= GlobalSettings.Instance.ServerTime &&
        //                   (string.IsNullOrEmpty(x.MOBILE_SYNCH_STATUS) || x.MOBILE_SYNCH_STATUS == null);
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error checking for pending schedules: {ex.Message}");
        //        return false;
        //    }
        //}

        //public void DeleteExpiredCheckItemsAndSpecChecklistMapping()
        //{
        //    try
        //    {
        //        var allSchedules = _sqlConn.Table<TB_M_SCHEDULE>().ToList();

        //        var expiredScheduleIds = allSchedules
        //            .Where(x =>
        //            {
        //                bool isValidDate = DateTime.TryParse(x.SCHEDULE_IMPLIMENT_DATE, out DateTime scheduleDate);

        //                return isValidDate && scheduleDate < GlobalSettings.Instance.ServerDateTime.AddDays(-32);
        //            })
        //            .Select(x => x.PK_ID)
        //            .ToList();

        //        if (!expiredScheduleIds.Any())
        //        {
        //            Console.WriteLine("No expired schedules found.");
        //            return;
        //        }

        //        var allCheckItems = _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>().ToList();
        //        var allSpecChecklistMappings = _sqlConn.Table<TB_M_SPEC_CHECKLIST_MAPPING>().ToList();

        //        var checkItemsToDelete = allCheckItems
        //            .Where(item => expiredScheduleIds.Contains(item.END_SCHEDULE_PK_ID))
        //            .ToList();

        //        var specMappingsToDelete = allSpecChecklistMappings
        //            .Where(mapping => expiredScheduleIds.Contains(mapping.END_SCHEDULE_PK_ID))
        //            .ToList();

        //        foreach (var item in checkItemsToDelete)
        //        {
        //            _sqlConn.Delete(item);
        //        }

        //        foreach (var mapping in specMappingsToDelete)
        //        {
        //            _sqlConn.Delete(mapping);
        //        }

        //        Console.WriteLine("Expired check items and spec checklist mappings deleted successfully.");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error deleting expired data: {ex.Message}");
        //    }
        //}
        public void DeleteExpiredCheckItemsAndSpecChecklistMapping()
        {
            try
            {
                int expiryDays = GlobalSettings.Instance.SyncDataExpiryDays + 1;
                DateTime cutoffDate = GlobalSettings.Instance.ServerDateTime.AddDays(-expiryDays);

                var allSchedules = _sqlConn.Table<TB_M_SCHEDULE>()
                                           .Where(x => !string.IsNullOrWhiteSpace(x.SCHEDULE_IMPLIMENT_DATE))
                                           .ToList();

                var schedulesWithDate = new List<(TB_M_SCHEDULE Row, DateTime Date)>();
                foreach (var s in allSchedules)
                {
                    if (DateTime.TryParse(s.SCHEDULE_IMPLIMENT_DATE, out var d))
                        schedulesWithDate.Add((s, d));
                }

                if (schedulesWithDate.Count == 0)
                {
                    Console.WriteLine("No schedules with valid dates.");
                    return;
                }

                _sqlConn.RunInTransaction(() =>
                {
                    var groups = schedulesWithDate.GroupBy(x => new { x.Row.PK_ID_MODEL, x.Row.PK_ID_PROCESS });

                    foreach (var grp in groups)
                    {
                        var top = grp.OrderByDescending(x => x.Date)
                                     .ThenByDescending(x => x.Row.PK_ID)
                                     .First();

                        if (top.Date < cutoffDate)
                        {
                            var modelId = grp.Key.PK_ID_MODEL;
                            var processId = grp.Key.PK_ID_PROCESS;
                            var topPkId = top.Row.PK_ID;

                            // TB_M_CHECK_ITEM_SFX_PR_MAP
                            string checkItemsDeleteQuery =
                                "DELETE FROM TB_M_CHECK_ITEM_SFX_PR_MAP " +
                                "WHERE PK_ID_MODEL = " + modelId +
                                " AND PK_ID_PROCESS = " + processId +
                                " AND END_SCHEDULE_PK_ID < " + topPkId + ";";
                            _sqlConn.Execute(checkItemsDeleteQuery);

                            // TB_M_SPEC_CHECKLIST_MAPPING
                            string specMappingsDeleteQuery =
                                "DELETE FROM TB_M_SPEC_CHECKLIST_MAPPING " +
                                "WHERE PK_ID_MODEL = " + modelId +
                                " AND PK_ID_PROCESS = " + processId +
                                " AND END_SCHEDULE_PK_ID < " + topPkId + ";";
                            _sqlConn.Execute(specMappingsDeleteQuery);
                        }
                    }
                });

                Console.WriteLine("Expired check items and spec checklist mappings deleted.");
            }
            catch (Exception ex)
            {
                App.WriteLog.Log(
                    ex.Message,
                    ex.Source,
                    $"{GlobalSettings.Instance.GlobalUserID}-{GlobalSettings.Instance.GlobalProcessCode}"
                );
                Console.WriteLine($"Error deleting expired data: {ex.Message}");
            }
        }
        


        public void SaveDefect_SummaryBulk(List<TB_R_DEFECT_SUMMARY> summaries)
        {
            if (summaries == null || summaries.Count == 0)
                return;
            decimal nextSummaryPKID = _sqlConn.Table<TB_R_DEFECT_SUMMARY>()
                                              .OrderByDescending(x => x.PK_ID)
                                              .Select(x => x.PK_ID)
                                              .FirstOrDefault() + 1;
            try
            {
                _sqlConn.RunInTransaction(() =>
                {
                    foreach (var summary in summaries)
                    {
                        summary.PK_ID = nextSummaryPKID++;
                        _sqlConn.Insert(summary);
                    }
                });
            }
            catch (Exception ex)
            {
                App.WriteLog.Log(ex.Message, "DBConnection.cs", "SavePendingSummaryBulk");
            }
        }
        public List<TB_R_INSP_MISS_VEHICLES> Get_INSP_MISS_VEHICLES()
        {
            List<TB_R_INSP_MISS_VEHICLES> tB_R_INSP_MISS_VEHICLEs = new List<TB_R_INSP_MISS_VEHICLES>();
            try
            {
                tB_R_INSP_MISS_VEHICLEs = _sqlConn.Table<TB_R_INSP_MISS_VEHICLES>().ToList();

            }
            catch(Exception ex)
            {
                tB_R_INSP_MISS_VEHICLEs = new List<TB_R_INSP_MISS_VEHICLES>();
            }
            return tB_R_INSP_MISS_VEHICLEs;

        }

        public void Save_InspectionMissVehicles(double PK_ID_VEHICLE, double PK_ID_SUB_ASSY, string VIN, string SUB_ASSY_PART_NO)
        {
            {
                var tabledata = _sqlConn.Table<TB_R_INSP_MISS_VEHICLES>().ToList();
                if (tabledata.Count > 0)
                {
                    TB_R_INSP_MISS_VEHICLES data = new TB_R_INSP_MISS_VEHICLES();
                    if (PK_ID_VEHICLE != 0)
                    {
                         data = _sqlConn.Table<TB_R_INSP_MISS_VEHICLES>().Where(x => x.VIN_NO == VIN).ToList().FirstOrDefault();
                    }
                    else
                    {
                         data = _sqlConn.Table<TB_R_INSP_MISS_VEHICLES>().Where(x => x.PK_ID_SUB_ASSY == PK_ID_SUB_ASSY).ToList().FirstOrDefault();
                    }
                    
                    if (data == null)
                    {
                        _sqlConn.Insert(new TB_R_INSP_MISS_VEHICLES { PK_ID = tabledata[tabledata.Count - 1].PK_ID + 1, PK_ID_SUB_ASSY = PK_ID_SUB_ASSY, PK_ID_VEHICLE = PK_ID_VEHICLE, SUB_ASSY_PART_NO = SUB_ASSY_PART_NO, VIN_NO = VIN });
                    }
                    else
                    {
                        _sqlConn.Table<TB_R_INSP_MISS_VEHICLES>().Delete(x => x.PK_ID == data.PK_ID);
                        _sqlConn.Insert(new TB_R_INSP_MISS_VEHICLES
                        {
                            PK_ID = tabledata[tabledata.Count - 1].PK_ID + 1,
                            PK_ID_SUB_ASSY = PK_ID_SUB_ASSY,
                            PK_ID_VEHICLE = PK_ID_VEHICLE,
                            VIN_NO = VIN,
                            SUB_ASSY_PART_NO = SUB_ASSY_PART_NO
                        });

                    }
                }
                else
                {
                    _sqlConn.Insert(new TB_R_INSP_MISS_VEHICLES
                    {
                        PK_ID = 1,
                        PK_ID_SUB_ASSY = PK_ID_SUB_ASSY,
                        PK_ID_VEHICLE = PK_ID_VEHICLE,
                        VIN_NO = VIN,
                        SUB_ASSY_PART_NO = SUB_ASSY_PART_NO
                    });
                }
            }
        }

        public void SavePending_SummaryBulk(List<TB_M_PENDING_SUMMARY> summaries)
        {
            if (summaries == null || summaries.Count == 0)
                return;
            decimal nextSummaryPKID = _sqlConn.Table<TB_M_PENDING_SUMMARY>()
                                              .OrderByDescending(x => x.PK_ID)
                                              .Select(x => x.PK_ID)
                                              .FirstOrDefault() + 1;

            decimal nextAbnormalPKID = _sqlConn.Table<TB_M_PENDING_ABNORMAL_CONDITIONS>()
                                               .OrderByDescending(x => x.PK_ID)
                                               .Select(x => x.PK_ID)
                                               .FirstOrDefault() + 1;
            try
            {
                _sqlConn.RunInTransaction(() =>
                {
                    foreach (var summary in summaries)
                    {
                        summary.PK_ID = nextSummaryPKID++;
                        _sqlConn.Insert(summary);
                        if (!string.IsNullOrEmpty(summary.PK_ID_ABNORMAL_CONDITIONS))
                        {
                            var abnormalIds = summary.PK_ID_ABNORMAL_CONDITIONS
                                                 .Split(',')
                                                 .Select(id => int.Parse(id.Trim()));
                            foreach (var id in abnormalIds)
                            {
                                _sqlConn.Insert(new TB_M_PENDING_ABNORMAL_CONDITIONS
                                {
                                    PK_ID = nextAbnormalPKID++,
                                    PK_ID_ABNORMAL_CONDITION = id,
                                    PK_ID_CHECK_ITEM = summary.PK_ID_INSPECTION_CHECK_ITEM,
                                    PK_ID_PROBLEM_SRC = summary.PK_ID_PROBLEM_SRC
                                });
                            }
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                App.WriteLog.Log(ex.Message, "DBConnection.cs", "SavePendingSummaryBulk");
            }
        }

        public void SaveCheckitem(TB_M_CRITICAL_CHECKITEMS tB_M_CRITICAL_CHECKITEMS)
        {
            var tabledata = _sqlConn.Table<TB_M_CRITICAL_CHECKITEMS>().ToList();

            // If the table contains any data, assign the next PK_ID
            decimal nextPKID = tabledata.Count > 0 ? tabledata[tabledata.Count - 1].PK_ID + 1 : 1;

            // Insert a new record without checking for existing entries
            _sqlConn.Insert(new TB_M_CRITICAL_CHECKITEMS
            {
                PK_ID = nextPKID,
                PK_ID_HENKATEN = tB_M_CRITICAL_CHECKITEMS.PK_ID_HENKATEN,
                HENKATEN_NAME = tB_M_CRITICAL_CHECKITEMS.HENKATEN_NAME,
                PK_ID_CHECKITEM = tB_M_CRITICAL_CHECKITEMS.PK_ID_CHECKITEM,
                CHECKITEM_NAME = tB_M_CRITICAL_CHECKITEMS.CHECKITEM_NAME,
                PK_ID_ABNORMAL_CONDITION = tB_M_CRITICAL_CHECKITEMS.PK_ID_ABNORMAL_CONDITION,
                ABNORMAL_CONDITION = tB_M_CRITICAL_CHECKITEMS.ABNORMAL_CONDITION,
                PK_ID_PROBLEM_SOURCE = tB_M_CRITICAL_CHECKITEMS.PK_ID_PROBLEM_SOURCE,
                PK_ID_PROCESS = tB_M_CRITICAL_CHECKITEMS.PK_ID_PROCESS,
                PROCESS_NAME = tB_M_CRITICAL_CHECKITEMS.PROCESS_NAME,
                PK_ID_CHEKITEM_GR_ABR_CON = tB_M_CRITICAL_CHECKITEMS.PK_ID_CHEKITEM_GR_ABR_CON

            });
        }
        public void SaveHenkaten_Details(TB_M_HENKATEN_DETAILS tB_M_HENKATEN_DETAILS)
        {
            var tabledata = _sqlConn.Table<TB_M_HENKATEN_DETAILS>().ToList();

            // If the table contains any data, assign the next PK_ID
            decimal nextPKID = tabledata.Count > 0 ? tabledata[tabledata.Count - 1].PK_ID + 1 : 1;

            // Insert a new record without checking for existing entries
            _sqlConn.Insert(new TB_M_HENKATEN_DETAILS
            {
                PK_ID = nextPKID,
                HENKATEN_NAME = tB_M_HENKATEN_DETAILS.HENKATEN_NAME,
                HENKATEN_REG_NO = tB_M_HENKATEN_DETAILS.HENKATEN_REG_NO,
                LINE_NAME = tB_M_HENKATEN_DETAILS.LINE_NAME,
                PROCESS_NAME = tB_M_HENKATEN_DETAILS.PROCESS_NAME,
                REGISTERED_BY = tB_M_HENKATEN_DETAILS.REGISTERED_BY,
                DATE_TIME = tB_M_HENKATEN_DETAILS.DATE_TIME,
                BODY_NO = tB_M_HENKATEN_DETAILS.BODY_NO,
                ASSY_NO = tB_M_HENKATEN_DETAILS.ASSY_NO,
                START_VIN_NO = tB_M_HENKATEN_DETAILS.START_VIN_NO,
                SUFFIX = tB_M_HENKATEN_DETAILS.SUFFIX,
                COLOR = tB_M_HENKATEN_DETAILS.COLOR,
                HENKATEN_DESCRIPTION = tB_M_HENKATEN_DETAILS.HENKATEN_DESCRIPTION,
                HENKATEN_CATEGORY = tB_M_HENKATEN_DETAILS.HENKATEN_CATEGORY,
                HENKATEN_CONDITION = tB_M_HENKATEN_DETAILS.HENKATEN_CONDITION,
                HENKATEN_STATUS = tB_M_HENKATEN_DETAILS.HENKATEN_STATUS,
                SELECTION_CRITERIA = tB_M_HENKATEN_DETAILS.SELECTION_CRITERIA,
                PHOTO_PATH = tB_M_HENKATEN_DETAILS.PHOTO_PATH,
                PK_ID_HENKATEN= tB_M_HENKATEN_DETAILS.PK_ID_HENKATEN,
                PK_ID_PROCESS= tB_M_HENKATEN_DETAILS.PK_ID_PROCESS,
                IS_SUBLINE = tB_M_HENKATEN_DETAILS.IS_SUBLINE,
                SUB_ASSEMBLY_PART_NUMBER = tB_M_HENKATEN_DETAILS.SUB_ASSEMBLY_PART_NUMBER,
                Model = tB_M_HENKATEN_DETAILS.Model,
                Brand = tB_M_HENKATEN_DETAILS.Brand
            });
        
        }
        public void SaveSelectedItem(TB_M_PENDING_SELECTED tB_M_PENDING_SELECTED)
        {
            try
            {
                // Fetch the table data to determine the next PK_ID
                var tabledata = _sqlConn.Table<TB_M_PENDING_SELECTED>().ToList();
                decimal nextPKID = tabledata.Count > 0 ? tabledata[tabledata.Count - 1].PK_ID + 1 : 1;

                // Insert into TB_M_PENDING_SELECTED
                tB_M_PENDING_SELECTED.PK_ID = nextPKID;
                _sqlConn.Insert(tB_M_PENDING_SELECTED);

                var criticalPart = _sqlConn.Table<TB_M_CRITICAL_PART>()
                                   .FirstOrDefault(c => c.VIN == tB_M_PENDING_SELECTED.VIN_NO);

                if (criticalPart != null)
                {
                    criticalPart.APPLICABLE_ID = tB_M_PENDING_SELECTED.APPLICABLE_SCHEDULE_ID;
                    _sqlConn.Execute("UPDATE TB_M_CRITICAL_PART SET APPLICABLE_ID = ? WHERE VIN = ?",
                                     criticalPart.APPLICABLE_ID, criticalPart.VIN);
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SavePending_Summary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID);
                throw;
            }
        }



        public void Save_AreaPending(decimal areaId, int Reason)
        {
            var tabledata = _sqlConn.Table<TB_R_VEH_DEFECT_H>().ToList();
            if (tabledata.Count > 0)
            {
                var data = _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 5 && x.PK_ID_AREA == areaId).ToList().FirstOrDefault();
                if (data == null)
                {
                    _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = tabledata[tabledata.Count - 1].PK_ID + 1, PK_ID_AREA = areaId, DECLARATION_TYPE = 5, REASON_PK_ID = Reason });
                }
                //else
                //{
                //    _sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(x => x.PK_ID == data.PK_ID);
                //    _sqlConn.Insert(new TB_R_VEH_DEFECT_H
                //    {
                //        PK_ID = data.PK_ID,
                //        PK_ID_AREA = areaId,
                //        DECLARATION_TYPE = 5,
                //        DEFECT_DESCRIPTION = Reason
                //    });
                //}
            }
            else
            {
                _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = 1, PK_ID_AREA = areaId, DECLARATION_TYPE = 5, REASON_PK_ID = Reason });
            }
        }
        public List<TB_R_VEH_DEFECT_H> GetAll_AreaPending()
        {
            return _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 5).ToList();
        }
        public void Delete_AreaPending_BasedOnAreaId(decimal areaId)
        {
            _sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(x => x.PK_ID_AREA == areaId && x.DECLARATION_TYPE == 5);
        }
        public void DeleteAll_AreaPending()
        {
            _sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(x => x.DECLARATION_TYPE == 5);
        }
        public int GetPending_CheckItems()
        {
            int pendingCheckItemCount = 0;
            var area = GetAll_AreaPending().Select(x => x.PK_ID_AREA);
            var mapping = _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>().Where(x => x.IS_ACTIVE == true).ToList();
            mapping.ToList().ForEach(x => { if (area.Contains(x.PK_ID_AREA)) pendingCheckItemCount++; });
            return pendingCheckItemCount;
        }
        //public int GetPending_BasedOnAreaId(decimal areaId)
        //{
        //    var mapping = _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>().ToList();
        //    mapping.ToList().ForEach(x => { if (area.Contains(x.PK_ID_AREA)) pendingCheckItemCount++; });
        //}
        public void SaveAll_SpecPending(decimal specId, int reasonId)
        {
            var tabledata = _sqlConn.Table<TB_R_VEH_DEFECT_H>().ToList();
            if (tabledata.Count > 0)
            {
                var data = _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 6 && x.PK_ID_SPEC_CHECK_ITEM_MAP == specId).ToList().FirstOrDefault();
                if (data == null)
                {
                    _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = tabledata[tabledata.Count - 1].PK_ID + 1, PK_ID_SPEC_CHECK_ITEM_MAP = specId, DECLARATION_TYPE = 6, REASON_PK_ID = reasonId });
                }
                else
                {
                    _sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(x => x.PK_ID == data.PK_ID);
                    _sqlConn.Insert(new TB_R_VEH_DEFECT_H
                    {
                        PK_ID = data.PK_ID,
                        PK_ID_SPEC_CHECK_ITEM_MAP = specId,
                        DECLARATION_TYPE = 6,
                        REASON_PK_ID = reasonId
                    });
                }
            }
            else
            {
                _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = 1, PK_ID_SPEC_CHECK_ITEM_MAP = specId, DECLARATION_TYPE = 6, REASON_PK_ID = reasonId });
            }
        }
        public List<TB_R_VEH_DEFECT_H> GetAll_SpecPending()
        {
            return _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 6).ToList();
        }
        public void DeleteSpecPending_BasedOnMappingId(decimal mappingId)
        {
            _sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(x => x.DECLARATION_TYPE == 6 && x.PK_ID_SPEC_CHECK_ITEM_MAP == mappingId);
        }
        public void DeleteAll_SpecPending()
        {
            _sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(x => x.DECLARATION_TYPE == 6);
        }
        public void AddWholeArea_Defect(decimal areaId)
        {
            var data = _sqlConn.Table<TB_R_VEH_DEFECT_H>().ToList();
            //var ob = new TB_R_VEH_DEFECT_H { PK_ID_AREA = areaId, PK_ID_CHEKITEM_GR_ABR_CON = 0, DECLARATION_TYPE = 1 };
            //var isAlreadyPresent = _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.PK_ID_AREA == areaId && x.PK_ID_CHEKITEM_GR_ABR_CON == 0).ToList().FirstOrDefault();
            if (data.Count > 0)
            {
                _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = data[data.Count - 1].PK_ID + 1, PK_ID_AREA = areaId, PK_ID_CHEKITEM_GR_ABR_CON = 0, DECLARATION_TYPE = 1 });
            }
            else
            {
                _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = 1, PK_ID_AREA = areaId, PK_ID_CHEKITEM_GR_ABR_CON = 0, DECLARATION_TYPE = 1 });
            }
        }
        // To delete a whole area defect while unselecting
        public void Delete_AreaDefect(decimal areaId)
        {
            _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.PK_ID_AREA == areaId && x.PK_ID_CHEKITEM_GR_ABR_CON == 0 && x.DECLARATION_TYPE == 1).Delete();
        }
        public void Delete_Area_WholeAreaDefect(decimal areaId)
        {
            _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.PK_ID_AREA == areaId).Delete();
        }
        public List<TB_R_VEH_DEFECT_H> GetAll_WholeAreaDefect()
        {
            return _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.PK_ID_CHEKITEM_GR_ABR_CON == 0 && x.DECLARATION_TYPE == 1).ToList();
        }
        public void FromSingleDefect_WholeAreaDefect(decimal areaId)
        {
            _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.PK_ID_AREA == areaId && x.DECLARATION_TYPE == 1).Delete();
            AddWholeArea_Defect(areaId);
        }
        //get App version
        public string Get_AppVersion()
        {
            return _sqlConn.Table<TB_M_MASTER_DATA_SYNC_COUNT>().Select(x => x.VERSION).FirstOrDefault();
        }
        public List<TB_M_REASON_MASTER> Get_Pending_Reasons()
        {
            var userDiv = Convert.ToDecimal(GlobalSettings.Instance.UserDivId);
            return _sqlConn.Table<TB_M_REASON_MASTER>().Where(x => x.IS_ACTIVE == true && x.PK_ID_DIVISION == userDiv).OrderBy(x => x.REASON).ToList();
        }
        public decimal Get_SuffixId_WithCode()
        {
            return _sqlConn.Table<TB_M_SUFFIX_MASTER>().Where(x => x.VEHICLE_SUFFIX_CODE == GlobalSettings.Instance.GlobalVehicleSuffix && x.IS_ACTIVE == true).Select(x => x.PK_ID).FirstOrDefault();
        }
        public int Get_TotalCheckItems()
        {
            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tB_M_CHECK_ITEM_SFX_PR_MAPs = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            if (!string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalKatashikiCode))
            {
                tB_M_CHECK_ITEM_SFX_PR_MAPs = _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>().Where(x => x.IS_ACTIVE == true && x.PK_ID_SUFFIX == SuffixId && x.PK_ID_COLOR == ColorId && x.PK_ID_PROCESS == ProcessId && x.PK_ID_KATASHIKI == katashikiId).ToList();
            }
            else
            {
                tB_M_CHECK_ITEM_SFX_PR_MAPs = _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>().Where(x => x.IS_ACTIVE == true && x.PK_ID_SUFFIX == SuffixId && x.PK_ID_COLOR == ColorId && x.PK_ID_PROCESS == ProcessId).ToList();
            }
            return tB_M_CHECK_ITEM_SFX_PR_MAPs.Count;
        }
        public int Get_PendingCheckItems()
        {
            int pendingCheck = 0;
            var pending = GetAll_AreaPending();
            pending.ForEach(x => { pendingCheck += _sqlConn.Table<TB_M_CHECK_ITEM_SFX_PR_MAP>().Where(y => ProcessId == y.PK_ID_PROCESS && SuffixId == y.PK_ID_SUFFIX && ColorId == y.PK_ID_COLOR && y.PK_ID_AREA == x.PK_ID_AREA && y.IS_ACTIVE == true).ToList().Count; });
            return pendingCheck;
        }
        public TB_M_CRITICAL_PART Get_CriticalPartData()
        {
            var a = _sqlConn.Table<TB_M_CRITICAL_PART>().FirstOrDefault();
            return a;
        }
        public void Save_CriticalPartData(string SubAssyPartNumber = "", string EngNo = "", string VinNo = "", string KeyNo = "", string EngPrefix = "", string CNGId = "", string FuelType = "", string Vinms = "", string Body_No = "", int ApplicableId = 0, int Entry_Count = 0 )
        {
            _sqlConn.DeleteAll<TB_M_CRITICAL_PART>();
            var data = new TB_M_CRITICAL_PART {SUB_ASSY_PART_NUMBER = SubAssyPartNumber, ENG_NO = EngNo, VIN = VinNo, KEY_NO = KeyNo, ENG_PREFIX = EngPrefix, CNG_TANKID = CNGId, FUEL_TYPE = FuelType, VINMS = Vinms, BODY_NO = Body_No, ENTRY_COUNT = Entry_Count, APPLICABLE_ID = ApplicableId};
            _sqlConn.Insert(data);
        }
        public void Update_CriticalPartData_ApplicableId(int ApplicableId)
        {
            _sqlConn.Execute("Update TB_M_CRITICAL_PART set APPLICABLE_ID = ?", ApplicableId);
        }
        public void Clear_CriticalPartData()
        {
            _sqlConn.DeleteAll<TB_M_CRITICAL_PART>();
        }

        public List<TB_M_INSP_CHECKITEM_PHOTOGRID> Fetch_Zones(decimal checkItemID)
        {
            var data = _sqlConn.Table<TB_M_INSP_CHECKITEM_PHOTOGRID>().Where(x => x.PK_ID_CHECKITEM == checkItemID && x.IS_ACTIVE == true).ToList();
            return data;
        }

        public string Fetch_ZoneName(decimal ZoneId)
        {
            var data = _sqlConn.Table<TB_M_ZONE_MASTER>().Where(x => x.PK_ID == ZoneId).FirstOrDefault();
            if (data != null)
                return data.ZONE_NAME;
            else
                return string.Empty;
        }
        public TB_M_CONFIGURATION Get_Configuration(string Plant_Name)

        {
            try
            {
                var config = _sqlConn.Table<TB_M_CONFIGURATION>().Where(x => x.PLANT_NAME.ToUpper() == Plant_Name.ToUpper()).FirstOrDefault();
                return config;

            }
            catch(Exception ex)
            {
                TB_M_CONFIGURATION tB_M_CONFIGURATION = new TB_M_CONFIGURATION();
                App.WriteLog.Log("Get_Configuration: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
                return tB_M_CONFIGURATION;
            }

        }
        public bool ValidateKatashiki(string Katashiki_CD)

        {
            bool IsKatashikiValid =false;
            try
            {
                IsKatashikiValid = _sqlConn.Table<TB_M_KATASHIKI_MASTER>().Any(x => x.KATASHIKI_CD == Katashiki_CD);
                return IsKatashikiValid;

            }
            catch (Exception ex)
            {
                return IsKatashikiValid;
            }

        }
        public bool CheckScheduleSyncStatus(int ApplicableID)

        {
            bool Is_Mobile_Sync_Pending = false;
            try
            {
                Is_Mobile_Sync_Pending = _sqlConn.Table<TB_M_SCHEDULE>()
    .Any(x => string.IsNullOrWhiteSpace(x.MOBILE_SYNCH_STATUS)
              && x.PK_ID == ApplicableID);

                return Is_Mobile_Sync_Pending;

            }
            catch (Exception ex)
            {
                return Is_Mobile_Sync_Pending;
            }

        }
        public void SaveCheckItemImgDefect(General_AssemblyModel defect)
        {
            var areadata = _sqlConn.Table<TB_R_VEH_DEFECT_H>().ToList();
            if (areadata.Count > 0)
            {
                //var data = _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 1 && x.PK_ID_CHEKITEM_GR_ABR_CON == defect.Ab_con_Id && x.PK_ID_AREA == defect.areaId).ToList().FirstOrDefault();
                //if (data == null)
                //{
                _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = areadata[areadata.Count - 1].PK_ID + 1, PK_ID_CHEKITEM_GR_ABR_CON = defect.Ab_con_Id, PK_ID_AREA = defect.areaId, ACTUAL_VALUE = defect.Ab_Con_ActualValue, DEFECT_PROIRITY = defect.DefectPriority, DECLARATION_TYPE = 1, DEFECT_IMAGE_IN_BYTE = defect.DefectImageasByte, IS_CHECKITEM_DEFECT = true, PK_ID_ZONE = defect.ZoneID, CHECKDEFECT_IMAGE_IN_BYTE = defect.CheckItemWholeDefect });
                //}
                //else
                //{
                //    //_sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(x => x.PK_ID == data.PK_ID);
                //    _sqlConn.Insert(new TB_R_VEH_DEFECT_H
                //    {
                //        PK_ID = data.PK_ID,
                //        PK_ID_CHEKITEM_GR_ABR_CON = defect.Ab_con_Id,
                //        PK_ID_AREA = defect.areaId,
                //        ACTUAL_VALUE = defect.Ab_Con_ActualValue,
                //        DEFECT_PROIRITY = defect.DefectPriority,
                //        DECLARATION_TYPE = 1,
                //        DEFECT_IMAGE_IN_BYTE = defect.DefectImageasByte,
                //        IS_CHECKITEM_DEFECT = true
                //    });
                //}
            }
            else
            {
                _sqlConn.Insert(new TB_R_VEH_DEFECT_H { PK_ID = 1, PK_ID_CHEKITEM_GR_ABR_CON = defect.Ab_con_Id, PK_ID_AREA = defect.areaId, ACTUAL_VALUE = defect.Ab_Con_ActualValue, DEFECT_PROIRITY = defect.DefectPriority, DECLARATION_TYPE = 1, DEFECT_IMAGE_IN_BYTE = defect.DefectImageasByte, IS_CHECKITEM_DEFECT = true, PK_ID_ZONE = defect.ZoneID, CHECKDEFECT_IMAGE_IN_BYTE = defect.CheckItemWholeDefect });
            }
        }
        public List<TB_M_REPAIR_STATUS> Get_REPAIR_LIST()
        {
            var data = _sqlConn.Table<TB_M_REPAIR_STATUS>().ToList();
            var ordered = data.OrderBy(x => x.DISPLAY_ORDER).ToList();
            if (data.SequenceEqual(ordered))
                ordered = data.OrderBy(x => x.REPAIR_LIST).ToList();
            return ordered;
        }
        public TB_M_SUB_ASSEMBLY_PART_MASTER Get_SUBASSY_DETAILS(int barcodeLength, decimal lineId, string Katashiki)
        {
            TB_M_SUB_ASSEMBLY_PART_MASTER tB_M_SUB_ASSEMBLY_PART_MASTER = new TB_M_SUB_ASSEMBLY_PART_MASTER();
            try
            {
                var modelId = _sqlConn.Table<TB_M_KATASHIKI_MASTER>().Where(x => x.KATASHIKI_CD == Katashiki && x.IS_ACTIVE == true).FirstOrDefault().PK_ID_MODEL;
                tB_M_SUB_ASSEMBLY_PART_MASTER = _sqlConn.Table<TB_M_SUB_ASSEMBLY_PART_MASTER>()
                               .FirstOrDefault(x => x.QRCODE_LENGTH == barcodeLength && x.PK_ID_LINE == lineId && x.PK_ID_MODEL == modelId && x.IS_ACTIVE == true);
                return tB_M_SUB_ASSEMBLY_PART_MASTER;
            }
            catch(Exception ex)
            {
                return tB_M_SUB_ASSEMBLY_PART_MASTER;
            }
        }

        public void Delete_CheckItemDefects(decimal areaId)
        {
            var data = _sqlConn.Table<TB_R_VEH_DEFECT_H>().Where(x => x.DECLARATION_TYPE == 1 && x.PK_ID_CHEKITEM_GR_ABR_CON != 0 && x.IS_CHECKITEM_DEFECT && x.PK_ID_AREA == areaId).Select(x => x.PK_ID).ToList();
            data.ForEach(x => _sqlConn.Table<TB_R_VEH_DEFECT_H>().Delete(y => y.PK_ID == x));
        }
        public void CloseHenkaten()
        {
            try
            {
                var henkaten = _sqlConn.Table<TB_M_HENKATEN_DETAILS>().FirstOrDefault();
                if (henkaten != null)
                {
                    henkaten.IS_CLOSED = 1;
                    _sqlConn.DeleteAll<TB_M_HENKATEN_DETAILS>();
                    _sqlConn.Insert(henkaten);
                }
            }
            catch(Exception ex)
            {

            }
            
        }
        public TB_R_DEFECT_DETAILS Get_DEFECT_DETAILS()
        {
            return _sqlConn.Table<TB_R_DEFECT_DETAILS>().FirstOrDefault();
        }
        public void SaveDefectDetails(TB_R_DEFECT_DETAILS defectdetails) 
        {

            var DefectDetails= defectdetails;
            var Defectdetails = _sqlConn.Table<TB_R_DEFECT_DETAILS>().ToList();
            if (Defectdetails.Count > 0)
            {
                _sqlConn.DeleteAll<TB_R_DEFECT_DETAILS>();
            }
            _sqlConn.Insert(DefectDetails);
        }
        public void SaveHenkatenAddDetails(TB_R_ADDHENKATEN_DETAILS henkatendetails)
        {
            try
            {
                var HenkatenAddDetails = henkatendetails;
                var previoushenkaten = _sqlConn.Table<TB_R_ADDHENKATEN_DETAILS>().ToList();
                if (previoushenkaten.Count > 0)
                {
                    _sqlConn.DeleteAll<TB_R_ADDHENKATEN_DETAILS>();
                }
                _sqlConn.Insert(HenkatenAddDetails);
            }
            catch(Exception ex)
            {

            }
            
        }
        public void DeleteHenkatenSuffixDetails()
        {
            try
            {
                var list = _sqlConn.Table<TB_R_HENKATEN_SUFFIX_DETAILS>().ToList();
                if(list.Count > 0)
                {
                    _sqlConn.DeleteAll<TB_R_HENKATEN_SUFFIX_DETAILS>();
                }
               

            }
            catch (Exception ex)
            {

            }

        }
        public void DeleteHenkatenColorDetails()
        {
            try
            {
                var list = _sqlConn.Table<TB_R_HENKATEN_COLOR_DETAILS>().ToList();
                if (list.Count > 0)
                {
                    _sqlConn.DeleteAll<TB_R_HENKATEN_COLOR_DETAILS>();
                }


            }
            catch (Exception ex)
            {

            }

        }
        public void SaveHenkatenSuffixDetails(TB_R_HENKATEN_SUFFIX_DETAILS henkatendetails)
        {
            try
            {
                var HenkatenAddDetails = henkatendetails;
                _sqlConn.Insert(HenkatenAddDetails);
            }
            catch (Exception ex)
            {

            }

        }

        public List<HenkatenColorModel> GetColorFromSuffix(List<decimal> suffixIds)
        {
            List<HenkatenColorModel> commonColorList = new List<HenkatenColorModel>();

            try
            {
                // Get all active colors for the selected suffixes
                var allColors = _sqlConn.Table<TB_M_MODEL_COLOR>()
                    .Where(x => x.IS_ACTIVE == true && suffixIds.Contains(x.PK_ID_SUFFIX))
                    .ToList();

                // Get suffix master list (for suffix name mapping)
                var suffixList = _sqlConn.Table<TB_M_SUFFIX_MASTER > ()
                    .Where(x => suffixIds.Contains(x.PK_ID))
                    .ToList();

                // Group by VEHICLE_COLOR_CODE and select those common to all suffixIds
                var groupedColors = allColors
                    .GroupBy(x => x.VEHICLE_COLOR_CODE)
                    .Where(g => g.Select(x => x.PK_ID_SUFFIX).Distinct().Count() == suffixIds.Count)
                    .ToList();

                foreach (var group in groupedColors)
                {
                    foreach (var suffixId in suffixIds)
                    {
                        var match = group.FirstOrDefault(x => x.PK_ID_SUFFIX == suffixId);
                        if (match != null)
                        {
                            var suffixName = suffixList.FirstOrDefault(s => s.PK_ID == suffixId)?.VEHICLE_SUFFIX_CODE ?? "";

                            commonColorList.Add(new HenkatenColorModel
                            {
                                ColorName = match.VEHICLE_COLOR_CODE,
                                ColorId = match.PK_ID,
                                Suffix = suffixName
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Optional: log the error
            }

            return commonColorList;
        }


        public void SaveHenkatenColorDetails(TB_R_HENKATEN_COLOR_DETAILS henkatendetails)
        {
            try
            {
                var HenkatenAddDetails = henkatendetails;
                _sqlConn.Insert(HenkatenAddDetails);
            }
            catch (Exception ex)
            {

            }

        }
        public List<string> GetColorsForSelectedSuffix(decimal suffixId)
        {
            List<string> colorCode = new List<string>();
            try
            {
                colorCode = _sqlConn.Table<TB_M_MODEL_COLOR>().Where(x => x.PK_ID_SUFFIX == suffixId).Select(x => x.VEHICLE_COLOR_CODE) 
                             .ToList(); ;
            }
            catch (Exception ex)
            {

            }
            return colorCode;

        }
        public TB_R_ADDHENKATEN_DETAILS GetAddHenkatenDetails()
        {
            TB_R_ADDHENKATEN_DETAILS tB_R_ADDHENKATEN_DETAILS = new TB_R_ADDHENKATEN_DETAILS();
            try
            {
                tB_R_ADDHENKATEN_DETAILS = _sqlConn.Table<TB_R_ADDHENKATEN_DETAILS>().FirstOrDefault();
            }
            catch (Exception ex)
            {

            }
            return tB_R_ADDHENKATEN_DETAILS;

        }
        public TB_M_PROCESS_MASTER GetProcessDetails(decimal processid)
        {
            TB_M_PROCESS_MASTER tB_M_PROCESS_MASTER = new TB_M_PROCESS_MASTER();
            try
            {
                var process = Convert.ToDecimal(processid);
                tB_M_PROCESS_MASTER = _sqlConn.Table<TB_M_PROCESS_MASTER>().Where(x =>  x.PK_ID == process).FirstOrDefault();
            }
            catch (Exception ex)
            {

            }
            return tB_M_PROCESS_MASTER;

        }
        public List<decimal> GetHenkatenSuffixDetails()
        {
            try
            {
                var table = _sqlConn.Table<TB_R_HENKATEN_SUFFIX_DETAILS>();
                if (table.Any())
                {
                    return table.Select(x => x.PK_ID_SUFFIX).ToList();
                }
            }
            catch (Exception ex)
            {
                // Optionally log the error
            }

            return new List<decimal>();
        }
        public List<decimal> GetHenkatenManualIds()
        {
            try
            {
                return _sqlConn.Table<TB_R_HENKATEN_COLOR_DETAILS>()
                               .Select(x => x.PK_ID_MANUAL_SFX_MAP)
                               .Distinct()
                               .ToList();
            }
            catch (Exception ex)
            {
                return new List<decimal>();
            }
        }

        public List<ManualColorMap> GetHenkatenManualColorMapping()
        {
            try
            {
                return _sqlConn.Table<TB_R_HENKATEN_COLOR_DETAILS>()
                               .Where(x => x.PK_ID_MANUAL_SFX_MAP != 0 && x.PK_ID_COLOR != 0)
                               .Select(x => new ManualColorMap
                               {
                                   manual = x.PK_ID_MANUAL_SFX_MAP,
                                   color = x.PK_ID_COLOR
                               })
                               .Distinct()
                               .ToList();
            }
            catch (Exception ex)
            {
                return new List<ManualColorMap>();
            }
        }


        public List<decimal> GetHenkatenColorDetails()
        {
            List<decimal> colorid = new List<decimal>();
            try
            {
                colorid = _sqlConn.Table<TB_R_HENKATEN_COLOR_DETAILS>()
                                .Select(x => x.PK_ID_COLOR)
                                .ToList();
            }
            catch (Exception ex)
            {

            }
            return colorid;

        }
       
        public List<TB_M_SUFFIX_MASTER> GetSuffixMaster()
        {
            List<TB_M_SUFFIX_MASTER> suffixes = new List<TB_M_SUFFIX_MASTER>();
            try
            {
                suffixes = _sqlConn.Table<TB_M_SUFFIX_MASTER>()
                   .Where(x => x.IS_ACTIVE == true)
                   .ToList();
            }
            catch(Exception ex)
            {

            }
           return suffixes;
        }
        public List<TB_M_SUFFIX_MASTER> GetFilteredSuffix(string query)
        {
            List<TB_M_SUFFIX_MASTER> suffixList = new List<TB_M_SUFFIX_MASTER>();
            try
            {
                var result = _sqlConn.Query<TB_M_SUFFIX_MASTER>(query);
                return result.ToList();
            }
            catch (Exception ex)
            {

            }
            return suffixList;
        }
        public List<TB_M_MODEL_COLOR> GetColorMaster()
        {
            List<TB_M_MODEL_COLOR> colorlist = new List<TB_M_MODEL_COLOR>();
            try
            {
                colorlist = _sqlConn.Table<TB_M_MODEL_COLOR>()
                   .Where(x => x.IS_ACTIVE == true)
                   .ToList();
            }
            catch (Exception ex)
            {

            }
            return colorlist;
        }
        public List<TB_M_MODEL_COLOR> GetColorCodeFromSuffix(List<decimal> suffixIds)
        {
            List<TB_M_MODEL_COLOR> colorCodes = new List<TB_M_MODEL_COLOR>();

            try
            {
                colorCodes = _sqlConn.Table<TB_M_MODEL_COLOR>()
                    .Where(x => x.IS_ACTIVE == true && suffixIds.Contains(x.PK_ID_SUFFIX))
                    .ToList();
            }
            catch (Exception ex)
            {
                // Log or handle exception
            }

            return colorCodes;
        }
        public int GetManualIdBySuffixAndCode(decimal suffixId, string manualCode)
        {
            try
            {
                string query = @"SELECT PK_ID 
                         FROM TB_M_MANUAL_SFX_MAP 
                         WHERE IS_ACTIVE = 1 
                         AND PK_ID_SUFFIX = ? 
                         AND VEHICLE_MANUAL_CODE = ? 
                         LIMIT 1";

                var result = _sqlConn.ExecuteScalar<int?>(query, suffixId, manualCode);

                return result ?? 0;
            }
            catch (SQLiteException ex)
            {
                Console.WriteLine($"SQLite Error: {ex.Message}");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return 0;
            }
        }

        public List<decimal> GetColorIdFromSuffix(List<decimal> suffixIds)
        {
            List<decimal> colorIds = new List<decimal>();

            try
            {
                colorIds = _sqlConn.Table<TB_M_MODEL_COLOR>()
                    .Where(x => x.IS_ACTIVE == true && suffixIds.Contains(x.PK_ID_SUFFIX))
                    .Select(x => x.PK_ID)
                    .Distinct()
                    .ToList();
            }
            catch (Exception ex)
            {
                // Log or handle exception
            }

            return colorIds;
        }




        public int GetIDForRespectiveType(string tableName, string respectiveType, string columnName)
        {
            int PK_ID = 0;
            try
            {
                var query = $"SELECT PK_ID FROM {tableName} WHERE {columnName} = ?";
                var result = _sqlConn.Query<RespectiveTypeResult>(query, respectiveType).FirstOrDefault();

                if (result != null)
                {
                    return result.PK_ID;
                }

            }
            catch (SQLiteException ex)
            {
                // Handle SQLite-specific exceptions
                Console.WriteLine($"SQLite Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Handle general exceptions
                Console.WriteLine($"Error: {ex.Message}");
            }

            return PK_ID;
        }
        public bool FilterTypeNamesFromSuffix(string tableName, string respectiveType, string columnName, string suffixColumnName, int modelId)
        {
            bool IsItemValid = false;
            try
            {
                var query = $"SELECT PK_ID FROM {tableName} WHERE {columnName} = ?";
                var result = _sqlConn.Query<RespectiveTypeResult>(query, respectiveType).FirstOrDefault();

                if (result != null)
                {
                    var suffixCheckQuery = $@"
        SELECT COUNT(*) 
        FROM TB_M_SUFFIX_MASTER 
        WHERE PK_ID_MODEL = {modelId} 
        AND {suffixColumnName} = {result.PK_ID}";

                    // Log the query to debug issues.
                    Console.WriteLine($"Executing Query: {suffixCheckQuery}");

                    var countResults = _sqlConn.ExecuteScalar<int>(suffixCheckQuery);

                    if (countResults > 0)
                    {
                        IsItemValid = true;
                    }
                }
                

            }
            catch (SQLiteException ex)
            {
                // Handle SQLite-specific exceptions
                Console.WriteLine($"SQLite Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Handle general exceptions
                Console.WriteLine($"Error: {ex.Message}");
            }

            return IsItemValid;
        }
        public class RespectiveTypeResult
        {
            public int PK_ID { get; set; }
        }
        public List<string> GetRespectiveList(string typeMaster)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(typeMaster))
            {
                throw new ArgumentException("The typeMaster parameter cannot be null or empty.", nameof(typeMaster));
            }
            try
            {
                // Step 1: Retrieve the table name using SQLite.Net syntax
                var typeMasterData = _sqlConn.Table<TB_M_TYPEMASTER>()
                    .FirstOrDefault(x => x.TYPEOFTYPEMASTER == typeMaster && x.Is_Active);
                if (typeMasterData == null)
                {
                    throw new InvalidOperationException($"No active table found for typeMaster: {typeMaster}");
                }
                string tableName = typeMasterData.TABLENAME;
                // Step 2: Get column name
                string columnName = GetColumnNameForTable(tableName);
                if (string.IsNullOrEmpty(columnName))
                {
                    throw new InvalidOperationException($"No column ending with '_NAME' found for table: {tableName}");
                }
                // Step 3: Execute raw query for the dynamic table
                var query = $"SELECT {columnName} FROM {tableName} WHERE IS_ACTIVE = 1";
                var results = new List<string>();
                results = _sqlConn.Query<DynamicResult>($"SELECT {columnName} as Value FROM {tableName} WHERE IS_ACTIVE = 1")
                                .Select(r => r.Value)
                                .Where(v => !string.IsNullOrEmpty(v))
                                .ToList();
                return results;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Error retrieving data for typeMaster '{typeMaster}': {ex.Message}",
                    ex);
            }
        }
        public string GetColumnNameForTable(string tableName)
        {
            try
            {
                // Query to get column info using SQLite syntax
                var query = $"PRAGMA table_info({tableName})";
                var columns = _sqlConn.Query<TableInfo>(query);
                // Find the column ending with _NAME
                var columnName = columns
                    .Where(c => c.name.EndsWith("_NAME", StringComparison.OrdinalIgnoreCase))
                    .Select(c => c.name)
                    .FirstOrDefault();
                return columnName;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Error retrieving column information for table '{tableName}': {ex.Message}",
                    ex);
            }
        }
        // Helper class for table info
        private class TableInfo
        {
            [Column("name")]
            public string name { get; set; }
        }
        // Helper class for dynamic results
        private class NameValueResult
        {
            private Dictionary<string, object> _data = new Dictionary<string, object>();
            public string GetValueByColumnName(string columnName)
            {
                if (_data.TryGetValue(columnName, out var value))
                {
                    return value?.ToString();
                }
                return null;
            }
            public void SetValue(string key, object value)
            {
                _data[key] = value;
            }
        }
        // Optional: Add method to validate if table exists
        private bool TableExists(string tableName)
        {
            var query = "SELECT name FROM sqlite_master WHERE type='table' AND name=?";
            var result = _sqlConn.ExecuteScalar<string>(query, tableName);
            return !string.IsNullOrEmpty(result);
        }

        public void DropIndexes()
        {
            try
            {
                string[] dropQueries =
                {
                "DROP INDEX IF EXISTS IX_SPEC_CONDITION_CheckItemActiveSeq;",
                "DROP INDEX IF EXISTS IX_ChecklistMapping_ProcessSuffixColorManualKatashiki;",
                "DROP INDEX IF EXISTS IDX_TB_M_INSP_CHECKITEM;",
                "DROP INDEX IF EXISTS IDX_TBM_CHECKITEM_SFX_PR_MAP;",
                "CREATE INDEX IF NOT EXISTS IDX_TBM_CHECKITEM_PKID ON TB_M_CHECK_ITEM_SFX_PR_MAP (PK_ID);",
                "CREATE INDEX IF NOT EXISTS IDX_TBM_SPECITEM_PKID ON TB_M_SPEC_CHECKLIST_MAPPING(PK_ID);"
                };

                foreach (var query in dropQueries)
                {
                    var cmd = _sqlConn.CreateCommand(query);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DropIndexes", ex.ToString(), GlobalSettings.Instance.GlobalUserID);
            }
        }


        public void CreateIndexes()
        {
            try
            {
                string[] createQueries =
                {
                    @"CREATE INDEX IF NOT EXISTS 'IDX_TBM_CHECKITEM_SFX_PR_MAP' ON 'TB_M_CHECK_ITEM_SFX_PR_MAP' (
                        'PK_ID_PROCESS','PK_ID_MODEL','PK_ID_KATASHIKI','PK_ID_SUFFIX','PK_ID_COLOR',
                        'PK_ID_AREA','AREA_SEQUENCE','PK_ID_INSP_CHECK_ITEM','INSP_CHECK_ITEM_SEQUENCE',
                        'IS_ACTIVE','PK_ID_MANUAL','PK_ID_DIVISION','PK_ID_PLANT',
                        'START_SCHEDULE_PK_ID','END_SCHEDULE_PK_ID','MODIFIED_DESCRIPTION');",

                    @"CREATE INDEX IF NOT EXISTS 'IDX_TB_M_INSP_CHECKITEM' ON 'TB_M_INSP_CHECKITEM' (
                        'PK_ID_VEHICLE_AREA','PK_ID_DEFECT_PRIORITY','VEHICLE_INSPECTION_CHECK_ITEM',
                        'PHOTO_PATH','IS_ACTIVE','IS_PHOTOGRID','PK_ID_DEPARTMENT','PK_ID_DIVISION','PK_ID_PLANT');",

                    @"CREATE INDEX IF NOT EXISTS IX_ChecklistMapping_ProcessSuffixColorManualKatashiki
                      ON TB_M_SPEC_CHECKLIST_MAPPING (
                        PK_ID_PROCESS,PK_ID_SUFFIX,PK_ID_COLOR,PK_ID_MANUAL,
                        PK_ID_KATASHIKI,START_SCHEDULE_PK_ID,END_SCHEDULE_PK_ID,SPEC_CHECK_ITEM_SEQUENCE);",

                    @"CREATE INDEX IF NOT EXISTS IX_SPEC_CONDITION_CheckItemActiveSeq
                      ON TB_M_SPEC_CONDITION (PK_ID_SPEC_CHECKITEM, IS_ACTIVE, DISPLAY_SEQUENCE);"
                };

                foreach (var query in createQueries)
                {
                    var cmd = _sqlConn.CreateCommand(query);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("CreateIndexes", ex.ToString(), GlobalSettings.Instance.GlobalUserID);
            }
        }



    }
    public class AreaPageResponse
    {
        public decimal AreaId { get; set; }
        public string AreaName { get; set; }
        public string AreaPhotoPath { get; set; }
        public string PrImagePath { get; set; }
    }

}
