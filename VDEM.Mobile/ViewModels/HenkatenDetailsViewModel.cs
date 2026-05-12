using Acr.UserDialogs;
using Android.Media.Effect;
using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using Rg.Plugins.Popup.Services;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Serialization;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkatenDetails;
using VDEM.Mobile.Database;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace VDEM.Mobile.ViewModels
{
    public class HenkatenDetailsViewModel : ViewModelBase
    {
        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }

        private string _processCode;
        public string ProcessCode
        {
            get { return _processCode; }
            set { SetProperty(ref _processCode, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }

        private string _start_vin_no;
        public string start_vin_no
        {
            get { return _start_vin_no; }
            set { SetProperty(ref _start_vin_no, value); }
        }

        private string _LINE_PROCESS_NAME;
        public string LINE_PROCESS_NAME
        {
            get { return _LINE_PROCESS_NAME; }
            set { SetProperty(ref _LINE_PROCESS_NAME, value); }
        }

        private string _HENKATEN_NAME;
        public string HENKATEN_NAME
        {
            get { return _HENKATEN_NAME; }
            set { SetProperty(ref _HENKATEN_NAME, value); }
        }
        private string _HENKATEN_REG_NO;
        public string HENKATEN_REG_NO
        {
            get { return _HENKATEN_REG_NO; }
            set { SetProperty(ref _HENKATEN_REG_NO, value); }
        }
        private string _REGISTERED_BY;
        public string REGISTERED_BY
        {
            get { return _REGISTERED_BY; }
            set { SetProperty(ref _REGISTERED_BY, value); }
        }
        private string _DATE_TIME;
        public string DATE_TIME
        {
            get { return _DATE_TIME; }
            set { SetProperty(ref _DATE_TIME, value); }
        }
        private string _START_BODY_ASSY_NO;
        public string START_BODY_ASSY_NO
        {
            get { return _START_BODY_ASSY_NO; }
            set { SetProperty(ref _START_BODY_ASSY_NO, value); }
        }

        private string _START_VIN_NO;
        public string START_VIN_NO
        {
            get { return _START_VIN_NO; }
            set { SetProperty(ref _START_VIN_NO, value); }
        }
        private string _SUFFIX_COLOR;
        public string SUFFIX_COLOR
        {
            get { return _SUFFIX_COLOR; }
            set { SetProperty(ref _SUFFIX_COLOR, value); }
        }

        private string _HENKATEN_DESCRIPTION;
        public string HENKATEN_DESCRIPTION
        {
            get { return _HENKATEN_DESCRIPTION; }
            set { SetProperty(ref _HENKATEN_DESCRIPTION, value); }
        }
        private string _HENKATEN_STATUS;
        public string HENKATEN_STATUS
        {
            get { return _HENKATEN_STATUS; }
            set { SetProperty(ref _HENKATEN_STATUS, value); }
        }

        private string _HENKATEN_CONDITION;
        public string HENKATEN_CONDITION
        {
            get { return _HENKATEN_CONDITION; }
            set { SetProperty(ref _HENKATEN_CONDITION, value); }
        }

        private string _HENKATEN_CATEGORY;
        public string HENKATEN_CATEGORY
        {
            get { return _HENKATEN_CATEGORY; }
            set { SetProperty(ref _HENKATEN_CATEGORY, value); }
        }
        private decimal _SELECTION_CRITERIA;
        public decimal SELECTION_CRITERIA
        {
            get { return _SELECTION_CRITERIA; }
            set { SetProperty(ref _SELECTION_CRITERIA, value); }
        } 
        private decimal _PK_ID_PROCESS;
        public decimal PK_ID_PROCESS

        {
            get { return _PK_ID_PROCESS; }
            set { SetProperty(ref _PK_ID_PROCESS, value); }
        }
        private string _RISK;
        public string RISK
        {
            get { return _RISK; }
            set { SetProperty(ref _RISK, value); }
        }
        private string _selectionCriteria;
        public string SelectionCriteria
        {
            get { return _selectionCriteria; }
            set { SetProperty(ref _selectionCriteria, value); }
        }

        private ImageSource _PHOTO_PATH;
        public ImageSource PHOTO_PATH
        {
            get { return _PHOTO_PATH; }
            set
            {
                if (_PHOTO_PATH != value)
                {
                    _PHOTO_PATH = value;
                    RaisePropertyChanged(nameof(PHOTO_PATH)); // Make sure this triggers property change
                }
            }
        }

        private double _PK_ID_HENKATEN;

        public double PK_ID_HENKATEN

        {

            get { return _PK_ID_HENKATEN; }

            set { _PK_ID_HENKATEN = value; }

        }

        private TB_M_HENKATEN_DETAILS _HenkatenDetail;
        public TB_M_HENKATEN_DETAILS HenkatenDetail
        {
            get { return _HenkatenDetail; }
            set { _HenkatenDetail = value; }
        }


        private bool _noImageVisible;

        public bool NoImageVisible

        {

            get { return _noImageVisible; }

            set { SetProperty(ref _noImageVisible, value); }

        }
        private bool _isDefectImageVisible;

        public bool IsDefectImageVisible

        {

            get { return _isDefectImageVisible; }

            set { SetProperty(ref _isDefectImageVisible, value); }

        }

        private bool _isVehicleInOtherShop;

        public bool IsVehicleInOtherShop

        {

            get { return _isVehicleInOtherShop; }

            set { SetProperty(ref _isVehicleInOtherShop, value); }

        }

        private string _vinText;

        public string VINTEXT

        {

            get { return _vinText; }

            set { SetProperty(ref _vinText, value); }

        }
        private string _processName;

        public string PROCESS_NAME

        {

            get { return _processName; }

            set { SetProperty(ref _processName, value); }

        }

        public ICommand PreviousAction { get; }
        public ICommand IconClick { get; }

        private ICommand _imageTapped;

        public ICommand ImageTapped

        {

            get { return _imageTapped; }

            set { SetProperty(ref _imageTapped, value); }

        }
        private int _IS_CLOSED;
        public int IS_CLOSED

        {
            get { return _IS_CLOSED; }
            set { SetProperty(ref _IS_CLOSED, value); }

        }
        private bool _IS_UPDATE_BTN_ENABLED;
        public bool IS_UPDATE_BTN_ENABLED

        {
            get { return _IS_UPDATE_BTN_ENABLED; }
            set { SetProperty(ref _IS_UPDATE_BTN_ENABLED, value); }

        }
        private bool _IS_ADD_VEHICLE_ENABLED;
        public bool IS_ADD_VEHICLE_ENABLED

        {
            get { return _IS_ADD_VEHICLE_ENABLED; }
            set { SetProperty(ref _IS_ADD_VEHICLE_ENABLED, value); }

        }

        private decimal _IS_SUBLINE;
        public decimal IS_SUBLINE
        {
            get { return _IS_SUBLINE; }
            set { SetProperty(ref _IS_SUBLINE, value); }
        }

        private string _SUB_ASSEMBLY_PART_NUMBER;
        public string SUB_ASSEMBLY_PART_NUMBER
        {
            get { return _SUB_ASSEMBLY_PART_NUMBER; }
            set { SetProperty(ref _SUB_ASSEMBLY_PART_NUMBER, value); }
        }

        private string _MODEL_BRAND;
        public string MODEL_BRAND
        {
            get { return _MODEL_BRAND; }
            set { SetProperty(ref _MODEL_BRAND, value); }
        }
        private Style _submitStyle;
        public Style SubmitStyle
        {
            get { return _submitStyle; }
            set { SetProperty(ref _submitStyle, value); }
        }
        
        private Style _submitStyles;
        public Style SubmitStyles
        {
            get { return _submitStyles; }
            set { SetProperty(ref _submitStyles, value); }
        }

        public ICommand CancelCommand { get; }
        public ICommand UpdateAction { get; }
        public ICommand AddVehicle { get; }
        public DelegateCommand OnSwipedCommand { get; }

        public HenkatenDetailsViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices)
            : base(navigationService)
        {
            try
            {
                _pageDialogService = pageDialogService;
                _vDEMServices = vDEMServices;
                CanExecute = true;
                ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
                PreviousAction = new DelegateCommand(async () => await OnPreviousAction()).ObservesCanExecute(() => CanExecute);
                AddVehicle = new DelegateCommand(async () => await OnAddVehicle()).ObservesCanExecute(() => IS_ADD_VEHICLE_ENABLED);
                UpdateAction = new DelegateCommand(async () => await OnUpdateAction()).ObservesCanExecute(() => IS_UPDATE_BTN_ENABLED);
                IconClick = new DelegateCommand(async () => await OnIconClick()).ObservesCanExecute(() => CanExecute);
                IsVehicleInOtherShop = false;
                ImageTapped = new DelegateCommand(async () => await ImageClicked()).ObservesCanExecute(() => CanExecute);
                IsDefectImageVisible = NoImageVisible = false;
                VINTEXT = "VIN ";
                CancelCommand = new DelegateCommand(() => OnCancel()).ObservesCanExecute(() => CanExecute);
               

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("HenkatenDetailsViewModel: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            if (parameters.TryGetValue("Defect_Detail", out double pkIdHenkaten))
            {
                PK_ID_HENKATEN = pkIdHenkaten;
                OnLoad();
            }
            else
            {
                OnLoad();
            }
        }
        public async Task ImageClicked()
        {
            try
            {
                var popup = new DefectImagePopup(PHOTO_PATH, HENKATEN_DESCRIPTION);
                await PopupNavigation.Instance.PushAsync(popup);

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("ImageClicked: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }


        }


        async Task OnPreviousAction()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    var navigationParams = new NavigationParameters
                                          {
                                              { "PK_ID_HENKATEN", PK_ID_HENKATEN },
                                              {"Henkaten_Name", HENKATEN_NAME },
                                              {"Process_Name", PROCESS_NAME },
                                              {"Henkaten_RegNo", HENKATEN_REG_NO }
                                          };
                    await NavigationService.NavigateAsync("HenkatenActionDetailsPage", navigationParams);
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("OnStartRepair: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }

        
        async Task OnAddVehicle()
        {
            try
            {
                if (IS_ADD_VEHICLE_ENABLED)
                {
                   
                    if (SELECTION_CRITERIA == 2)
                    {
                        var navigationParameters = new NavigationParameters
                                         {
                                             { "PK_ID_HENKATEN", PK_ID_HENKATEN },
                                             { "AppliedCriteria", "HenkatenSelectionCriteriaPage" }
                                         };
                        await NavigationService.NavigateAsync("HenkatenSelectionCriteriaPage", navigationParameters);
                    }
                    else
                    {
                        GlobalSettings.Instance.VehicleScanValidation = 2;
                        var navigationParameters = new NavigationParameters 
                        {
                            { "PK_ID_HENKATEN", PK_ID_HENKATEN },
                            {"PK_ID_PROCESS",  PK_ID_PROCESS}
                        };
                        await NavigationService.NavigateAsync("VehicleScanPage", navigationParameters);
                    }
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("OnStartRepair: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            
        }
        async Task OnIconClick()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    var navigationParams = new NavigationParameters
                                            {
                                                { "PK_ID_HENKATEN", PK_ID_HENKATEN },
                                              {"Henkaten_Name", HENKATEN_NAME },
                                               { "RegNo" , HENKATEN_REG_NO}

                                            };

                    await NavigationService.NavigateAsync("HenkatenVehicleDetailsPage", navigationParams);
                }


            }
            catch (Exception ex)
            {
                App.WriteLog.Log("OnStartRepair: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }


       
        async void OnLoad()
        {
            try
            {
                UserDialogs.Instance.ShowLoading("Loading..");

                var HenkatenDetailsList = App.Database.GetHenkatenList();
                if (HenkatenDetailsList!=null && HenkatenDetailsList.PK_ID > 0)
                {
                    HENKATEN_NAME = HenkatenDetailsList.HENKATEN_NAME;
                    HENKATEN_REG_NO = HenkatenDetailsList.HENKATEN_REG_NO;
                    LINE_PROCESS_NAME = $"{HenkatenDetailsList.LINE_NAME} / {HenkatenDetailsList.PROCESS_NAME}";
                    REGISTERED_BY = HenkatenDetailsList.REGISTERED_BY;
                    DATE_TIME = HenkatenDetailsList.DATE_TIME;
                    START_BODY_ASSY_NO = $"{HenkatenDetailsList.BODY_NO} / {HenkatenDetailsList.ASSY_NO}";
                    START_VIN_NO = HenkatenDetailsList.START_VIN_NO;
                    SUFFIX_COLOR = $"{HenkatenDetailsList.SUFFIX} / {HenkatenDetailsList.COLOR}";
                    HENKATEN_DESCRIPTION = HenkatenDetailsList.HENKATEN_DESCRIPTION;
                    HENKATEN_CATEGORY = HenkatenDetailsList.HENKATEN_CATEGORY;
                    HENKATEN_CONDITION = HenkatenDetailsList.HENKATEN_CONDITION;
                    HENKATEN_STATUS = HenkatenDetailsList.HENKATEN_STATUS;
                    SELECTION_CRITERIA = HenkatenDetailsList.SELECTION_CRITERIA;
                    PHOTO_PATH = HenkatenDetailsList.PHOTO_PATH;
                    PK_ID_PROCESS = HenkatenDetailsList.PK_ID_PROCESS;
                    PK_ID_HENKATEN =  HenkatenDetailsList.PK_ID_HENKATEN;
                    PROCESS_NAME = HenkatenDetailsList.PROCESS_NAME;
                    RISK = HENKATEN_STATUS == "NOT MANAGED" ? "Risk" : "No Risk";
                    IS_SUBLINE = HenkatenDetailsList.IS_SUBLINE;
                    SelectionCriteria = Convert.ToInt32(SELECTION_CRITERIA) == 2 ? "Applied\ncriteria" : (IS_SUBLINE == 1 ? "Add\nPart" : "Add\nvehicle");
                    IS_CLOSED = HenkatenDetailsList.IS_CLOSED;
                    IS_UPDATE_BTN_ENABLED = IS_CLOSED == 1 ? false : true;
                    IS_ADD_VEHICLE_ENABLED = Convert.ToInt32(SELECTION_CRITERIA) == 2 ? true : (IS_CLOSED == 1 ? false : true);
                    SUB_ASSEMBLY_PART_NUMBER = HenkatenDetailsList.SUB_ASSEMBLY_PART_NUMBER;
                    MODEL_BRAND = $"{HenkatenDetailsList.Model} / {HenkatenDetailsList.Brand}";

                    string base64String = HenkatenDetailsList.PHOTO_PATH;
                    if (!string.IsNullOrEmpty(base64String))
                    {
                        try
                        {
                            byte[] imageBytes = Convert.FromBase64String(base64String);
                            PHOTO_PATH = ImageSource.FromStream(() => new MemoryStream(imageBytes));
                            IsDefectImageVisible = true;
                            NoImageVisible = false;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error converting Base64 string: {ex.Message}");
                            NoImageVisible = true;
                            IsDefectImageVisible = false;
                        }

                    }
                    else
                    {
                        PHOTO_PATH = "-";
                        NoImageVisible = true;
                        IsDefectImageVisible = false;
                    }
                }
                else
                {
                    var DefectDetails = new GetHenkatenDetailsIP { PK_ID_HENKATEN = PK_ID_HENKATEN };
                    var response = await _vDEMServices.GetHenkatenDetails(DefectDetails);

                    if (response != null && response.returnValue >= 0)
                    {
                        App.Database.DeletehenkatenDetails();

                        if (response.tB_M_HENKATEN_DETAILS != null)
                        {
                            response.tB_M_HENKATEN_DETAILS.PK_ID_HENKATEN = PK_ID_HENKATEN;
                            App.Database.SaveHenkaten_Details(response.tB_M_HENKATEN_DETAILS);

                            var henkatenDetail = response.tB_M_HENKATEN_DETAILS;
                            if (henkatenDetail != null)
                            {
                                HENKATEN_NAME = henkatenDetail.HENKATEN_NAME;
                                HENKATEN_REG_NO = henkatenDetail.HENKATEN_REG_NO;
                                LINE_PROCESS_NAME = $"{henkatenDetail.LINE_NAME} / {henkatenDetail.PROCESS_NAME}";
                                REGISTERED_BY = henkatenDetail.REGISTERED_BY;
                                DATE_TIME = henkatenDetail.DATE_TIME;
                                START_BODY_ASSY_NO = $"{henkatenDetail.BODY_NO} / {henkatenDetail.ASSY_NO}";
                                START_VIN_NO = henkatenDetail.START_VIN_NO;
                                SUFFIX_COLOR = $"{henkatenDetail.SUFFIX} / {henkatenDetail.COLOR}";
                                HENKATEN_DESCRIPTION = henkatenDetail.HENKATEN_DESCRIPTION;
                                HENKATEN_CATEGORY = henkatenDetail.HENKATEN_CATEGORY;
                                HENKATEN_CONDITION = henkatenDetail.HENKATEN_CONDITION;
                                HENKATEN_STATUS = henkatenDetail.HENKATEN_STATUS;
                                SELECTION_CRITERIA = henkatenDetail.SELECTION_CRITERIA;
                                PK_ID_PROCESS = henkatenDetail.PK_ID_PROCESS;
                                PHOTO_PATH = henkatenDetail.PHOTO_PATH;
                                PK_ID_HENKATEN = henkatenDetail.PK_ID_HENKATEN;
                                PROCESS_NAME = henkatenDetail.PROCESS_NAME;
                                IS_UPDATE_BTN_ENABLED = true;
                                RISK = HENKATEN_STATUS == "NOT MANAGED" ? "Risk" : "No Risk";
                                IS_SUBLINE = henkatenDetail.IS_SUBLINE;
                                SelectionCriteria = Convert.ToInt32(SELECTION_CRITERIA) == 2 ? "Applied\ncriteria" : (IS_SUBLINE == 1 ? "Add\nPart" : "Add\nvehicle");
                                IS_ADD_VEHICLE_ENABLED = true;
                                SUB_ASSEMBLY_PART_NUMBER = henkatenDetail.SUB_ASSEMBLY_PART_NUMBER;
                                MODEL_BRAND = $"{henkatenDetail.Model} / {henkatenDetail.Brand}";


                                string base64String = henkatenDetail.PHOTO_PATH;
                                if (!string.IsNullOrEmpty(base64String))
                                {
                                    try
                                    {
                                        byte[] imageBytes = Convert.FromBase64String(base64String);
                                        PHOTO_PATH = ImageSource.FromStream(() => new MemoryStream(imageBytes));
                                        IsDefectImageVisible = true;
                                        NoImageVisible = false;
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"Error converting Base64 string: {ex.Message}");
                                        NoImageVisible = true;
                                        IsDefectImageVisible = false;
                                    }
                                }
                                else
                                {
                                    PHOTO_PATH = "-";
                                    NoImageVisible = true;
                                    IsDefectImageVisible = false;
                                }
                            }

                        }
                    }
                    else
                    {
                        await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.NetworkIssue, StringResource.OkText);
                    }
                }
                if (IS_UPDATE_BTN_ENABLED)
                {
                    Xamarin.Forms.Application.Current.Resources.TryGetValue("BlueButton", out var style);
                    SubmitStyle = style as Style;
                }
                else
                {
                    Xamarin.Forms.Application.Current.Resources.TryGetValue("GrayButton", out var style);
                    SubmitStyle = style as Style;
                }
                if (IS_ADD_VEHICLE_ENABLED)
                {
                    Xamarin.Forms.Application.Current.Resources.TryGetValue("BlueButton", out var style);
                    SubmitStyles = style as Style;
                }
                else
                {
                    Xamarin.Forms.Application.Current.Resources.TryGetValue("GrayButton", out var style);
                    SubmitStyles = style as Style;
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Defect Details: " + ex.Message, ex.Source, $"{GlobalSettings.Instance.GlobalUserID}-{GlobalSettings.Instance.GlobalProcessCode}");
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }


        public void OnCancel()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    App.Database.DeletehenkatenDetails();
                    NavigationService.NavigateAsync("HenkatenListPage");

                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Vehicle Inspection Summary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }


        async public Task OnUpdateAction()
        {
            try
            {
                if (IS_UPDATE_BTN_ENABLED)
                {
                    var navigationParameters = new NavigationParameters
                                                {
                                                    { "PK_ID_HENKATEN", PK_ID_HENKATEN },
                                                    { "UpdateAction", "CaptureHenkatenPage" },
                                                    { "RegNo" , HENKATEN_REG_NO}

                                                };

                    // Navigate to the next page with the parameters
                    await NavigationService.NavigateAsync("CaptureHenkatenPage", navigationParameters);
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("OnStartRepair: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            
        }
        async public Task OnSwipeAction(double pkIdHenkaten,string henkatenRegNo)
        {
            try
            {
                
                    
                    var navigationParameters = new NavigationParameters
                                                {
                                                    { "PK_ID_HENKATEN", pkIdHenkaten },
                                                    { "UpdateAction", "CaptureHenkatenPage" },
                                                    { "SwipeAction", "SwipeAction" },
                                                    { "RegNo" , henkatenRegNo}

                                                };

                    // Navigate to the next page with the parameters
                    await NavigationService.NavigateAsync("CaptureHenkatenPage", navigationParameters);
                

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("OnStartRepair: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            
        }
    }
}
