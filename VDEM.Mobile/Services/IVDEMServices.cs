using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Models;
using VDEM.Lib.Interface.Authentication;
using VDEM.Lib.Interface.ProcessInspectionSummary;
using VDEM.Lib.Interface.MasterData;
using VDEM.Lib.Interface.VehicleTransaction;
using VDEM.Lib.Interface.DefectDetails;
using VDEM.Lib.Interface.VehicleInspection;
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
    public interface IVDEMServices
    {
        Task<UserAuthenticationOP> PostLogin(UserAuthenticationIP credentials);

        Task<ChangeUserPasswordOP> PostPassChange(ChangeUserPasswordIP credentials);

        Task<GetDailyProcessInspectionSummaryOP> PostVehicleInspectionSummary(GetDailyProcessInspectionSummaryIP credentials);
        Task<PostAddedDefectDetailsOP> PostDefect(PostAddedDefectDetailsIP addDefect);

        Task<GetMasterDataOP> PostMasterData(GetMasterDataIP getMasterData);
        Task<GetVehicleSummaryOP> TotalVehicleSummary(GetVehicleSummaryIP credentials);
        Task<GetVehiclePendingSummaryOP> TotalVehiclePendingSummary(GetVehiclePendingSummaryIP credentials);


        Task<PostDefectDetailsOP> PostRepairDefect(PostDefectDetailsIP addDefect);

        Task<GetSourceImagesOP> PostSourceImage(GetSourceImagesIP getSourceImages);

        Task<PostVehicleTransactionDetailsOP> PostVehicleTransactionDetails(PostVehicleTransactionDetailsIP postVehicleDetails);

        Task<PostAreaInspectionDetailsOP> PostAreaInspecDefect(PostAreaInspectionDetailsIP areaInspecDefect);
        Task<PostSpecInspectionDetailsOP> PostSpecInspecDefect(PostSpecInspectionDetailsIP areaInspecDefect);
        /// <summary>
        /// Merged Inspection API
        /// </summary>
        /// <param name="areaInspecDefect"></param>
        /// <returns></returns>
        Task<PostInspectionDefectsDetailsOP> PostInspectionDefects(PostInspectionDefectsDetailsIP InspecDefects);
        Task<GetTransactionWebDetailOP> GetExportVehicleInfo(GetTransactionWebDetailIP credentials);
        Task<GetDefectSummaryOP> GetDefectSummary(GetDefectSummaryIP defectSummaryIP);
        Task<GetShopDefectCountOP> GetShopDefectCount(GetShopDefectCountIP shopDefectCountIP);
        Task<GetPendingProcessCountOP> GetPendingProcessCount(GetPendingProcessCountIP pendingProcessCountIP);
        Task<GetPendingSummaryDetailOP> GetPendingSummaryDetail(GetPendingSummaryDetailIP pendingProcessCountIP);
        Task<GetHenkatenCheckitemOP> GetHenkatenCheckitem(GetHenkatenCheckitemIP henkatenCheckitemIP);
        Task<PostDefectDetailsInlineRepairOP> PostDefectDetailQG(PostDefectDetailsInlineRepairIP DefectDetails);
        Task<GetHenkatenDetailsOP> GetHenkatenDetails(GetHenkatenDetailsIP DefectDetails);
        Task<GetHenkatenActionDetailsOP> GetHenkatenActionDetail(GetHenkatenActionDetailsIP DefectDetails);
        Task<GetHenkatenVehicleDetailsOP> GetHenkatenVehicleDetail(GetHenkatenVehicleDetailsIP DefectDetails);
        Task<PostPendingDetailOP> PostPendingDetail(PostPendingDetailIP pendingDetailIP);
        Task<DeviceTokenOp> UpdateDeviceToken(DeviceTokenIP DefectDetails);
        Task<GetInlineDefectOP> GetInlineDefect(GetInlineDefectIP defect);
        Task<GetInspMissVehicleDetailsOP> GetInspMissVehicleDetails(GetInspMissVehicleDetailsIP inspMissVehicleDetailsIP);
      
        Task<GetProcessListOP> GetHenkatenProcessDetails(GetProcessListIP getProcessListIP);
        Task<MapOpenHenkatenDetailsOP> DeclareHenkatenAsNoChange(MapOpenHenkatenDetailsIP declareNoHenkatenIP);

        Task<GetHenkathenListOP> GetHenkathenList(GetHenkathenListIP getHenkathenListIP);
        Task<AddHenkatenOP> InsertHenkatenDetails (AddHenkatenIP addHenkatenIP);
        Task<ConfirmStartVehicleOP> ValidateStartVehicle(ConfirmStartVehicleIP confirmStartVehicleIP);
        Task<GetHenkathenAppliedCriteriasOP> GetHenkathenAppliedCriterias(GetHenkathenAppliedCriteriasIP getHenkathenAppliedCriteriasIP);
        Task<GetUpdateDetailsOP> GetHenkatenUpdateDetails(GetUpdateDetailsIP updateDetails);
        Task<PutHenkatenUpdateDetailsOP> PutHenkatenUpdateDetails(PutHenkatenUpdateDetailsIP HenkatenUpdateDetails);
        Task<PutHenkathenAddVehicleOP> PutHenkathenAddVehicle(PutHenkathenAddVehicleIP HenkathenAddVehicle);
        Task<ValidateSubAssyMarriageOP> ValidateSubAssyMarriage(ValidateSubAssyMarriageIP HenkathenAddVehicle);
    }
}
