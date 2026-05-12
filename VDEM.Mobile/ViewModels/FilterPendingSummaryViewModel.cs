using Acr.UserDialogs;
using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Linq;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkatenCheckitem;
using VDEM.Mobile.Models;
using VDEM.Mobile.Services;
using VDEM.Mobile.Views;
using Xamarin.Forms;
using static Android.Graphics.ColorSpace;
using Android.Media.Effect;
using Android.AccessibilityServices;

namespace VDEM.Mobile.ViewModels
{
    public class FilterPendingSummaryViewModel : ViewModelBase
    {



        private ObservableCollection<PendingSummaryModel> _lists;
        public ObservableCollection<PendingSummaryModel> Lists
        {
            get => _lists;
            set => SetProperty(ref _lists, value);
        }

        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }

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
        private bool _isSubmitVisible;
        public bool IsSubmitVisible
        {
            get { return _isSubmitVisible; }
            set { SetProperty(ref _isSubmitVisible, value); }
        }
        private bool _isExitVisible;
        public bool IsExitVisible
        {
            get { return _isExitVisible; }
            set { SetProperty(ref _isExitVisible, value); }
        }

        private string _bodyOrSubPart;
        public string BodyOrSubPart
        {
            get { return _bodyOrSubPart; }
            set { SetProperty(ref _bodyOrSubPart, value); }
        }

        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        private ObservableCollection<PendingSummaryModel> _filteredPendingSummaryList;
        public ObservableCollection<PendingSummaryModel> FilteredPendingSummaryList
        {
            get { return _filteredPendingSummaryList; }
            set { SetProperty(ref _filteredPendingSummaryList, value); }
        }

        private string _processCode;
        public string ProcessCode
        {
            get { return _processCode; }
            set { SetProperty(ref _processCode, value); }
        }
        private string _pageTitle;
        public string PageTitle
        {
            get { return _pageTitle; }
            set { _pageTitle = value; }
        }
        private string _pendingSummaryTitle;
        public string PendingSummaryTitle
        {
            get { return _pendingSummaryTitle; }
            set { SetProperty(ref _pendingSummaryTitle, value); }
        }

        private bool _isPendingErrorMsgVisible;
        public bool IsPendingErrorMsgVisible
        {
            get { return _isPendingErrorMsgVisible; }
            set { SetProperty(ref _isPendingErrorMsgVisible, value); }
        }
        private bool _isPendingListVisible;
        public bool IsPendingListVisible
        {
            get { return _isPendingListVisible; }
            set { SetProperty(ref _isPendingListVisible, value); }
        }

        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        private ObservableCollection<PendingSummaryModel> _pendingSummaryCollection;
        public ObservableCollection<PendingSummaryModel> PendingSummaryCollection
        {
            get { return _pendingSummaryCollection; }
            set { SetProperty(ref _pendingSummaryCollection, value); }
        }


        public ICommand CancelCommand { get; }

        public ICommand VehicleInfoCommand { get; }

        public ICommand StartCommend { get; }

        public ICommand StartDeclaration { get; }

        public ICommand StartDetail { get; }

        public ICommand ItemTapped { get; set; }


        public FilterPendingSummaryViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            CanExecute = true;
            GlobalSettings.Instance.IsDeclaration = false;
            ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            CancelCommand = new DelegateCommand(() => OnCancel()).ObservesCanExecute(() => CanExecute);
            VehicleInfoCommand = new DelegateCommand(OnVehicleInfo).ObservesCanExecute(() => CanExecute);
            StartCommend = new DelegateCommand(OnStart).ObservesCanExecute(() => CanExecute);
            StartDeclaration = new DelegateCommand(OnDeclaration).ObservesCanExecute(() => CanExecute);
            PageTitle = "Pending List" + " - " + App.Database.Get_CriticalPartData()?.BODY_NO; 
            PendingSummaryTitle = GlobalSettings.Instance.IsLineScanned == true ? GlobalSettings.Instance.GlobalLineName + " - Pending Summary" : (GlobalSettings.Instance.IsProcessScanned == true ? GlobalSettings.Instance.GlobalProcessName + " - Pending Summary" : GlobalSettings.Instance.GlobalGroupName + " - Pending Summary");

            StartDetail = new DelegateCommand(StartInspection).ObservesCanExecute(() => CanExecute);

            ItemTapped = new DelegateCommand<PendingSummaryModel>(ItemClickAction).ObservesCanExecute(() => CanExecute);
            /* if (GlobalSettings.Instance.IsSubAssyLine)
             {
                 BodyOrSubPart = "SubPart";
             }
             else
             {
                 BodyOrSubPart = "Body";
             }*/
       
        }

        public async override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            await OnLoad();
        }

        private async Task OnLoad()
        {
            try
            {
                UserDialogs.Instance.ShowLoading("Loading..");

                var filteredpendingSummaryList = await Task.Run(() =>
                {
                    var list = App.Database.GetFilteredPendingSummary();
                    var mapped = new List<PendingSummaryModel>();

                    foreach (var defect in list)
                    {
                        mapped.Add(new PendingSummaryModel
                        {
                            INSPECTION_CHECK_ITEM = defect.INSPECTION_CHECK_ITEM,
                            VEHICLE_AREA = defect.VEHICLE_AREA,
                            PROCESS_NAME = defect.PROCESS_NAME,
                            PROCESS_CODE = defect.PROCESS_CODE,
                            IS_MANDATORY = defect.IS_MANDATORY,
                            REASON = defect.REASON,
                            BODY_NO = GlobalSettings.Instance.IsSubAssyLine 
                                        ? defect.SUB_ASSEMBLY_PART_NUMBER
                                        : defect.BODY_NO,
                            VIN_NO = defect.VIN_NO,
                            PK_ID_VEHICLE_AREA = defect.PK_ID_VEHICLE_AREA,
                            PK_ID_SPEC_CHECK_ITEM = defect.PK_ID_SPEC_CHECK_ITEM,
                            PK_ID_PROCESS = defect.PK_ID_PROCESS,
                            PK_ID_VEH_DEFECT_H = defect.PK_ID_VEH_DEFECT_H,
                            SUB_ASSEMBLY_PART_NUMBER = defect.SUB_ASSEMBLY_PART_NUMBER,
                            PK_ID_INSPECTION_CHECK_ITEM = defect.PK_ID_INSPECTION_CHECK_ITEM,
                            DECLARATION_TYPE = defect.DECLARATION_TYPE,
                            PK_ID_PROBLEM_SRC = defect.PK_ID_PROBLEM_SRC,
                            PK_ID_ABNORMAL_CONDITIONS = defect.PK_ID_ABNORMAL_CONDITIONS,
                            SPEC_FAMILY_DEFECT = defect.SPEC_FAMILY_DEFECT,
                            PK_ID_SPEC_CHECK_ITEM_MAP = defect.PK_ID_SPEC_CHECK_ITEM_MAP,
                            PK_ID_SUBPART = defect.PK_ID_SUBPART,
                            PHOTO_PATH = defect.PHOTO_PATH,
                            PK_ID_SUBASSEMBLY = defect.PK_ID_SUBASSEMBLY,
                            APPLICABLE_SCHEDULE_ID = defect.APPLICABLE_SCHEDULE_ID,
                            IS_MOBILE_SYNC_APPLICABLE = defect.IS_MOBILE_SYNC_APPLICABLE,
                            SCHEDULE_YEAR = defect.SCHEDULE_YEAR,
                            SCHEDULE_SEQUENCE = defect.SCHEDULE_SEQUENCE
                        });
                    }

                    return mapped;
                });

                FilteredPendingSummaryList = new ObservableCollection<PendingSummaryModel>(filteredpendingSummaryList);

                if (FilteredPendingSummaryList.Count > 0)
                {
                    IsPendingErrorMsgVisible = false;
                    IsPendingListVisible = true;
                }
                else
                {
                    IsPendingErrorMsgVisible = true;
                    IsPendingListVisible = false;
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("OnLoad: " + ex.Message, ex.Source,
                    GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }



        private async void ItemClickAction(PendingSummaryModel model)
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    if (model.SPEC_FAMILY_DEFECT == 1)
                    {
                        await Application.Current.MainPage.DisplayAlert(
                                  "Error",
                                  "This item requires family validation, but the base value is missing.",
                                  "OK");
                        return;
                    }
                    App.Database.DeletePendingSelectedItems();
                    // Save the selected item in the database
                    TB_M_PENDING_SELECTED pendingSelected = new TB_M_PENDING_SELECTED
                    {
                        INSPECTION_CHECK_ITEM = model.INSPECTION_CHECK_ITEM,
                        VEHICLE_AREA = model.VEHICLE_AREA,
                        PROCESS_NAME = model.PROCESS_NAME,
                        PROCESS_CODE = model.PROCESS_CODE,
                        IS_MANDATORY = model.IS_MANDATORY,  
                        REASON = model.REASON,
                        BODY_NO = GlobalSettings.Instance.IsSubAssyLine || model.DECLARATION_TYPE == 11
                                    ? model.SUB_ASSEMBLY_PART_NUMBER
                                    : model.BODY_NO,
                        VIN_NO = model.VIN_NO,
                        PK_ID_VEHICLE_AREA = model.PK_ID_VEHICLE_AREA,
                        PK_ID_SPEC_CHECK_ITEM = model.PK_ID_SPEC_CHECK_ITEM,
                        PK_ID_PROCESS = model.PK_ID_PROCESS,
                        PK_ID_VEH_DEFECT_H = model.PK_ID_VEH_DEFECT_H,
                        SUB_ASSEMBLY_PART_NUMBER = model.SUB_ASSEMBLY_PART_NUMBER,
                        PK_ID_INSPECTION_CHECK_ITEM = model.PK_ID_INSPECTION_CHECK_ITEM,
                        DECLARATION_TYPE = model.DECLARATION_TYPE,
                        PK_ID_PROBLEM_SRC = model.PK_ID_PROBLEM_SRC,
                        PK_ID_ABNORMAL_CONDITIONS = model.PK_ID_ABNORMAL_CONDITIONS,
                        SPEC_FAMILY_DEFECT = model.SPEC_FAMILY_DEFECT,
                        PK_ID_SPEC_CHECK_ITEM_MAP = model.PK_ID_SPEC_CHECK_ITEM_MAP,
                        PK_ID_SUBPART = model.PK_ID_SUBPART,
                        PHOTO_PATH = model.PHOTO_PATH,
                        PK_ID_SUBASSEMBLY = model.PK_ID_SUBASSEMBLY,
                        APPLICABLE_SCHEDULE_ID = model.APPLICABLE_SCHEDULE_ID,
                        IS_MOBILE_SYNC_APPLICABLE = model.IS_MOBILE_SYNC_APPLICABLE,
                        SCHEDULE_YEAR = model.SCHEDULE_YEAR,
                        SCHEDULE_SEQUENCE = model.SCHEDULE_SEQUENCE

                    };


                    var IS_Mobile_Sync_Pending = App.Database.CheckScheduleSyncStatus(pendingSelected.APPLICABLE_SCHEDULE_ID);
                    GlobalSettings.Instance.Is_Mobile_NotSynced = IS_Mobile_Sync_Pending;
                    App.Database.SaveSelectedItem(pendingSelected);
                    
                    // Update the GlobalProcessCode with the model's process code
                    GlobalSettings.Instance.GlobalProcessCode = model.PROCESS_CODE;
                    GlobalSettings.Instance.QgPendingAreaId = model.PK_ID_VEHICLE_AREA;
                    GlobalSettings.Instance.QgPendingSpecId = model.PK_ID_SPEC_CHECK_ITEM_MAP;


                    if (pendingSelected.DECLARATION_TYPE == 8)
                    {
                        if (GlobalSettings.Instance.Is_Mobile_NotSynced)
                        {
                            await Application.Current.MainPage.DisplayAlert(
                            "Notice",
                            "This item cannot be accessed yet. Scheduled mobile sync time has not been reached.",
                            "OK"
                        );
                            await NavigationService.NavigateAsync("PendingSummaryPage");
                        }
                        var henkatenCheckitemIP = new GetHenkatenCheckitemIP
                        {
                            userId = GlobalSettings.Instance.GlobalUserID,
                            processCode = GlobalSettings.Instance.GlobalProcessCode,
                            deviceId = GlobalSettings.Instance.Device_ID,
                            source = "mobile",
                            processID = Convert.ToInt32(pendingSelected.PK_ID_PROCESS),
                            isSubAssy = GlobalSettings.Instance.IsSubAssyLine,
                            vehicleVIN = GlobalSettings.Instance.IsSubAssyLine
                            ? GlobalSettings.Instance.GlobalSubAssyPart
                            : GlobalSettings.Instance.GlobalVehicleVIN
                        };

                        var response = await _vDEMServices.GetHenkatenCheckitem(henkatenCheckitemIP);
                        if (response != null && response.tB_M_CRITICAL_CHECKITEMS.Count > 0)
                        {
                            if (response.returnValue >= 0)
                            {
                                App.Database.DeleteCheckitem();

                                
                                    var checkitemList = new ObservableCollection<CriticalCheckitemModel>();

                                    // Filter checkitems based on PK_ID_INSPECTION_CHECK_ITEM and PK_ID_PROCESS
                                    var filteredCheckitems = response.tB_M_CRITICAL_CHECKITEMS
                                        .Where(defect => defect.PK_ID_CHECKITEM == pendingSelected.PK_ID_INSPECTION_CHECK_ITEM
                                                      && defect.PK_ID_PROCESS == pendingSelected.PK_ID_PROCESS)
                                        .ToList();

                                    foreach (var defect in filteredCheckitems)
                                    {
                                        App.Database.SaveCheckitem(defect);
                                        checkitemList.Add(new CriticalCheckitemModel
                                        {
                                            PK_ID_HENKATEN = defect.PK_ID_HENKATEN,
                                            HENKATEN_NAME = defect.HENKATEN_NAME,
                                            PK_ID_CHECKITEM = defect.PK_ID_CHECKITEM,
                                            CHECKITEM_NAME = defect.CHECKITEM_NAME,
                                            PK_ID_ABNORMAL_CONDITION = defect.PK_ID_ABNORMAL_CONDITION,
                                            ABNORMAL_CONDITION = defect.ABNORMAL_CONDITION,
                                            PK_ID_PROBLEM_SOURCE = defect.PK_ID_PROBLEM_SOURCE,
                                            PK_ID_PROCESS = defect.PK_ID_PROCESS,
                                            PROCESS_NAME = defect.PROCESS_NAME,
                                            PK_ID_CHEKITEM_GR_ABR_CON = defect.PK_ID_CHEKITEM_GR_ABR_CON,
                                            PK_ID_AREA = defect.PK_ID_AREA,
                                            PK_ID_DEFECT_PRIORITY = defect.PK_ID_DEFECT_PRIORITY,
                                        });
                                    }

                                    var nap = new NavigationParameters
                                            {
                                                { "CheckitemList", checkitemList }
                                            };

                                    await NavigationService.NavigateAsync("HenkatenCheckItemPage", nap);
                                }
                            
                        }
                    }

                    else if (pendingSelected.DECLARATION_TYPE == 11)
                    {
                        IsExitVisible = false;
                        IsSubmitVisible = true;
                        var nps = new NavigationParameters
                                    {
                                        { "isMarriageProcessCompleted", true },
                                        { "subAssyPartID", new List<int> { Convert.ToInt32(pendingSelected.PK_ID_SUBPART) } },
                                        { "IsPending","IsPending"}
                                    };

                        await NavigationService.NavigateAsync("SubAssemblyMarriagePage", nps);
                    }
                    else 
                    {
                        if(pendingSelected.DECLARATION_TYPE == 5 && pendingSelected.PK_ID_VEHICLE_AREA <= 0)
                        {
                            if ( App.Database.GetMarriageItems().Count > 0)
                            {
                                IsExitVisible = true; 
                                IsSubmitVisible = false;
                                NavigationParameters np = new NavigationParameters();
                                np.Add("isMarriageProcessCompleted", false);
                                await NavigationService.NavigateAsync("SubAssemblyMarriagePage", np);
                            }
                            else
                            {
                                NavigationParameters np = new NavigationParameters();
                                np.Add("Pending_Detail", pendingSelected);
                                await NavigationService.NavigateAsync("CheckListPage", np);
                            }
                        }
                        else
                        {
                            NavigationParameters np = new NavigationParameters();
                            np.Add("Pending_Detail", pendingSelected);
                            await NavigationService.NavigateAsync("CheckListPage", np);
                        }
                            
                    }

                    
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("ItemClickAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }


        private void StartInspection()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    NavigationService.NavigateAsync("VehicleScanPage");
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

        private void OnStart()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    NavigationService.NavigateAsync("VehicleScanPage");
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

        private void OnDeclaration()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    GlobalSettings.Instance.IsDeclaration = true;
                    GlobalSettings.Instance.IsSingleDefectAddition = true;
                    NavigationService.NavigateAsync("ProcessSelectionPage");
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

        public void OnVehicleInfo()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    GlobalSettings.Instance.isVehicleInfo = true;
                    NavigationService.NavigateAsync("VehicleScanPage");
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

        public void OnCancel()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                  
                    NavigationService.NavigateAsync("PendingSummaryPage");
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








    }
}
