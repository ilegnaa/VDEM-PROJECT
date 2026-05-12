using Acr.UserDialogs;
using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Lib.Interface.DefectDetailsInlineRepair;
using VDEM.Mobile.Database;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;

namespace VDEM.Mobile.ViewModels
{
    public class DefectDetailsViewModel : ViewModelBase
    {
        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }
        public ICommand CancelCommand { get; }

        private TB_R_DEFECT_DETAILS _DefectDetail;
        public TB_R_DEFECT_DETAILS DefectDetail
        {
            get { return _DefectDetail; }
            set { _DefectDetail = value; }
        }
        public DateTime _date = DateTime.Now;
        public DateTime Date
        {
            get { return _date; }
        }

        private string _shiftName;
        public string ShiftName
        {
            get { return _shiftName; }
            set { _shiftName = value; }
        }

        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        private string _processCode;
        public string ProcessCode
        {
            get { return _processCode; }
            set { SetProperty(ref _processCode, value); }
        }
        private string _actualSuffixColor;
        public string ActualSuffixColor
        {
            get { return _actualSuffixColor; }
            set { SetProperty(ref _actualSuffixColor, value); }
        }

        private string _stdSuffixColor;
        public string StdSuffixColor
        {
            get { return _stdSuffixColor; }
            set { SetProperty(ref _stdSuffixColor, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        private string _body_No;
        public string body_No
        {
            get { return _body_No; }
            set { SetProperty(ref _body_No, value); }
        }
        private string _vin;
        public string vin
        {
            get { return _vin; }
            set { SetProperty(ref _vin, value); }
        }

        private string _assembly_seq_no;
        public string assembly_seq_no
        {
            get { return _assembly_seq_no; }
            set { SetProperty(ref _assembly_seq_no, value); }
        }

        private string _suffix_cd;
        public string suffix_cd
        {
            get { return _suffix_cd; }
            set { SetProperty(ref _suffix_cd, value); }
        }

        private string _color_cd;
        public string color_cd
        {
            get { return _color_cd; }
            set { SetProperty(ref _color_cd, value); }
        }
        private string _process_name;
        public string process_name
        {
            get { return _process_name; }
            set { SetProperty(ref _process_name, value); }
        }
        private string _created_by;
        public string created_by
        {
            get { return _created_by; }
            set { SetProperty(ref _created_by, value); }
        }
        private string _created_date;
        public string created_date
        {
            get { return _created_date; }
            set { SetProperty(ref _created_date, value); }
        }

        private string _defect_no;
        public string defect_no
        {
            get { return _defect_no; }
            set { SetProperty(ref _defect_no, value); }
        }

        private string _defect_description;
        public string defect_description
        {
            get { return _defect_description; }
            set { SetProperty(ref _defect_description, value); }
        }

        private string _inspection_check_item;
        public string inspection_check_item
        {
            get { return _inspection_check_item; }
            set { SetProperty(ref _inspection_check_item, value); }
        }

        private string _abnormility_condition;
        public string abnormility_condition
        {
            get { return _abnormility_condition; }
            set { SetProperty(ref _abnormility_condition, value); }
        }

        private string _vehicle_area;
        public string vehicle_area
        {
            get { return _vehicle_area; }
            set { SetProperty(ref _vehicle_area, value); }
        }

        private string _defect_rank;
        public string defect_rank
        {
            get { return _defect_rank; }
            set { SetProperty(ref _defect_rank, value); }
        }

        private string _defect_resp_shop;
        public string defect_resp_shop
        {
            get { return _defect_resp_shop; }
            set { SetProperty(ref _defect_resp_shop, value); }
        }

        private string _defect_catagory;
        public string defect_catagory
        {
            get { return _defect_catagory; }
            set { SetProperty(ref _defect_catagory, value); }
        }

        private string _spec_condition_label;
        public string spec_condition_label
        {
            get { return _spec_condition_label; }
            set { SetProperty(ref _spec_condition_label, value); }
        }

        private string _spec_checkitem_name;
        public string spec_checkitem_name
        {
            get { return _spec_checkitem_name; }
            set { SetProperty(ref _spec_checkitem_name, value); }
        }

        private string _spec_condition; 
        public string spec_condition
        {
            get { return _spec_condition; }
            set { SetProperty(ref _spec_condition, value); }
        }

        private ImageSource _defectPhoto;
        public ImageSource DefectPhoto
        {
            get { return _defectPhoto; }
            set
            {
                if (_defectPhoto != value)
                {
                    _defectPhoto = value;
                    RaisePropertyChanged(nameof(DefectPhoto)); // Make sure this triggers property change
                }
            }
        }

        private ImageSource _specPhoto;
        public ImageSource SpecPhoto
        {
            get { return _specPhoto; }
            set
            {
                if (_specPhoto != value)
                {
                    _specPhoto = value;
                    RaisePropertyChanged(nameof(SpecPhoto)); // Make sure this triggers property change
                }
            }
        }
        private int _DECLARATION_TYPE;
        public int DeclarationType
        {
            get { return _DECLARATION_TYPE; }
            set { _DECLARATION_TYPE = value; }
        }
        private double _PK_ID_VEH_DEFECT_H;

        public double PK_ID_VEH_DEFECT_H

        {

            get { return _PK_ID_VEH_DEFECT_H; }

            set { _PK_ID_VEH_DEFECT_H = value; }

        }

        private double _PK_ID_VEHICLE;

        public double PK_ID_VEHICLE

        {

            get { return _PK_ID_VEHICLE; }

            set { _PK_ID_VEHICLE = value; }

        }
        private double _PK_ID_SUBASSEMBLY;

        public double PK_ID_SUBASSEMBLY

        {

            get { return _PK_ID_SUBASSEMBLY; }

            set { _PK_ID_SUBASSEMBLY = value; }

        }

        private string _veh_body_No;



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
        private bool _isSpecImageVisible;

        public bool IsSpecImageVisible

        {

            get { return _isSpecImageVisible; }

            set { SetProperty(ref _isSpecImageVisible, value); }

        }
        private bool _isActualConditionVisible;

        public bool IsActualConditionVisible

        {

            get { return _isActualConditionVisible; }

            set { SetProperty(ref _isActualConditionVisible, value); }

        }

        public ICommand StartRepairCommand { get; }
        private ICommand _imageTapped;

        public ICommand ImageTapped

        {

            get { return _imageTapped; }

            set { SetProperty(ref _imageTapped, value); }

        }
        private ICommand _specimageTapped;

        public ICommand SpecImageTapped
        {
            get { return _specimageTapped; }
            set { SetProperty(ref _specimageTapped, value); }
        }

        public DefectDetailsViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            CanExecute = true;
            ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            StartRepairCommand = new DelegateCommand(async () => await OnStartRepair())
    .ObservesCanExecute(() => IsVehicleInOtherShop);
            IsVehicleInOtherShop = false;
            ImageTapped = new DelegateCommand(async () => await ImageClicked()).ObservesCanExecute(() => CanExecute);
            SpecImageTapped = new DelegateCommand(async () => await SpecimageClicked()).ObservesCanExecute(() => CanExecute);
            CancelCommand = new DelegateCommand(() => OnCancel()).ObservesCanExecute(() => CanExecute);
            IsDefectImageVisible = NoImageVisible = false;
            IsSpecImageVisible = false;
            VINTEXT = "VIN ";

        }
        public override async void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            try
            {
                if (parameters.ContainsKey("Defect_Detail"))
                {

                    var defect = parameters["Defect_Detail"] as DefectSummaryModel;
                    PK_ID_VEH_DEFECT_H = defect.PK_ID_VEH_DEFECT_H;
                    PK_ID_VEHICLE = defect.PK_ID_VEHICLE;
                    PK_ID_SUBASSEMBLY = defect.PK_ID_SUBASSEMBLY;
                    OnLoad();
                }
                else
                {
                    var defectdetail = App.Database.Get_DEFECT_DETAILS();
                    if (defectdetail != null)
                    {
                        PK_ID_VEH_DEFECT_H = defectdetail.PK_ID_VEH_DEFECT_H;
                        PK_ID_VEHICLE = defectdetail.PK_ID_VEHICLE;
                        PK_ID_SUBASSEMBLY = defectdetail.PK_ID_SUBASSEMBLY;
                        OnLoad();
                    }

                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Check Item page: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        public async Task ImageClicked()
        {
            try
            {
                var popup = new DefectImagePopup(DefectPhoto, defect_description);
                await PopupNavigation.Instance.PushAsync(popup);

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("ImageClicked: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }


        }

        public async Task SpecimageClicked()
        {
            try
            {
                var popup = new SpecificationPopup(SpecPhoto, spec_checkitem_name, spec_condition);
                await PopupNavigation.Instance.PushAsync(popup);

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SpecImageClicked: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }



        async Task OnStartRepair()
        {
            try
            {
                if (IsVehicleInOtherShop)
                {
                    IsVehicleInOtherShop = false;
                    if ((GlobalSettings.Instance.IsSubAssyLine && App.Database.Get_CriticalPartData()?.SUB_ASSY_PART_NUMBER == vin) || App.Database.Get_CriticalPartData()?.VIN == vin)
                    {
                        await NavigationService.NavigateAsync("DefectRepairStatusPage");

                    }
                    else
                    {
                        GlobalSettings.Instance.IsInlineRepairMain = true;
                        await NavigationService.NavigateAsync("VehicleScanPage");
                    }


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


        private async void ConfirmAbort(bool proceed)
        {
            if (proceed)
            {
                //Deleting all defects while aborting Inspection
                App.Database.ClearAllDefects();
                GlobalSettings.Instance.GlobalSpecList = null;
                await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/TotalDefectSummaryPage");
                //To vehicle summary
            }
        }
        async void OnLoad()
        {
            try
            {
                UserDialogs.Instance.ShowLoading("Loading..");
                var DefectDetails = new PostDefectDetailsInlineRepairIP { PK_ID_VEHICLE = PK_ID_VEHICLE, PK_ID_VEH_DEFECT_H = PK_ID_VEH_DEFECT_H };
                var response = await _vDEMServices.PostDefectDetailQG(DefectDetails);

                if (response != null)
                {
                    TB_R_DEFECT_DETAILS DefectDetailsInlineRepair = new TB_R_DEFECT_DETAILS();
                    if (response.returnValue >= 0)
                    {

                        defect_no = response.DEFECT_NO;
                        IsVehicleInOtherShop = !response.IS_VEHICLE_IN_QI;
                        body_No = (string.IsNullOrEmpty(response.BODY_NO) ? "-" : response.BODY_NO) + "/" +
                                  (string.IsNullOrEmpty(response.ASSEMBLY_SEQ_NO) ? "-" : response.ASSEMBLY_SEQ_NO);
                        vin = !string.IsNullOrWhiteSpace(response.SUB_ASSEMBLY_PART_NUMBER) ? response.SUB_ASSEMBLY_PART_NUMBER : response?.VIN;
                        if (!string.IsNullOrWhiteSpace(response.SUB_ASSEMBLY_PART_NUMBER))
                        {
                            vin = response.SUB_ASSEMBLY_PART_NUMBER;
                            VINTEXT = "Sub Assy Part Num";
                        }
                        else
                        {
                            vin = response.VIN;
                            VINTEXT = "VIN";
                        }
                        //assembly_seq_no = response.ASSEMBLY_SEQ_NO;
                        if (!string.IsNullOrWhiteSpace(response.ACTUAL_CONDITION))
                        {
                            IsActualConditionVisible = true;

                        }
                        else
                        {
                            IsActualConditionVisible = false;
                        }
                        ActualSuffixColor = response.ACTUAL_CONDITION;
                        StdSuffixColor = response.SUFFIX_CD + '/' + response.COLOR_CD;
                        suffix_cd = response.SUFFIX_CD + '/' + response.COLOR_CD;
                        process_name = response.PROCESS_NAME;
                        //color_cd = response.COLOR_CD;
                        //defect_description = response.DEFECT_DESCRIPTION;
                        inspection_check_item = response.INSPECTION_CHECK_ITEM;
                        abnormility_condition = response.ABNORMILITY_CONDITION;
                        vehicle_area = response.VEHICLE_AREA;
                        defect_rank = (string.IsNullOrEmpty(response.DEFECT_RANK) ? "-" : response.DEFECT_RANK) + "/" +
                                      (string.IsNullOrEmpty(response.DEFECT_RESP_SHOP) ? "-" : response.DEFECT_RESP_SHOP);
                        //defect_resp_shop = response.DEFECT_RESP_SHOP;
                        defect_catagory = response.DEFECT_CATAGORY;
                        created_by = response.CREATED_BY;
                        DeclarationType = response.DECLARATION_TYPE;
                        if (DeclarationType == 1 || DeclarationType == 2)
                        {
                            defect_description = response.INSPECTION_CHECK_ITEM + " / " + response.ABNORMILITY_CONDITION;
                        }
                        else
                        {
                            defect_description = response.DEFECT_DESCRIPTION;
                        }
                        //defect_photo_path = response.DEFECT_PHOTO_PATH;
                        string dateString = response.CREATED_DATE; // e.g., "16-07-2024 19:10:40"
                        string format = "dd-MM-yyyy HH:mm:ss"; // Format string to match the date string

                        DateTime createdDate;
                        if (DateTime.TryParseExact(dateString, format, null, System.Globalization.DateTimeStyles.None, out createdDate))
                        {
                            // Successfully parsed date
                            // Convert to desired format for display
                            string formattedDate = createdDate.ToString("dd/MM/yyyy hh:mm:ss tt"); // Example format: "16/07/2024 07:10:40 PM"
                            created_date = formattedDate;
                        }
                        else
                        {
                            // Handle parsing error
                            Console.WriteLine("Invalid date format.");
                        }

                        string base64String = response.DEFECT_PHOTO_PATH;

                        if (!string.IsNullOrEmpty(base64String))
                        {
                            try
                            {
                                byte[] imageBytes = Convert.FromBase64String(base64String);
                                DefectPhoto = ImageSource.FromStream(() => new MemoryStream(imageBytes));
                                IsDefectImageVisible = true;
                                NoImageVisible = false;
                            }
                            catch (Exception ex)
                            {
                                // Handle invalid Base64 string error or any exceptions
                                Console.WriteLine($"Error converting Base64 string: {ex.Message}");
                                NoImageVisible = true;
                                IsDefectImageVisible = false;
                            }
                        }
                        else
                        {
                            DefectPhoto = "-";
                            NoImageVisible = true;
                            IsDefectImageVisible = false;
                        }
                        string base64String_Photo_Path = response.PHOTO_PATH;
                        if (!string.IsNullOrEmpty(base64String_Photo_Path))
                        {
                            try
                            {
                                byte[] imageBytes_Photo_Path = Convert.FromBase64String(base64String_Photo_Path);
                                SpecPhoto = ImageSource.FromStream(() => new MemoryStream(imageBytes_Photo_Path));
                                if (DeclarationType == 2)
                                {
                                    IsSpecImageVisible = true;
                                }
                            }
                            catch (Exception ex)
                            {
                                // Handle invalid Base64 string error or any exceptions
                                Console.WriteLine($"Error converting Base64 string: {ex.Message}");
                                IsSpecImageVisible = false;
                            }
                        }
                        else
                        {
                            SpecPhoto = "-";
                            IsSpecImageVisible = false;
                        }
                        spec_condition_label = response.SPEC_CONDITION_LABEL;
                        spec_checkitem_name = response.SPEC_CHECK_ITEM_NAME;
                        spec_condition = response.SPEC_CONDITION;


                        DefectDetailsInlineRepair.PK_ID = 1;
                        DefectDetailsInlineRepair.PK_ID_VEH_DEFECT_H = DefectDetails.PK_ID_VEH_DEFECT_H;
                        DefectDetailsInlineRepair.PK_ID_VEHICLE = DefectDetails.PK_ID_VEHICLE;
                        DefectDetailsInlineRepair.VIN_NO = response.VIN;
                        DefectDetailsInlineRepair.DEFECT_NO = response.DEFECT_NO;
                        DefectDetailsInlineRepair.BODY_ASSY_NO = body_No;
                        DefectDetailsInlineRepair.BODY_NO = response.BODY_NO;
                        DefectDetailsInlineRepair.SUFFIX_COLOR = suffix_cd;
                        DefectDetailsInlineRepair.DECLARED_PROCESS = response.PROCESS_NAME;
                        DefectDetailsInlineRepair.REGISTERED_BY = response.CREATED_BY;
                        DefectDetailsInlineRepair.DATE_TIME = created_date;
                        DefectDetailsInlineRepair.DEFECT_DESCRIPTION = defect_description;
                        DefectDetailsInlineRepair.VEH_AREA = response.VEHICLE_AREA;
                        DefectDetailsInlineRepair.RANK_RESP = defect_rank;
                        DefectDetailsInlineRepair.DEFECT_CATEGORY = response.DEFECT_CATAGORY;
                        DefectDetailsInlineRepair.DEFECT_PHOTO_PATH = response.DEFECT_PHOTO_PATH;
                        DefectDetailsInlineRepair.SUB_ASSEMBLY_PART_NUMBER = response.SUB_ASSEMBLY_PART_NUMBER;
                        DefectDetailsInlineRepair.PK_ID_SUBASSEMBLY = PK_ID_SUBASSEMBLY;
                        DefectDetailsInlineRepair.DECLARATION_TYPE = response.DECLARATION_TYPE;
                        DefectDetailsInlineRepair.PK_ID_CHECKITEM = response.PK_ID_CHECKITEM;
                        DefectDetailsInlineRepair.SPEC_CONDITION = response.SPEC_CONDITION;
                        DefectDetailsInlineRepair.PHOTO_PATH = response.PHOTO_PATH;
                        DefectDetailsInlineRepair.SPEC_CHECK_ITEM_NAME = response.SPEC_CHECK_ITEM_NAME;
                        DefectDetailsInlineRepair.SPEC_CONDITION_LABEL = response.SPEC_CONDITION_LABEL;
                        DefectDetailsInlineRepair.ACTUAL_CONDITION = response.ACTUAL_CONDITION;
                        DefectDetailsInlineRepair.PK_ID_PROCESS = response.PK_ID_PROCESS;
                        DefectDetailsInlineRepair.PK_ID_SUB_ASSY_PART = response.PK_ID_SUB_ASSY_PART;


                        App.Database.SaveDefectDetails(DefectDetailsInlineRepair);

                    }
                    else
                    {
                        await _pageDialogService.DisplayAlertAsync(string.Empty, response.returnMessage, StringResource.OkText);
                    }
                }
                else
                {
                    await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.NetworkIssue, StringResource.OkText);
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Defect Details: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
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
                    App.Database.DeleteDefects();
                    NavigationService.GoBackAsync();
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DefectDetailsViewModel OnCancel: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }
    }
}
