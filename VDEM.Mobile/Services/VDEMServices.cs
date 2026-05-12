using System;
using VDEM.Lib.Interface;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Models;
using VDEM.Mobile.Services.Base;
using VDEM.Lib.Interface.Authentication;
using VDEM.Lib.Interface.MasterData;
using VDEM.Lib.Interface.VehicleTransaction;
using VDEM.Lib.Interface.DefectDetails;
using VDEM.Lib.Interface.VehicleInspection;
using VDEM.Lib.Interface.ProcessInspectionSummary;
using VDEM.Lib.Interface.TransactionWeb;
using VDEM.Lib.Interface.RepairDefectDetails;
using VDEM.Lib.Interface.VehicleSummary;
using VDEM.Lib.Interface.DefectSummary;
using VDEM.Lib.Interface.ShopDefectCount;
using VDEM.Lib.Interface.DefectDetailsInlineRepair;
using VDEM.Lib.Interface.Notification;
using VDEM.Lib.Interface.ProcessDefectCount;
using VDEM.Lib.Interface.PendingSummaryDetail;
using VDEM.Lib.Interface.HenkatenDetails;
using VDEM.Lib.Interface.HenkathenList;
using VDEM.Lib.Interface.HenkatenManagement;
using VDEM.Lib.Interface.HenkatenUpdateDetails;
using VDEM.Lib.Interface.HenkatenCheckitem;
using VDEM.Lib.Interface.ProcessPending;
using VDEM.Lib.Interface.InlineDefect;

namespace VDEM.Mobile.Services
{
    public class VDEMServices : IVDEMServices
    {
        /// <summary>
        /// The request provider
        /// </summary>
        private readonly IRequestProvider _requestProvider;
        public VDEMServices(IRequestProvider requestProvider)
        {
            _requestProvider = requestProvider;
        }

        public async Task<GetDailyProcessInspectionSummaryOP> PostVehicleInspectionSummary(GetDailyProcessInspectionSummaryIP credentials)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "ProcessInspectionSummary/GetDailyProcessInspectionSummary"
            };
            GetDailyProcessInspectionSummaryOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetDailyProcessInspectionSummaryIP, GetDailyProcessInspectionSummaryOP>(uri, credentials);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("PostVehicleInspectionSummary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }

        public async Task<UserAuthenticationOP> PostLogin(UserAuthenticationIP credentials)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "Authentication/UserAuthentication"
            };
            UserAuthenticationOP result = null;
            //LoginResponse result = new LoginResponse { Token="", UserId=1, FirstName="Chethan", LastName="A"};

            var uri = builder.ToString();
            try
            {
                result = await _requestProvider.PostAsync<UserAuthenticationIP, UserAuthenticationOP>(uri, credentials);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("PostLogin: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }

        public async Task<ChangeUserPasswordOP> PostPassChange(ChangeUserPasswordIP credentials)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "Authentication/ChangeUserPassword"
            };
            ChangeUserPasswordOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<ChangeUserPasswordIP, ChangeUserPasswordOP>(uri, credentials);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("PostPassChange: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<PostAddedDefectDetailsOP> PostDefect(PostAddedDefectDetailsIP addDefect)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "Defect/PostAddedDefectDetails"
            };
            PostAddedDefectDetailsOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<PostAddedDefectDetailsIP, PostAddedDefectDetailsOP>(uri, addDefect);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("PostDefect: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }

        public async Task<GetMasterDataOP> PostMasterData(GetMasterDataIP getMasterData)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "MasterData/GetMasterData"
            };
            GetMasterDataOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetMasterDataIP, GetMasterDataOP>(uri, getMasterData);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("PostMasterData: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }

        public async Task<GetInlineDefectOP> GetInlineDefect(GetInlineDefectIP defect)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "InlineDefect/GetInlineDefect"
            };
            GetInlineDefectOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetInlineDefectIP, GetInlineDefectOP>(uri, defect);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("GetShopDefectCount: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<PostDefectDetailsOP> PostRepairDefect(PostDefectDetailsIP addDefect)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "RepairDefect/PostRepairDefectDetails"
            };
            PostDefectDetailsOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<PostDefectDetailsIP, PostDefectDetailsOP>(uri, addDefect);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("PostRepairDefect: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<GetSourceImagesOP> PostSourceImage(GetSourceImagesIP getSourceImages)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "MasterData/GetSourceImages"
            };
            GetSourceImagesOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetSourceImagesIP, GetSourceImagesOP>(uri, getSourceImages);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("PostSourceImage: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }

        public async Task<PostVehicleTransactionDetailsOP> PostVehicleTransactionDetails(PostVehicleTransactionDetailsIP postVehicleDetails)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "VehicleScanProcess/PostVehicleTransactionDetails"
            };
            PostVehicleTransactionDetailsOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<PostVehicleTransactionDetailsIP, PostVehicleTransactionDetailsOP>(uri, postVehicleDetails);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("PostVehicleTransactionDetails: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }

        public async Task<GetVehicleSummaryOP> TotalVehicleSummary(GetVehicleSummaryIP credentials)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "TotalVehicleInspectionSummary/GetVehicleInspectionSummary"
            };
            GetVehicleSummaryOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetVehicleSummaryIP, GetVehicleSummaryOP>(uri, credentials);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("TotalVehicleSummary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }

        public async Task<GetVehiclePendingSummaryOP> TotalVehiclePendingSummary(GetVehiclePendingSummaryIP credentials)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "TotalVehicleInspectionSummary/GetVehiclePendingInspectionSummary"
            };
            GetVehiclePendingSummaryOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetVehiclePendingSummaryIP, GetVehiclePendingSummaryOP>(uri, credentials);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("TotalVehiclePendingSummary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<PostAreaInspectionDetailsOP> PostAreaInspecDefect(PostAreaInspectionDetailsIP areaInspecDefect)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "VehicleInspection/PostAreaInspectionDetails"
            };
            PostAreaInspectionDetailsOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<PostAreaInspectionDetailsIP, PostAreaInspectionDetailsOP>(uri, areaInspecDefect);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("PostAreaInspecDefect: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<PostSpecInspectionDetailsOP> PostSpecInspecDefect(PostSpecInspectionDetailsIP areaInspecDefect)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "VehicleInspection/PostSpecInspectionDetails"
            };
            PostSpecInspectionDetailsOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<PostSpecInspectionDetailsIP, PostSpecInspectionDetailsOP>(uri, areaInspecDefect);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("PostSpecInspecDefect: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<PostInspectionDefectsDetailsOP> PostInspectionDefects(PostInspectionDefectsDetailsIP InspecDefects)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "VehicleInspection/PostInspectionDefectsDetails"
            };
            PostInspectionDefectsDetailsOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<PostInspectionDefectsDetailsIP, PostInspectionDefectsDetailsOP>(uri, InspecDefects);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("PostInspectionDefects: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<GetTransactionWebDetailOP> GetExportVehicleInfo(GetTransactionWebDetailIP credentials)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "TransactionWeb/GetVehicleExportValidation"
            };
            GetTransactionWebDetailOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetTransactionWebDetailIP, GetTransactionWebDetailOP>(uri, credentials);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("GetExportVehicleInfo: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<GetDefectSummaryOP> GetDefectSummary(GetDefectSummaryIP credentials)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "Defect/GetDefectSummary"
            };
            GetDefectSummaryOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetDefectSummaryIP, GetDefectSummaryOP>(uri, credentials);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("GetDefectSummary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<GetShopDefectCountOP> GetShopDefectCount(GetShopDefectCountIP credentials)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "Defect/GetShopDefectCount"
            };
            GetShopDefectCountOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetShopDefectCountIP, GetShopDefectCountOP>(uri, credentials);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("GetShopDefectCount: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }

        public async Task<GetPendingProcessCountOP> GetPendingProcessCount(GetPendingProcessCountIP credentials)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "Defect/GetProcessPendingCount"
            };
            GetPendingProcessCountOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetPendingProcessCountIP, GetPendingProcessCountOP>(uri, credentials);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("GetShopDefectCount: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<GetPendingSummaryDetailOP> GetPendingSummaryDetail(GetPendingSummaryDetailIP credentials)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "Defect/GetPendingSummaryDetail"
            };
            GetPendingSummaryDetailOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetPendingSummaryDetailIP, GetPendingSummaryDetailOP>(uri, credentials);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("GetShopDefectCount: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<GetHenkatenCheckitemOP> GetHenkatenCheckitem(GetHenkatenCheckitemIP henkatenCheckitemIP)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "HenkatenCheckitem/GetHenkathenCheckitem"
            };
            GetHenkatenCheckitemOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetHenkatenCheckitemIP, GetHenkatenCheckitemOP>(uri, henkatenCheckitemIP);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("GetShopDefectCount: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<PostDefectDetailsInlineRepairOP> PostDefectDetailQG(PostDefectDetailsInlineRepairIP DefectDetails)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "DefectDetailsInlineRepair/PostDefectDetailQG"
            };
            PostDefectDetailsInlineRepairOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<PostDefectDetailsInlineRepairIP, PostDefectDetailsInlineRepairOP>(uri, DefectDetails);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DefectDetails InlineRepair: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<GetHenkatenDetailsOP> GetHenkatenDetails(GetHenkatenDetailsIP DefectDetails)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "HenkatenDetails/GetHenkatenDetails"
            };
            GetHenkatenDetailsOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetHenkatenDetailsIP, GetHenkatenDetailsOP>(uri, DefectDetails);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DefectDetails InlineRepair: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<GetHenkatenActionDetailsOP> GetHenkatenActionDetail(GetHenkatenActionDetailsIP DefectDetails)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "HenkatenDetails/GetHenkatenActionDetails"
            };
            GetHenkatenActionDetailsOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetHenkatenActionDetailsIP, GetHenkatenActionDetailsOP>(uri, DefectDetails);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DefectDetails InlineRepair: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<GetHenkatenVehicleDetailsOP> GetHenkatenVehicleDetail(GetHenkatenVehicleDetailsIP DefectDetails)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "HenkatenDetails/GetHenkatenVehicleDetails"
            };
            GetHenkatenVehicleDetailsOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetHenkatenVehicleDetailsIP, GetHenkatenVehicleDetailsOP>(uri, DefectDetails);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DefectDetails InlineRepair: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<PostPendingDetailOP> PostPendingDetail(PostPendingDetailIP pendingDetailIP)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "ProcessPending/PostPendingDetail"
            };
            PostPendingDetailOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<PostPendingDetailIP, PostPendingDetailOP>(uri, pendingDetailIP);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("PostPendingDetail: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<DeviceTokenOp> UpdateDeviceToken(DeviceTokenIP deviceToken)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "Notification/UpdateDeviceToken"
            };
            DeviceTokenOp result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<DeviceTokenIP, DeviceTokenOp>(uri, deviceToken);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("UpdateDeviceToken: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<GetInspMissVehicleDetailsOP> GetInspMissVehicleDetails(GetInspMissVehicleDetailsIP inspMissVehicleDetailsIP)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "VehicleScanProcess/GetInspMissVehicleDetails"
            };
            GetInspMissVehicleDetailsOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetInspMissVehicleDetailsIP, GetInspMissVehicleDetailsOP>(uri, inspMissVehicleDetailsIP);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("GetInspMissVehicleDetails: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
  
        public async Task<GetHenkathenListOP> GetHenkathenList(GetHenkathenListIP getHenkathenListIP)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "HenkatenList/GetHenkatenList"
            };
            GetHenkathenListOP result = null;
            var uri = builder.ToString();
            try
            {
                result = await _requestProvider.PostAsync<GetHenkathenListIP, GetHenkathenListOP>(uri, getHenkathenListIP);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("GetHenkathenList: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);

            }
            return result;
        }
        public async Task<GetProcessListOP> GetHenkatenProcessDetails(GetProcessListIP getProcessListIP)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "HenkatenManagement/GetProcessList"
            };
            GetProcessListOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetProcessListIP, GetProcessListOP>(uri, getProcessListIP);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("GetHenkatenProcessDetails: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<MapOpenHenkatenDetailsOP> DeclareHenkatenAsNoChange(MapOpenHenkatenDetailsIP getProcessListIP)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "HenkatenManagement/MapOpenHenkatenDetails"
            };
            MapOpenHenkatenDetailsOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<MapOpenHenkatenDetailsIP, MapOpenHenkatenDetailsOP>(uri, getProcessListIP);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DeclareHenkatenAsNoChange: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<AddHenkatenOP> InsertHenkatenDetails(AddHenkatenIP addHenkatenIP)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "HenkatenManagement/InsertHenkatenDetails"
            };
            AddHenkatenOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<AddHenkatenIP, AddHenkatenOP>(uri, addHenkatenIP);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DeclareHenkatenAsNoChange: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<ConfirmStartVehicleOP> ValidateStartVehicle(ConfirmStartVehicleIP confirmStartVehicleIP)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "HenkatenManagement/ConfirmStartVehicle"
            };
            ConfirmStartVehicleOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<ConfirmStartVehicleIP, ConfirmStartVehicleOP>(uri, confirmStartVehicleIP);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("ValidateStartVehicle: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }

        public async Task<GetHenkathenAppliedCriteriasOP> GetHenkathenAppliedCriterias(GetHenkathenAppliedCriteriasIP getHenkathenAppliedCriteriasIP)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "HenkatenUpdateDetail/GetHenkathenAppliedCriterias"
            };
            GetHenkathenAppliedCriteriasOP result = null;
            var uri = builder.ToString();
            try
            {
                result = await _requestProvider.PostAsync<GetHenkathenAppliedCriteriasIP, GetHenkathenAppliedCriteriasOP>(uri, getHenkathenAppliedCriteriasIP);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("GetHenkathenAppliedCriterias: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }

        public async Task<GetUpdateDetailsOP> GetHenkatenUpdateDetails(GetUpdateDetailsIP UpdateDetails)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "HenkatenUpdateDetail/GetHenkatenUpdateDetails"
            };
            GetUpdateDetailsOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<GetUpdateDetailsIP, GetUpdateDetailsOP>(uri, UpdateDetails);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DefectDetails InlineRepair: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }

        public async Task<PutHenkatenUpdateDetailsOP> PutHenkatenUpdateDetails(PutHenkatenUpdateDetailsIP HenkatenUpdateDetails)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "HenkatenUpdateDetail/PutHenkatenUpdateDetails"
            };
            PutHenkatenUpdateDetailsOP result = null;
            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<PutHenkatenUpdateDetailsIP, PutHenkatenUpdateDetailsOP>(uri, HenkatenUpdateDetails);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("PutHenkatenUpdateDetails : " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }

        public async Task<PutHenkathenAddVehicleOP> PutHenkathenAddVehicle(PutHenkathenAddVehicleIP HenkathenAddVehicle)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "HenkatenUpdateDetail/PutHenkathenAddVehicle"
            };
            PutHenkathenAddVehicleOP result = null;
            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<PutHenkathenAddVehicleIP, PutHenkathenAddVehicleOP>(uri, HenkathenAddVehicle);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("PutHenkathenAddVehicle : " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
        public async Task<ValidateSubAssyMarriageOP> ValidateSubAssyMarriage(ValidateSubAssyMarriageIP validateSubAssyMarriageIP)
        {
            var builder = new UriBuilder(GlobalSettings.Instance.BaseEndpoint)
            {
                Path = "VehicleInspection/ValidateSubAssyMarriage"
            };
            ValidateSubAssyMarriageOP result = null;

            var uri = builder.ToString();

            try
            {
                result = await _requestProvider.PostAsync<ValidateSubAssyMarriageIP, ValidateSubAssyMarriageOP>(uri, validateSubAssyMarriageIP);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("ValidateSubAssyMarriage: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            return result;
        }
    }
}
