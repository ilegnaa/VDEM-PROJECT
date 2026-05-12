using Prism.AppModel;
using Prism.Commands;
using Prism.Common;
using Prism.Navigation;
using Prism.Services;
using Rg.Plugins.Popup.Services;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Mobile.Helpers;
using VDEM.Mobile.Services;
using VDEM.Mobile.Services.Base;
using VDEM.Mobile.Views.Popup;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace VDEM.Mobile.ViewModels
{
    public class AddDefectViewModel : ViewModelBase
    {
        #region Properties
        public IPageDialogService _pageDialogService { get; set; }
        private ImageSource _capturedImage;
        public ImageSource CapturedImage
        {
            get { return _capturedImage; }
            set { SetProperty(ref _capturedImage, value); }
        }
        private string _capturedImagePath;
        public string CapturedImagePath
        {
            get { return _capturedImagePath; }
            set { SetProperty(ref _capturedImagePath, value); }
        }
        private SKBitmap _bitmapImage;
        public SKBitmap BitmapImage
        {
            get { return _bitmapImage; }
            set { SetProperty(ref _bitmapImage, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }

        public bool SingleDefect { get; private set; }

        private string _flashButtonIcon;
        public string FlashButtonIcon
        {
            get { return _flashButtonIcon; }
            set { SetProperty(ref _flashButtonIcon, value); }
        }
        private Xamarin.CommunityToolkit.UI.Views.CameraFlashMode _flashMode;
        public Xamarin.CommunityToolkit.UI.Views.CameraFlashMode FlashMode
        {
            get { return _flashMode; }
            set { SetProperty(ref _flashMode, value); }
        }
        #endregion
        #region Commands
        public Command ClickCommand { get; set; }
        public Command ImageOkCommand { get; set; }
        public Command<SKCanvas> PaintSurfaceCommand { get; set; }
        public ICommand HomeCommand { get; set; }
        public Command FlashButtonCommand { get; set; }

        #endregion
        /// <summary>
        /// Initializes a new instance of the <see cref="AddDefectViewModel"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        /// <param name="pageDialogService">The page dialog service.</param>
        public AddDefectViewModel(INavigationService navigationService, IPageDialogService pageDialogService) : base(navigationService)
        {
            try
            {
                _pageDialogService = pageDialogService;
                CanExecute = true;
                FlashButtonIcon = "Flash_off.png";

                FlashButtonCommand = new Command(FlashButtonAction);
                HomeCommand = new DelegateCommand(async () => await HomeCommandAction()).ObservesCanExecute(() => CanExecute);
            }
            catch(Exception ex)
            {
                App.WriteLog.Log("Add DefectVM Constructor: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        public async void FlashButtonAction()
        {
            try
            {
                if(FlashButtonIcon == "Flash_off.png")
                {
                    FlashButtonIcon = "Flash_On.png";
                    FlashMode = Xamarin.CommunityToolkit.UI.Views.CameraFlashMode.On;
                    //await Flashlight.TurnOnAsync();
                }
                else
                {
                    FlashButtonIcon = "Flash_off.png";
                    FlashMode = Xamarin.CommunityToolkit.UI.Views.CameraFlashMode.Off;
                    //await Flashlight.TurnOffAsync();
                }
            }
            catch(Exception ex)
            {
                App.WriteLog.Log("Add DefectVM FlashButtonAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        /// <summary>
        /// To Abort action
        /// </summary>
        /// <returns></returns>
        public async Task HomeCommandAction()
        {
            try
            {
                if(CanExecute)
                {
                    CanExecute = false;
                    SingleDefect = GlobalSettings.Instance.IsSingleDefectAddition;

                    var page = new AbortActionPopup((x) => ConfirmAbort(x));
                    if (!PopupNavigation.Instance.PopupStack.Any())
                    {
                        await PopupNavigation.Instance.PushAsync(page);
                    }
                }
                
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Add DefectVM HomeCommandAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }


        /// <summary>
        /// To Navigate back to summary page
        /// </summary>
        /// <param name="proceed"></param>
        private async void ConfirmAbort(bool proceed)
        {
            try
            {
                if (proceed)
                {
                    //Deleting all defects while aborting Inspection
                    App.Database.ClearAllDefects();
                    GlobalSettings.Instance.GlobalSpecList = null;
                    GlobalSettings.Instance.isVehicleInfo = false;
                    GlobalSettings.Instance.IsDeclaration = false;
                    if ((GlobalSettings.Instance.FunctionalAccess == "Quality Gate" ||
                      ((GlobalSettings.Instance.FunctionalAccess == "Quality Gate+Pending Inspection+Inline Repair+Henkaten") &&
                       (GlobalSettings.Instance.IsVehicleInspection == true))) && (SingleDefect == false))
                    {
                        var requestProvider = new RequestProvider();
                        var applicationProvider = new ApplicationProvider();
                        var pageDialogService = new PageDialogService(applicationProvider, new KeyboardMapper());
                        var vdemServices = new VDEMServices(requestProvider);
                        var processPending = new ProcessPending(NavigationService, pageDialogService, vdemServices);

                        // Call PendingActionAsync
                        await processPending.PendingAction();
                    }
                    GlobalSettings.Instance.IsSingleDefectAddition = false;
                    if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.FunctionalAccess == "Inline Repair+Henkaten")
                    {
                        App.Database.ClearAllDefectForInlineRepair();
                        await NavigationService.NavigateAsync("DefectSummaryPage");
                    }
                    else if (GlobalSettings.Instance.FunctionalAccess == "Henkaten Management" || GlobalSettings.Instance.IsHenkatenManagement)
                    {
                        await NavigationService.NavigateAsync("HenkatenListPage");
                    }
                    else
                    {
                        if (GlobalSettings.Instance.IsPendingInspectionMain)
                        {

                            await NavigationService.NavigateAsync("PendingSummaryPage");

                        }
                        else if (GlobalSettings.Instance.IsDefectSummary)
                        {
                            await NavigationService.NavigateAsync("DefectSummaryPage");

                        }
                        else
                        {
                            await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/VehicleInspectionSummaryPage");

                        }
                    }
                    //To vehicle summary
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Add DefectVM ConfirmAbort: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
    }
}
