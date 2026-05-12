using Acr.UserDialogs;
using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Linq;
using VDEM.Lib.Interface.PendingSummaryDetail;
using VDEM.Mobile.Models;
using VDEM.Mobile.Services;
using VDEM.Mobile.Views;


namespace VDEM.Mobile.ViewModels
{
    public class PendingSummaryViewModel : ViewModelBase
    {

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
        private string _bodyOrSubPart;
        public string BodyOrSubPart
        {
            get { return _bodyOrSubPart; }
            set { SetProperty(ref _bodyOrSubPart, value); }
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
        private ObservableCollection<PendingSummaryModel> _pendingSummaryList;
        public ObservableCollection<PendingSummaryModel> PendingSummaryList
        {
            get { return _pendingSummaryList; }
            set { SetProperty(ref _pendingSummaryList, value); }
        }
        private bool _isRefreshing;
        public bool IsRefreshing
        {
            get => _isRefreshing;
            set => SetProperty(ref _isRefreshing, value);
        }

        public ICommand CancelCommand { get; }
        public ICommand VehicleInfoCommand { get; }
        public ICommand StartCommend { get; }
        public ICommand StartDeclaration { get; }
        public ICommand StartDetail { get; }
        public ICommand ItemTapped { get; set; }
        public ICommand TotalPendingTapped { get; }
        public ICommand RefreshCommand { get; }


        public PendingSummaryViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            CanExecute = true;
            PageTitle = "Pending List" + " " + GlobalSettings.Instance.PageTitle;
            PendingSummaryTitle = GlobalSettings.Instance.IsLineScanned == true ? GlobalSettings.Instance.GlobalLineName + " - Pending Summary" : (GlobalSettings.Instance.IsProcessScanned == true ? GlobalSettings.Instance.GlobalProcessName + " - Pending Summary" : GlobalSettings.Instance.GlobalGroupName + " - Pending Summary");
            GlobalSettings.Instance.IsDeclaration = false;
            PendingSummaryList = new ObservableCollection<PendingSummaryModel>();
            ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            CancelCommand = new DelegateCommand(() => OnCancel()).ObservesCanExecute(() => CanExecute);
            VehicleInfoCommand = new DelegateCommand(OnVehicleInfo).ObservesCanExecute(() => CanExecute);
            StartCommend = new DelegateCommand(OnStart).ObservesCanExecute(() => CanExecute);
            StartDeclaration = new DelegateCommand(OnDeclaration).ObservesCanExecute(() => CanExecute);
            TotalPendingTapped = new DelegateCommand(OnPendingSummaryTapped).ObservesCanExecute(() => CanExecute);
            StartDetail = new DelegateCommand(StartInspection).ObservesCanExecute(() => CanExecute);
            RefreshCommand = new DelegateCommand(OnRefresh);
            ItemTapped = new DelegateCommand<PendingSummaryModel>(ItemClickAction).ObservesCanExecute(() => CanExecute);
        }

        public async override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            await Task.Run(() => OnLoad());
        }

        async Task OnLoad()
        {
            try
            {
                UserDialogs.Instance.ShowLoading("Loading..");
                var pendingSummaryDetailIP = new GetPendingSummaryDetailIP
                {
                    userId = GlobalSettings.Instance.GlobalUserID,
                    processCode = GlobalSettings.Instance.GlobalProcessCode,
                    deviceId = GlobalSettings.Instance.Device_ID,
                    source = "mobile"
                };

                // Set the ID based on scanning type (Line, Group, or Process)
                if (GlobalSettings.Instance.IsLineScanned)
                {
                    pendingSummaryDetailIP.lineID = Convert.ToInt32(App.Database.GetAllLineQRCode(GlobalSettings.Instance.GlobalLineCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }
                else if (GlobalSettings.Instance.IsGroupScanned)
                {
                    pendingSummaryDetailIP.groupID = Convert.ToInt32(App.Database.GetAllGroupQRCode(GlobalSettings.Instance.GlobalGroupCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }
                else
                {
                    pendingSummaryDetailIP.processID = Convert.ToInt32(App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }

                // Include sub-assembly flag
                pendingSummaryDetailIP.isSubAssy = GlobalSettings.Instance.IsSubAssyLine;
                pendingSummaryDetailIP.SyncDataExpiryDays = GlobalSettings.Instance.SyncDataExpiryDays;

                // Call the service to fetch pending summary details
                var response = await _vDEMServices.GetPendingSummaryDetail(pendingSummaryDetailIP);

                if (response != null && response.returnValue >= 0)
                {
                    // Clear previous pending summary data
                    App.Database.DeletePendingSummary();

                    if (response.tB_M_PENDING_SUMMARY != null && response.tB_M_PENDING_SUMMARY.Count > 0)
                    {
                        var pendingSummaryTempList = new List<PendingSummaryModel>();

                        // Separate declaration type 8 and others
                        var declarationType8List = response.tB_M_PENDING_SUMMARY
                            .Where(defect => defect.DECLARATION_TYPE == 8)
                            .ToList();

                        var otherDeclarationsList = response.tB_M_PENDING_SUMMARY
                            .Where(defect => defect.DECLARATION_TYPE != 8)
                            .ToList();

                        // Remove duplicates for declaration type 8
                        var filteredDeclarationType8List = declarationType8List
                            .GroupBy(p => new
                            {
                                p.PK_ID_INSPECTION_CHECK_ITEM,
                                p.PK_ID_VEHICLE_AREA,
                                p.PK_ID_PROCESS,
                                p.PROCESS_CODE,
                                p.BODY_NO,
                                p.VIN_NO,
                                p.PK_ID_PROBLEM_SRC,
                                p.PK_ID_SUBASSEMBLY,
                                p.PK_ID_SPEC_CHECK_ITEM,
                                p.DECLARATION_TYPE,
                                p.PK_ID_SUBPART,
                                p.PK_ID_SPEC_CHECK_ITEM_MAP


                            })
                            .Select(g => g.First())
                            .ToList();

                        var filteredotherDeclarationsList = otherDeclarationsList
                            .GroupBy(p => new
                            {
                                p.PK_ID_INSPECTION_CHECK_ITEM,
                                p.PK_ID_VEHICLE_AREA,
                                p.PK_ID_PROCESS,
                                p.PROCESS_CODE,
                                p.BODY_NO,
                                p.VIN_NO,
                                p.PK_ID_PROBLEM_SRC,
                                p.PK_ID_SUBASSEMBLY,
                                p.PK_ID_SPEC_CHECK_ITEM,
                                p.DECLARATION_TYPE,
                                p.PK_ID_SUBPART,
                                p.PK_ID_SPEC_CHECK_ITEM_MAP


                            })
                            .Select(g => g.First())
                            .ToList();

                        App.Database.SavePending_SummaryBulk(filteredDeclarationType8List);
                        foreach (var defect in filteredDeclarationType8List)
                        {

                            var pendingSummary = new PendingSummaryModel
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
                                SUB_ASSEMBLY_PART_NUMBER = defect.SUB_ASSEMBLY_PART_NUMBER,
                                PK_ID_VEHICLE_AREA = defect.PK_ID_VEHICLE_AREA,
                                PK_ID_SPEC_CHECK_ITEM = defect.PK_ID_SPEC_CHECK_ITEM,
                                PK_ID_PROCESS = defect.PK_ID_PROCESS,
                                PK_ID_VEH_DEFECT_H = defect.PK_ID_VEH_DEFECT_H,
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
                            };

                            pendingSummaryTempList.Add(pendingSummary);
                        }
                        App.Database.SavePending_SummaryBulk(filteredotherDeclarationsList);
                        foreach (var defect in filteredotherDeclarationsList)
                        {

                            var pendingSummary = new PendingSummaryModel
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
                                SUB_ASSEMBLY_PART_NUMBER = defect.SUB_ASSEMBLY_PART_NUMBER,
                                PK_ID_VEHICLE_AREA = defect.PK_ID_VEHICLE_AREA,
                                PK_ID_SPEC_CHECK_ITEM = defect.PK_ID_SPEC_CHECK_ITEM,
                                PK_ID_PROCESS = defect.PK_ID_PROCESS,
                                PK_ID_VEH_DEFECT_H = defect.PK_ID_VEH_DEFECT_H,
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


                            };

                            pendingSummaryTempList.Add(pendingSummary);
                        }

                        PendingSummaryList = new ObservableCollection<PendingSummaryModel>(pendingSummaryTempList);

                    }

                    if (PendingSummaryList.Count > 0)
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
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("OnLoad: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }





        private async void OnPendingSummaryTapped()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();
                    await NavigationService.NavigateAsync("TotalPendingSummaryPage");
                }
            }
            catch (Exception ex)
            {
                // optionally log ex
            }
            finally
            {
                CanExecute = true;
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
                    UserDialogs.Instance.ShowLoading();
                    GlobalSettings.Instance.GlobalProcessCode = model.PROCESS_CODE;
                    NavigationParameters np = new NavigationParameters();
                    np.Add("Pending_Detail", model);
                    await NavigationService.NavigateAsync("VehicleScanPage", np);
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("ItemClickAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
            }
        }

        private async void StartInspection()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();
                    await NavigationService.NavigateAsync("VehicleScanPage");
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Vehicle Inspection Summary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();

            }
        }

        private async void OnStart()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();
                    await NavigationService.NavigateAsync("VehicleScanPage");
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Vehicle Inspection Summary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();

            }
        }

        private async void OnDeclaration()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();
                    GlobalSettings.Instance.IsDeclaration = true;
                    GlobalSettings.Instance.IsSingleDefectAddition = true;
                    await NavigationService.NavigateAsync("ProcessSelectionPage");
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Vehicle Inspection Summary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();

            }
        }

        public async void OnVehicleInfo()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();
                    GlobalSettings.Instance.isVehicleInfo = true;
                    await NavigationService.NavigateAsync("VehicleScanPage");
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Vehicle Inspection Summary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();

            }
        }

        public async void OnCancel()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();
                    await NavigationService.NavigateAsync("../FunctionSelectionPage");
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Vehicle Inspection Summary: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();

            }
        }
        private async void OnRefresh()
        {
            try
            {
                IsRefreshing = true;
                await Task.Delay(200);
                OnLoad();
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("OnRefresh: " + ex.Message, ex.Source, "");
            }
            finally
            {
                IsRefreshing = false;
            }
        }
    }
}
