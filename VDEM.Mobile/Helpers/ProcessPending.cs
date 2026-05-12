using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.Interface.ProcessPending;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.ViewModels;

namespace VDEM.Mobile.Helpers
{
    public class ProcessPending : ViewModelBase
    {
        #region Properties
        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }
        #endregion
        public ProcessPending(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
        }
        public async Task PendingAction()
        {
            PostPendingDetailOP postPendingDetailOP = new PostPendingDetailOP();
            try
            {
                var pendingDetailIP = new PostPendingDetailIP
                {
                    processID = Convert.ToInt32(App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId)?.PK_ID),
                    isSubAssy = GlobalSettings.Instance.IsSubAssyLine,
                    vehicleVIN = GlobalSettings.Instance.IsSubAssyLine
                                ? GlobalSettings.Instance.GlobalSubAssyPart
                                : GlobalSettings.Instance.GlobalVehicleVIN
                };
                postPendingDetailOP = await _vDEMServices.PostPendingDetail(pendingDetailIP);
                if (postPendingDetailOP == null)
                {
                    await _pageDialogService.DisplayAlertAsync("Alert", StringResource.NetworkIssue, "OK");

                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("PendingAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);

            }
        }
    }

}

