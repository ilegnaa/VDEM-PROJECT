using Acr.UserDialogs;
using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.AbnormalityConditionMaster;
using VDEM.Lib.Interface.DefectDetails;
using VDEM.Lib.Interface.VehicleInspection;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.Views;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;

namespace VDEM.Mobile.ViewModels
{
    public class HenkatenCheckItemVM : ViewModelBase
    {
        #region Properties
        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }
        private string _userID;
        public string UserID
        {
            get => _userID;
            set => SetProperty(ref _userID, value);
        }

        private DateTime _date = DateTime.Now;
        public DateTime Date => _date;

        private string _shiftName;
        public string ShiftName
        {
            get => _shiftName;
            set => SetProperty(ref _shiftName, value);
        }

        private decimal _henkatenId;
        public decimal henkatenId
        {
            get => _henkatenId;
            set => SetProperty(ref _henkatenId, value);
        }
        private string _henkatenPage;
        public string HenkatenPage
        {
            get => _henkatenPage;
            set => SetProperty(ref _henkatenPage, value);
        }

        private string _userName;
        public string UserName
        {
            get => _userName;
            set => SetProperty(ref _userName, value);
        }

        private string _vehicleNumber;
        public string VehicleNumber
        {
            get => _vehicleNumber;
            set => SetProperty(ref _vehicleNumber, value);
        }

        private string _processName;
        public string ProcessName
        {
            get => _processName;
            set => SetProperty(ref _processName, value);
        }

        private ObservableCollection<CriticalCheckitemModel> _checkListCollection;
        public ObservableCollection<CriticalCheckitemModel> CheckListCollection
        {
            get => _checkListCollection;
            set => SetProperty(ref _checkListCollection, value);
        }

        private int _entryCount;
        public int EntryCount
        {
            get => _entryCount;
            set => SetProperty(ref _entryCount, value);
        }

        private bool _canExecute;
        public bool CanExecute
        {
            get => _canExecute;
            set => SetProperty(ref _canExecute, value);
        }

        #endregion

        #region Commands
        public ICommand CancelCommand { get; private set; }
        public ICommand ItemTapped { get; private set; }
        public ICommand SkipTapped { get; private set; }
        public ICommand InspecCompleteCommand { get; set; }
        public ICommand ImageEditCommand { get; set; }
        #endregion

        #region Constructor
        public HenkatenCheckItemVM(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            EntryCount = GlobalSettings.Instance.GlobalVehicleEntry;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            UserName = GlobalSettings.Instance.GlobalUserID;
            CanExecute = true;
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            VehicleNumber = string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalManualCode) ||
                            GlobalSettings.Instance.GlobalManualCode.Trim() == "#"
                ? $"{GlobalSettings.Instance.GlobalVehicleBodyNo} - {GlobalSettings.Instance.GlobalVehicleSuffix} - "
                : $"{GlobalSettings.Instance.GlobalVehicleBodyNo} - {GlobalSettings.Instance.GlobalVehicleSuffix}{GlobalSettings.Instance.GlobalManualCode} - ";

            ProcessName = $"{GlobalSettings.Instance.GlobalProcessCode} {GlobalSettings.Instance.GlobalProcessName}";
            CancelCommand = new DelegateCommand(() =>  CancelCommandAction()).ObservesCanExecute(() => CanExecute);
            ItemTapped = new DelegateCommand<CriticalCheckitemModel>(OnCheckitemTapped).ObservesCanExecute(() => CanExecute);
            SkipTapped = new DelegateCommand(OnSkipTapped).ObservesCanExecute(() => CanExecute);
            InspecCompleteCommand = new DelegateCommand(async () => await InspecComplete()).ObservesCanExecute(() => CanExecute);
            ImageEditCommand = new DelegateCommand<CriticalCheckitemModel>(async (x) => await ImageEditAction(x)).ObservesCanExecute(() => CanExecute);

            GlobalSettings.Instance.IsHenkatenCriticalCheckitem = true;
        }
        #endregion

        #region Methods

        public void CancelCommandAction()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                     NavigationService.GoBackAsync();
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log($"HomeCommandAction: {ex.Message}", ex.Source, $"{GlobalSettings.Instance.GlobalUserID}-{GlobalSettings.Instance.GlobalProcessCode}");
            }
            finally
            {
                CanExecute = true;
            }
        }





        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            try
            {
                UserDialogs.Instance.ShowLoading();
                base.OnNavigatedTo(parameters);
                var pendingdefect = App.Database.GetPendingSelectedData();
                if (parameters.ContainsKey("HenkatenPage"))
                {
                    HenkatenPage = parameters.GetValue<string>("HenkatenPage");

                }
                if (parameters.ContainsKey("CheckitemList"))
                {
                    var passedList = parameters.GetValue<ObservableCollection<CriticalCheckitemModel>>("CheckitemList");

                    if (pendingdefect != null && pendingdefect.DECLARATION_TYPE == 5 && pendingdefect.PK_ID_VEHICLE_AREA > 0 )
                    {
                        var filteredItems = passedList
                            .Where(item => item.PK_ID_AREA == pendingdefect.PK_ID_VEHICLE_AREA)
                            .Select(item =>
                            {
                                var priorityDetails = App.Database.GetPriorityDetails(item.PK_ID_CHECKITEM);

                                var priorityId = priorityDetails.PriorityId;
                                var priorityImage = DependencyService.Get<IAccessFileService>()
                                    .RetriveFile(App.Database.Get_PriorityForCheckItem(priorityId));
                                var imageAsByte = DependencyService.Get<IAccessFileService>().RetriveFileAsBytes(priorityDetails.PhotoPath);
                                var checkItemOriginalImage = DependencyService.Get<IAccessFileService>().RetriveFile(priorityDetails.PhotoPath);
                                var areaId = App.Database.GetAreaId(item.PK_ID_CHECKITEM);
                                var getExistingDefects = App.Database.Get_AreaInspecDefects(areaId);
                                var defectCheckItemIds = getExistingDefects
                                    .SelectMany(defect => App.Database.Get_InspCheckIds_BasedOnAbnormalCondition(defect.PK_ID_CHEKITEM_GR_ABR_CON))
                                    .ToList();

                                var passedItem = passedList.FirstOrDefault(x => x.PK_ID_CHECKITEM == item.PK_ID_CHECKITEM);
                                if (parameters.ContainsKey("HenkatenPage"))
                                {
                                    passedItem.PK_ID_HENKATEN = parameters.GetValue<decimal>("HenkatenId");
                                    henkatenId = parameters.GetValue<decimal>("HenkatenId");
                                    HenkatenPage = parameters.GetValue<string>("HenkatenPage");

                                }
                                henkatenId = passedItem.PK_ID_HENKATEN;

                                var CHECKITEMBGCOLOR = defectCheckItemIds.Contains(item.PK_ID_CHECKITEM)
                                    ? Color.FromHex(StringResource.DefectHighlight)
                                    : (passedItem != null && passedItem.PK_ID_HENKATEN == 0 ? Color.FromHex("#FFC000") : Color.FromHex("#5dc4fc"));

                                var checkItem = new CriticalCheckitemModel
                                {
                                    PROCESS_NAME = item.PROCESS_NAME,
                                    CHECKITEM_NAME = item.CHECKITEM_NAME,
                                    PK_ID_CHECKITEM = item.PK_ID_CHECKITEM,
                                    PK_ID_PROCESS = item.PK_ID_PROCESS,
                                    PK_ID_PROBLEM_SOURCE = item.PK_ID_PROBLEM_SOURCE,
                                    PRIORITY_IMAGE = priorityImage,
                                    PK_ID_AREA = areaId,
                                    CHECKITEMBGCOLOR = CHECKITEMBGCOLOR,
                                    IsImage = priorityDetails.IsPhotogrid,
                                    ImageasByte = imageAsByte,
                                    CheckItemOriginalImage = checkItemOriginalImage
                                };

                                if (checkItem.CheckItemImage == null)
                                    checkItem.CheckItemImage = checkItem.CheckItemOriginalImage;

                                if (checkItem.IsImage)
                                {
                                    var zones = App.Database.Fetch_Zones(checkItem.PK_ID_CHECKITEM);
                                    foreach (var z in zones)
                                    {
                                        var zone1 = new Zone1
                                        {
                                            ZoneId = z.PK_ID_ZONE,
                                            ZoneSeq = z.ROW_SEQUENCE,
                                            ZoneRatio = z.ROW_RATIO,
                                            ZoneName = App.Database.Fetch_ZoneName(z.PK_ID_ZONE)
                                        };
                                        checkItem.ZonesList.Add(zone1);
                                    }
                                }
                                return checkItem;
                            });

                        if (!filteredItems.Any())
                        {
                            NavigationService.NavigateAsync("VehicleInspectionCheckPage");
                            return;
                        }

                        CheckListCollection = new ObservableCollection<CriticalCheckitemModel>(filteredItems);
                    }
                    else
                    {
                        var groupedItems = passedList
                            .GroupBy(item => new { item.CHECKITEM_NAME, item.PK_ID_PROBLEM_SOURCE })
                            .Select(group => group.First())
                            .Select(item =>
                            {

                                decimal priorityId = 0;
                                decimal areaId = 0;
                                ImageSource priorityImage = null;
                                var priorityDetails = App.Database.GetPriorityDetails(item.PK_ID_CHECKITEM);


                                if (pendingdefect != null && pendingdefect.DECLARATION_TYPE == 8 && HenkatenPage != "HenkatenPage")
                                {
                                    priorityId = item.PK_ID_DEFECT_PRIORITY;
                                    areaId = item.PK_ID_AREA;
                                }
                                else
                                {
                                    priorityId = priorityDetails.PriorityId;
                                    areaId = App.Database.GetAreaId(item.PK_ID_CHECKITEM);
                                }


                                if (priorityId > 0)
                                {
                                   
                                    string filePath = App.Database.Get_PriorityForCheckItem(priorityId); 
                                    if (!string.IsNullOrEmpty(filePath))
                                    {
                                        priorityImage = DependencyService.Get<IAccessFileService>()?.RetriveFile(filePath);
                                    }
                                }



                                var imageAsByte = DependencyService.Get<IAccessFileService>().RetriveFileAsBytes(priorityDetails.PhotoPath);
                                var checkItemOriginalImage = DependencyService.Get<IAccessFileService>().RetriveFile(priorityDetails.PhotoPath);
                                var getExistingDefects = App.Database.Get_AreaInspecDefects(areaId);
                                var defectCheckItemIds = getExistingDefects
                                    .SelectMany(defect => App.Database.Get_InspCheckIds_BasedOnAbnormalCondition(defect.PK_ID_CHEKITEM_GR_ABR_CON))
                                    .ToList();
                                var passedItem = passedList.FirstOrDefault(x => x.PK_ID_CHECKITEM == item.PK_ID_CHECKITEM);
                                henkatenId = passedItem.PK_ID_HENKATEN;
                                if (parameters.ContainsKey("HenkatenPage"))
                                {
                                    passedItem.PK_ID_HENKATEN = parameters.GetValue<decimal>("HenkatenId");
                                    henkatenId = parameters.GetValue<decimal>("HenkatenId");
                                }
                                var CHECKITEMBGCOLOR = defectCheckItemIds.Contains(item.PK_ID_CHECKITEM)
                                    ? Color.FromHex(StringResource.DefectHighlight)
                                    : (passedItem != null && passedItem.PK_ID_HENKATEN == 0 ? Color.FromHex("#FFC000") : Color.FromHex("#5dc4fc"));


                                var checkItem = new CriticalCheckitemModel
                                {
                                    PROCESS_NAME = item.PROCESS_NAME,
                                    CHECKITEM_NAME = item.CHECKITEM_NAME,
                                    PK_ID_CHECKITEM = item.PK_ID_CHECKITEM,
                                    PK_ID_PROCESS = item.PK_ID_PROCESS,
                                    PK_ID_PROBLEM_SOURCE = item.PK_ID_PROBLEM_SOURCE,
                                    PRIORITY_IMAGE = priorityImage,
                                    PK_ID_AREA = areaId,
                                    CHECKITEMBGCOLOR = CHECKITEMBGCOLOR,
                                    IsImage = priorityDetails.IsPhotogrid,
                                    ImageasByte = imageAsByte,
                                    CheckItemOriginalImage = checkItemOriginalImage,
                                    PRIORITY_ID = priorityId
                                };

                                if (checkItem.CheckItemImage == null)
                                    checkItem.CheckItemImage = checkItem.CheckItemOriginalImage;

                                if (checkItem.IsImage)
                                {
                                    var zones = App.Database.Fetch_Zones(checkItem.PK_ID_CHECKITEM);
                                    foreach (var z in zones)
                                    {
                                        var zone1 = new Zone1
                                        {
                                            ZoneId = z.PK_ID_ZONE,
                                            ZoneSeq = z.ROW_SEQUENCE,
                                            ZoneRatio = z.ROW_RATIO,
                                            ZoneName = App.Database.Fetch_ZoneName(z.PK_ID_ZONE)
                                        };
                                        checkItem.ZonesList.Add(zone1);
                                    }
                                }
                                return checkItem;
                            });

                        CheckListCollection = new ObservableCollection<CriticalCheckitemModel>(groupedItems);
                    }
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log($"OnNavigatedTo: {ex.Message}", ex.Source, $"{GlobalSettings.Instance.GlobalUserID}-{GlobalSettings.Instance.GlobalProcessCode}");
            }
            finally
            {
                UserDialogs.Instance.HideLoading();

            }
        }
        public void SaveDefects()
        {
            try
            {
                if (CheckListCollection == null || CheckListCollection.Count == 0)
                    return;

                // Delete existing area defects for all areas in the checklist
                foreach (var areaId in CheckListCollection.Select(x => x.PK_ID_AREA).Distinct())
                {
                    App.Database.Delete_CheckItemDefects(areaId);
                }

                // Save new defects
                foreach (var item in CheckListCollection)
                {
                    if (item.IsImage && item.DefectDetails != null)
                    {
                        foreach (var defect in item.DefectDetails)
                        {
                            var checkItemDefect = new General_AssemblyModel
                            {
                                areaId = item.PK_ID_AREA,
                                Ab_con_Id = Convert.ToInt32(defect.Ab_Cond_Id),
                                DefectPriority = Convert.ToInt32(item.PRIORITY_ID),
                                ZoneID = defect.DefectZone != null ? defect.DefectZone.ZoneId : 0,
                                DefectImageasByte = defect.DefectImage,
                                CheckItemWholeDefect = item.MarkedImageasByte
                            };
                            App.Database.SaveCheckItemImgDefect(checkItemDefect);
                        }
                    }
                }

                // Ensure GlobalCheckItemList is initialized
                if (GlobalSettings.Instance.GlobalCheckItemList == null)
                    GlobalSettings.Instance.GlobalCheckItemList = new Dictionary<decimal, ObservableCollection<CheckItemModel>>();

                // Update GlobalCheckItemList for each area separately
                foreach (var areaId in CheckListCollection.Select(x => x.PK_ID_AREA).Distinct())
                {
                    var convertedCollection = new ObservableCollection<CheckItemModel>(
                        CheckListCollection
                            .Where(item => item.PK_ID_AREA == areaId)
                            .Select(item => new CheckItemModel
                            {
                                areaId = item.PK_ID_AREA,
                                PriorityId = item.PRIORITY_ID,
                                IsImage = item.IsImage,
                                DefectDetails = item.DefectDetails?.Select(d => new CheckItemDefectModel
                                {
                                    Ab_Cond_Id = d.Ab_Cond_Id,
                                    DefectImage = d.DefectImage,
                                    DefectZone = d.DefectZone != null
                                        ? new Zone
                                        {
                                            ZoneId = d.DefectZone.ZoneId,
                                            ZoneName = d.DefectZone.ZoneName
                                        }
                                        : null
                                }).ToList(),
                                MarkedImageasByte = item.MarkedImageasByte
                            })
                    );

                    if (GlobalSettings.Instance.GlobalCheckItemList.ContainsKey(areaId))
                    {
                        GlobalSettings.Instance.GlobalCheckItemList[areaId] = convertedCollection;
                    }
                    else
                    {
                        GlobalSettings.Instance.GlobalCheckItemList.Add(areaId, convertedCollection);
                    }
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log($"SaveDefects: {ex.Message}", ex.Source, $"{GlobalSettings.Instance.GlobalUserID}-{GlobalSettings.Instance.GlobalProcessCode}");
            }
        }



        public async Task ImageEditAction(CriticalCheckitemModel checkItem)
        {
            if (!CanExecute) return;
            CanExecute = false;

            try
            {
                var page = new CriticalCheckItemSurface(checkItem, (x, y, z) =>
                {
                    if (x) // If the result is true, update the checkItem
                    {
                        checkItem = y;
                    }
                });

                // Open the image edit page as a popup
                await PopupNavigation.Instance.PushAsync(page);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log($"Check Item page: {ex.Message}", ex.Source, $"{GlobalSettings.Instance.GlobalUserID}-{GlobalSettings.Instance.GlobalProcessCode}");
            }
            finally
            {
                CanExecute = true;
            }
        }



        private void OnCheckitemTapped(CriticalCheckitemModel selectedItem)
        {
            try
            {
                if (CanExecute && selectedItem != null)
                {
                    CanExecute = false;

                    var navigationParams = new NavigationParameters
                    {
                        { "PK_ID_CHECKITEM", selectedItem.PK_ID_CHECKITEM },
                        { "PK_ID_PROBLEM_SOURCE", selectedItem.PK_ID_PROBLEM_SOURCE },
                        {  "CHECKITEM_NAME", selectedItem.CHECKITEM_NAME },
                        { "PK_ID_AREA" ,selectedItem.PK_ID_AREA },
                        { "Checkitem", "HenkatenCheckitemPage" },
                        { "HenkatenId", henkatenId },
                        { "SelectedItem",  CheckListCollection }                       };

                    NavigationService.NavigateAsync("GeneralAppearancePage", navigationParams);
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log($"OnCheckitemTapped: {ex.Message}", ex.Source, $"{GlobalSettings.Instance.GlobalUserID}-{GlobalSettings.Instance.GlobalProcessCode}");
            }
            finally
            {
                CanExecute = true;
            }
        }


        private async Task InspecComplete()
        {
            try
            {
                if (CanExecute)
                {
                    GlobalSettings.Instance.IsHenkatenSkipped = false;
                    SaveDefects();
                    await NavigationService.NavigateAsync("VehicleInspectionCheckPage");
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log($"InspecComplete: {ex.Message}", ex.Source, $"{GlobalSettings.Instance.GlobalUserID}-{GlobalSettings.Instance.GlobalProcessCode}");

            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
            }
        }

        private async void OnSkipTapped()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    GlobalSettings.Instance.IsHenkatenSkipped = true;
                    
                    await NavigationService.NavigateAsync("VehicleInspectionCheckPage");
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log($"OnSkipTapped: {ex.Message}", ex.Source, $"{GlobalSettings.Instance.GlobalUserID}-{GlobalSettings.Instance.GlobalProcessCode}");
            }
            finally
            {
                CanExecute = true;
            }
        }

        #endregion
    }
}
