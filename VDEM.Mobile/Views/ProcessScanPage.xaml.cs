using Acr.UserDialogs;
using GoogleVisionBarCodeScanner;
using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VDEM.Mobile.Effects;
using VDEM.Mobile.Helpers;
using VDEM.Mobile.Database;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.Resources.AppResources;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using ZXing.Mobile;
using ZXing.Net.Mobile.Forms;
using VDEM.Mobile.Services;
using VDEM.Mobile.ViewModels;
using static Android.Provider.Contacts.Intents;
using Prism.Navigation.Xaml;
using Android.Views.Accessibility;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ProcessScanPage : ContentPage
    {

        #region Properties
        public IPageDialogService pageDialogService { get; set; }
        public INavigationService NavigationService { get; private set; }
        private string barcode = string.Empty;
        public string Barcode
        {
            get { return barcode; }
            set { barcode = value; }
        }
        private string _processCode;
        public string ProcessCode
        {
            get { return _processCode; }
            set { _processCode = value; }
        }
        private string _lineCode;
        public string LineCode
        {
            get { return _lineCode; }
            set { _lineCode = value; }
        }
        private string _grpCode;
        public string GroupCode
        {
            get { return _grpCode; }
            set { _grpCode = value; }
        }
        private string _Plant_CD;
        public string plant_CD
        {
            get { return _Plant_CD; }
            set { _Plant_CD = value; }
        }
        private bool _IsScanning;
        public bool IsScanning
        {
            get { return _IsScanning; }
            set { _IsScanning = value; }
        }
        public bool CanExecute { get; set; }
        ProcessScanViewModel _processScanVM { get; set; }
        #endregion
        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessScanPage"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        /// <param name="pageDialog">The page dialog.</param>
        public ProcessScanPage(INavigationService navigationService, IPageDialogService pageDialog, IVDEMServices vDEMServices)
        {
            InitializeComponent();
            BindingContext = _processScanVM = new ProcessScanViewModel(navigationService, pageDialogService, vDEMServices);
            entryField.IsVisible = true;
            entryField.Focus();
            ScanButton.IsVisible = true;
            CanExecute = true;
            NavigationService = navigationService;
            pageDialogService = pageDialog;
            if (_processScanVM.ProcessLabel == "Scan\nLine/Group/Process")
            {
                ScanButton.HeightRequest = 100;
                entryField.HeightRequest = 60;
            }

        }


        private void SeperateData(TB_M_CONFIGURATION plant_Config)
        {
            ProcessCode = Barcode.Substring(plant_Config.PROCESS_CD_START_POSITION, plant_Config.PROCESS_CD_END_POSITION).TrimEnd();
            GlobalSettings.Instance.GlobalLineCode = Barcode.Substring(plant_Config.LINE_CD_START_POSITION, plant_Config.LINE_CD_END_POSITION).TrimEnd();
            GlobalSettings.Instance.GlobalProcessCode = ProcessCode;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            //entryField.Focus();
            //Task.Delay(300);
            entryField.Text = string.Empty;
            (Application.Current as App)?.StopHenkatenTimer();
            ScanButton.IsVisible = true;

        }
        public async Task NavigateToRespScreen ()
        {
            try
            {
                if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair")
                {
                    await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/ShopDefectCountPage");

                }
                else if (GlobalSettings.Instance.FunctionalAccess == "Henkaten Management")
                {
                    (Application.Current as App)?.StartHenkatenTimer();
                    await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/HenkatenListPage");
                }
                else if (GlobalSettings.Instance.FunctionalAccess == "Inline Repair+Henkaten")
                {
                    await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/ManagementPage");
                }
                else if(GlobalSettings.Instance.FunctionalAccess == "Quality Inspection+Pending Inspection+Henkaten" || GlobalSettings.Instance.FunctionalAccess == "Quality Gate+Pending Inspection+Inline Repair+Henkaten")
                {
                    await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/FunctionSelectionPage");

                }
                else if (GlobalSettings.Instance.FunctionalAccess == "Quality Inspection" || GlobalSettings.Instance.FunctionalAccess == "Quality Gate")
                {
                    await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/VehicleInspectionSummaryPage");
                }
                

            }
            catch (Exception ex)
            {
                
                App.WriteLog.Log("UpdateDeviceToken: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }



        private void ScanNavigation(string result)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                UserDialogs.Instance.ShowLoading("Scanning..");
                ///0Trim Inspection         568                      Pitch 1                  TR1          
                ///
                Barcode = result;
                try
                {
                    TB_M_CONFIGURATION Plant_Config = new TB_M_CONFIGURATION();
                    Plant_Config = App.Database.Get_Configuration(GlobalSettings.Instance.GlobalPlantCode);
                    GlobalSettings.Instance.IsDeptValidationFailed = false;
                    GlobalSettings.Instance.IsProcessCategoryValidationFailed = false;
                    GlobalSettings.Instance.SelectedLineId = 0;
                    GlobalSettings.Instance.SelectedProcessId = 0;
                    GlobalSettings.Instance.SelectedGroupId = 0;
                    GlobalSettings.Instance.IsGroupScanned = GlobalSettings.Instance.IsProcessScanned = GlobalSettings.Instance.IsLineScanned = false;
                    GlobalSettings.Instance.GlobalProcessName = GlobalSettings.Instance.GlobalProcessCode = string.Empty;
                    GlobalSettings.Instance.GlobalGroupName = GlobalSettings.Instance.GlobalGroupCode = string.Empty;
                    GlobalSettings.Instance.GlobalLineName = GlobalSettings.Instance.GlobalLineCode = string.Empty;
                    GlobalSettings.Instance.IsHenkatenManagement = false;
                    GlobalSettings.Instance.IsVehicleInspection = false;
                    GlobalSettings.Instance.IsDefectSummary = false;
                    GlobalSettings.Instance.IsPendingInspectionMain = false;
                    int division_Id = App.Database.Get_DivisionID();


                    if (Barcode.Length == Plant_Config.PROCESS_CD_LENGTH || Barcode.Length == Plant_Config.LINE_CD_LENGTH || Barcode.Length == Plant_Config.GRP_CD_LENGTH)  
                    {
                        if (barcode.Length == Plant_Config.LINE_CD_LENGTH)
                        {
                            GlobalSettings.Instance.IsLineScanned = true;
                            LineCode = Barcode.Substring(Plant_Config.LINE_CD_START_POS_LINEQR, Plant_Config.LINE_CD_END_POS_LINEQR).TrimEnd();
                            plant_CD = Barcode.Substring(Plant_Config.PL_CD_START_POS_LINE_QR, Plant_Config.PL_CD_END_POS_LINE_QR).TrimEnd();
                            GlobalSettings.Instance.GlobalLineCode = LineCode;
                            var codeList = App.Database.GetAllLineQRCode(LineCode, GlobalSettings.Instance.UserDivId);
                            GlobalSettings.Instance.IsColorRequired = App.Database.GetIsColorRequired(GlobalSettings.Instance.GlobalLineCode);
                            if (plant_CD != Plant_Config.PLANT_CODE)
                            {
                                DependencyService.Get<IToastMessage>().Show("This line does not belong to this plant. Please scan a valid line..");
                                await Task.Delay(300);
                                entryField.Focus();
                                entryField.Text = string.Empty;
                            }
                            else
                            {
                                if (codeList != null)
                                {
                                    GlobalSettings.Instance.SelectedLineId = codeList.PK_ID;
                                    if (GlobalSettings.Instance.FunctionalAccess == "Quality Inspection" || GlobalSettings.Instance.FunctionalAccess == "Quality Gate")
                                    {
                                        await Task.Delay(300);
                                        entryField.Focus();
                                        entryField.Text = string.Empty;
                                        GlobalSettings.Instance.IsDeptValidationFailed = true;
                                        await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/UserAuthorizationPage");
                                        entryField.Unfocus();

                                    }
                                    else if (!(bool)codeList.IS_ACTIVE)
                                    {
                                        DependencyService.Get<IToastMessage>().Show("Line is Deactivated. Please scan active line");
                                        await Task.Delay(300);
                                        entryField.Focus();
                                        entryField.Text = string.Empty;
                                    }
                                    else
                                    {
                                        GlobalSettings.Instance.GlobalLineName = codeList.LINE_NAME;
                                        GlobalSettings.Instance.IsExportProcess = codeList.PK_ID == Plant_Config.PK_ID_EXPORT ? true : false;
                                        GlobalSettings.Instance.IsSubAssyLine = App.Database.ValidateSubAssyLine(codeList.PK_ID);
                                        GlobalSettings.Instance.PageTitle = GlobalSettings.Instance.GlobalLineCode + " " + GlobalSettings.Instance.GlobalLineName;
                                        await _processScanVM.UpdateDeviceToken();
                                        await NavigateToRespScreen();
                                        entryField.Unfocus();

                                    }
                                }
                                else
                                {
                                    var resultvalidation = App.Database.ValidateLineQR(LineCode);
                                    if (resultvalidation)
                                    {
                                        await Task.Delay(300);
                                        entryField.Focus();
                                        entryField.Text = string.Empty;
                                        GlobalSettings.Instance.IsDeptValidationFailed = true;
                                        await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/UserAuthorizationPage");
                                        entryField.Unfocus();

                                    }
                                    else
                                    {
                                        DependencyService.Get<IToastMessage>().Show(StringResource.InvalidQRCode);
                                        //IsScanning = false;
                                        await Task.Delay(300);
                                        entryField.Focus();
                                        entryField.Text = string.Empty;
                                    }

                                }

                            }
                        }
                        else if (barcode.Length == Plant_Config.GRP_CD_LENGTH)
                        {
                            string extractedDivisionCode = barcode.Substring(Plant_Config.GRP_CD_POSITION, division_Id.ToString().Length).TrimEnd();
                            GlobalSettings.Instance.IsGroupScanned = true;
                            plant_CD = Barcode.Substring(Plant_Config.PL_CD_START_POS_GRP_QR, Plant_Config.PL_CD_END_POS_GRP_QR).TrimEnd();
                            GroupCode = Barcode.Substring(Plant_Config.GRP_CD_START_POS_GROUPQR, Plant_Config.GRP_CD_END_POS_GRPQR).TrimEnd();
                            GlobalSettings.Instance.GlobalGroupCode = GroupCode;
                            if (plant_CD != Plant_Config.PLANT_CODE)
                            {
                                DependencyService.Get<IToastMessage>().Show("This Group does not belong to this plant. Please scan a valid Group..");
                                await Task.Delay(400);
                                entryField.Focus();
                                entryField.Text = string.Empty;
                            }
                            else
                            {
                                if (extractedDivisionCode == division_Id.ToString())
                                {

                                    var codeList = App.Database.GetAllGroupQRCode(GroupCode, GlobalSettings.Instance.UserDivId);
                                    if (codeList != null)
                                    {
                                        GlobalSettings.Instance.SelectedGroupId = codeList.PK_ID;
                                        if (GlobalSettings.Instance.FunctionalAccess == "Quality Inspection" || GlobalSettings.Instance.FunctionalAccess == "Quality Gate")
                                        {
                                            await Task.Delay(300);
                                            entryField.Focus();
                                            entryField.Text = string.Empty;
                                            GlobalSettings.Instance.IsDeptValidationFailed = true;
                                            await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/UserAuthorizationPage");
                                            entryField.Unfocus();

                                        }
                                        else if (!(bool)codeList.IS_ACTIVE)
                                        {
                                            DependencyService.Get<IToastMessage>().Show("Group is Deactivated. Please scan active group");
                                            //IsScanning = false;
                                            await Task.Delay(300);
                                            entryField.Focus();
                                            entryField.Text = string.Empty;
                                        }

                                        else
                                        {
                                            GlobalSettings.Instance.GlobalGroupName = codeList.GROUP_NAME;
                                            GlobalSettings.Instance.GlobalLineCode = App.Database.GetLineCode(Convert.ToInt32(codeList?.PK_ID));
                                            GlobalSettings.Instance.IsExportProcess = codeList.PK_ID_LINE == Plant_Config.PK_ID_EXPORT ? true : false;
                                            GlobalSettings.Instance.IsSubAssyLine = App.Database.ValidateSubAssyLine(codeList.PK_ID_LINE);
                                            GlobalSettings.Instance.PageTitle = GlobalSettings.Instance.GlobalGroupCode + " " + GlobalSettings.Instance.GlobalGroupName;
                                            GlobalSettings.Instance.IsColorRequired = App.Database.GetIsColorRequired(GlobalSettings.Instance.GlobalLineCode);
                                            await _processScanVM.UpdateDeviceToken();
                                            await NavigateToRespScreen();
                                            entryField.Unfocus();

                                        }
                                    }
                                    else
                                    {
                                        DependencyService.Get<IToastMessage>().Show(StringResource.InvalidQRCode);
                                        //IsScanning = false;
                                        await Task.Delay(300);
                                        entryField.Focus();
                                        entryField.Text = string.Empty;


                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    entryField.Focus();
                                    entryField.Text = string.Empty;
                                    GlobalSettings.Instance.IsDeptValidationFailed = true;
                                    await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/UserAuthorizationPage");
                                    entryField.Unfocus();

                                }
                            }
                            
                        }
                        else if (barcode.Length == Plant_Config.PROCESS_CD_LENGTH)
                        {
                            GlobalSettings.Instance.IsProcessScanned = true;
                            ProcessCode = Barcode.Substring(Plant_Config.PROCESS_CD_START_POSITION, Plant_Config.PROCESS_CD_END_POSITION).TrimEnd();
                            plant_CD = Barcode.Substring(Plant_Config.PL_CD_START_POS_PROD_QR, Plant_Config.PL_CD_END_POS_PROD_QR).TrimEnd();
                            GlobalSettings.Instance.GlobalLineCode = Barcode.Substring(Plant_Config.LINE_CD_START_POSITION, Plant_Config.LINE_CD_END_POSITION).TrimEnd();
                            GlobalSettings.Instance.GlobalProcessCode = ProcessCode;
                            GlobalSettings.Instance.IsColorRequired = App.Database.GetIsColorRequired(GlobalSettings.Instance.GlobalLineCode);
                            string extractedDivisionCode = barcode.Substring(Plant_Config.PROCESS_CD_POSITION, division_Id.ToString().Length).TrimEnd();
                            if (plant_CD != Plant_Config.PLANT_CODE)
                            {
                                DependencyService.Get<IToastMessage>().Show("This Process does not belong to this plant. Please scan a valid Process..");
                                await Task.Delay(300);
                                entryField.Focus();
                                entryField.Text = string.Empty;
                            }
                            else
                            {
                                if (extractedDivisionCode == division_Id.ToString())
                                {
                                    var codeList = App.Database.GetAllProcessQRCode(ProcessCode, GlobalSettings.Instance.UserDivId);
                                    if (codeList != null)
                                    {
                                        if (!(bool)codeList.IS_ACTIVE)
                                        {
                                            DependencyService.Get<IToastMessage>().Show("Process is Deactivated. Please scan active process");
                                            //IsScanning = false;
                                            await Task.Delay(300);
                                            entryField.Focus();
                                            entryField.Text = string.Empty;
                                        }

                                        else if (!string.IsNullOrWhiteSpace(codeList.PROCESS_CATEGORY))
                                        {
                                            GlobalSettings.Instance.SelectedProcessId = codeList.PK_ID;
                                            if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.FunctionalAccess == "Inline Repair+Henkaten")
                                            {
                                                if (codeList.PROCESS_CATEGORY != "Manufacturing Process")
                                                {
                                                    await Task.Delay(300);
                                                    entryField.Focus();
                                                    entryField.Text = string.Empty;
                                                    GlobalSettings.Instance.IsProcessCategoryValidationFailed = true;
                                                    await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/UserAuthorizationPage");
                                                    entryField.Unfocus();

                                                }
                                                else
                                                {
                                                    GlobalSettings.Instance.GlobalProcessName = codeList.PROCESS_NAME;
                                                    GlobalSettings.Instance.IsExportProcess = codeList.PK_ID_LINE == Plant_Config.PK_ID_EXPORT ? true : false;
                                                    GlobalSettings.Instance.IsSubAssyLine = App.Database.ValidateSubAssyLine(codeList.PK_ID_LINE);
                                                    GlobalSettings.Instance.PageTitle = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
                                                    await _processScanVM.UpdateDeviceToken();
                                                    await NavigateToRespScreen();
                                                    entryField.Unfocus();

                                                }
                                            }
                                            else if (GlobalSettings.Instance.FunctionalAccess == "Henkaten Management")
                                            {
                                                GlobalSettings.Instance.GlobalProcessName = codeList.PROCESS_NAME;
                                                GlobalSettings.Instance.IsExportProcess = codeList.PK_ID_LINE == Plant_Config.PK_ID_EXPORT ? true : false;
                                                GlobalSettings.Instance.IsSubAssyLine = App.Database.ValidateSubAssyLine(codeList.PK_ID_LINE);
                                                GlobalSettings.Instance.PageTitle = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
                                                await _processScanVM.UpdateDeviceToken();
                                                await NavigateToRespScreen();
                                                entryField.Unfocus();

                                            }
                                            else
                                            {
                                                if (codeList.PROCESS_CATEGORY != "Inspection Process")
                                                {
                                                    await Task.Delay(300);
                                                    entryField.Focus();
                                                    entryField.Text = string.Empty;
                                                    GlobalSettings.Instance.IsProcessCategoryValidationFailed = true;
                                                    GlobalSettings.Instance.PageTitle = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
                                                    await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/UserAuthorizationPage");
                                                    entryField.Unfocus();

                                                }
                                                else
                                                {
                                                    GlobalSettings.Instance.GlobalProcessName = codeList.PROCESS_NAME;
                                                    GlobalSettings.Instance.IsExportProcess = codeList.PK_ID_LINE == Plant_Config.PK_ID_EXPORT ? true : false;
                                                    GlobalSettings.Instance.IsSubAssyLine = App.Database.ValidateSubAssyLine(codeList.PK_ID_LINE);
                                                    GlobalSettings.Instance.PageTitle = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
                                                    await _processScanVM.UpdateDeviceToken();
                                                    await NavigateToRespScreen();
                                                    entryField.Unfocus();

                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        DependencyService.Get<IToastMessage>().Show(StringResource.InvalidQRCode);
                                        //IsScanning = false;
                                        await Task.Delay(300);
                                        entryField.Focus();
                                        entryField.Text = string.Empty;
                                    }

                                }
                                else
                                {

                                    await Task.Delay(300);
                                    entryField.Focus();
                                    entryField.Text = string.Empty;
                                    GlobalSettings.Instance.IsDeptValidationFailed = true;
                                    await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/UserAuthorizationPage");
                                    entryField.Unfocus();

                                }

                            }
                           
                        }
                    }
                    else
                    {
                        DependencyService.Get<IToastMessage>().Show(StringResource.InvalidQRCode);
                        //IsScanning = false;
                        await Task.Delay(300);
                        entryField.Focus();
                        entryField.Text = string.Empty;
                    }
                }
                catch (Exception ex)
                {
                    App.WriteLog.Log("ProcessScan: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + " " + GlobalSettings.Instance.GlobalProcessCode);
                }
                finally
                {
                    UserDialogs.Instance.HideLoading();
                }
            });
        }

        private void entryField_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(entryField.Text))
            {
                ScanNavigation(entryField.Text);
            }
        }

        private void CameraScan()
        {
            var options = new MobileBarcodeScanningOptions
            {
                AutoRotate = false,
                UseFrontCameraIfAvailable = false,
                TryHarder = true,
                UseNativeScanning = true,
            };

            var scannerPage = new ZXingScannerPage(options)
            {
                DefaultOverlayTopText = "Align the barcode within the frame",
                DefaultOverlayBottomText = string.Empty,
                DefaultOverlayShowFlashButton = true,
            };
            scannerPage.OnScanResult += (result) =>
            {
                // Stop scanning
                scannerPage.IsScanning = false;

                // Pop the page and show the result
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Navigation.PopAsync(true);
                    entryField.Text = result.Text;

                });
            };

            scannerPage.Title = "Scan " + Title;
            Navigation.PushAsync(scannerPage);
        }

        void Handle_CameraButtonClicked(object sender, EventArgs e)
        {
            try
            {
                CameraScan();
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Abnormal Condition: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        protected override bool OnBackButtonPressed()
        {
            CanExecute = true;
            return true;

        }
    }
}