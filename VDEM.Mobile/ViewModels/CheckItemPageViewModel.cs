using Acr.UserDialogs;
using Prism.AppModel;
using Prism.Commands;
using Prism.Common;
using Prism.Navigation;
using Prism.Services;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.AbnormalityConditionMaster;
using VDEM.Lib.Interface.HenkatenCheckitem;
using VDEM.Lib.Interface.VehicleDefectList;
using VDEM.Mobile.Helpers;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.Services.Base;
using VDEM.Mobile.Views;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;

namespace VDEM.Mobile.ViewModels
{
    public class CheckItemPageViewModel : ViewModelBase
    {
        #region Properties
        public IVDEMServices _vDEMServices { get; set; }
        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }
        /// <summary>The date</summary>
        private DateTime _date = DateTime.Now;
        public DateTime Date
        {
            get { return _date; }
        }
        private string _shiftName;
        public string ShiftName
        {
            get { return _shiftName; }
            set { SetProperty(ref _shiftName, value); }
        }
        private string _userName;
        public string UserName
        {
            get { return _userName; }
            set { SetProperty(ref _userName, value); }
        }
        private string _vehicleNumber;
        public string VehicleNumber
        {
            get { return _vehicleNumber; }
            set { SetProperty(ref _vehicleNumber, value); }
        }
        private string _processName;
        public string ProcessName
        {
            get { return _processName; }
            set { SetProperty(ref _processName, value); }
        }
        private string _areaName;
        public string AreaName
        {
            get { return _areaName; }
            set { SetProperty(ref _areaName, value); }
        }
        private decimal _checkItemId;
        public decimal checkItemId
        {
            get { return _checkItemId; }
            set { SetProperty(ref _checkItemId, value); }
        }
        private decimal _problemSourceId;
        public decimal problemSourceId
        {
            get { return _problemSourceId; }
            set { SetProperty(ref _problemSourceId, value); }
        }
        private ObservableCollection<CheckItemModel> _checkListCollection;
        public ObservableCollection<CheckItemModel> CheckListCollection
        {
            get { return _checkListCollection; }
            set { SetProperty(ref _checkListCollection, value); }
        }
        private int _entryCount;
        public int EntryCount
        {
            get { return _entryCount; }
            set { SetProperty(ref _entryCount, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        private bool _isAreaDefect;
        public bool IsAreaDefect
        {
            get { return _isAreaDefect; }
            set { SetProperty(ref _isAreaDefect, value); }
        }
        private ObservableCollection<CriticalCheckitemModel> _chekitemList;
        public ObservableCollection<CriticalCheckitemModel> CheckitemList
        {
            get { return _chekitemList; }
            set { SetProperty(ref _chekitemList, value); }
        }

        public decimal SelectedAreaID { get; set; }

        #endregion
        #region Commands
        public ICommand BackCommand { get; set; }
        public ICommand ItemGroupClicked { get; set; }
        public ICommand InspecCompleteCommand { get; set; }
        public ICommand HomeCommand { get; set; }
        public ICommand ImageEditCommand { get; set; }

        #endregion
        /// <summary>
        /// Initializes a new instance of the <see cref="CheckItemPageViewModel"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        public CheckItemPageViewModel(INavigationService navigationService, IVDEMServices vDEMServices) : base(navigationService)
        {
            EntryCount = GlobalSettings.Instance.GlobalVehicleEntry;
            UserID = GlobalSettings.Instance.GlobalUserID;
            _vDEMServices = vDEMServices;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            UserName = GlobalSettings.Instance.GlobalUserID;
            CanExecute = true;
            if (string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalManualCode) || GlobalSettings.Instance.GlobalManualCode.Trim() == "#")
            {
                VehicleNumber = GlobalSettings.Instance.GlobalVehicleBodyNo + " - " + GlobalSettings.Instance.GlobalVehicleSuffix + " - ";
            }
            else
            {
                VehicleNumber = GlobalSettings.Instance.GlobalVehicleBodyNo + " - " + GlobalSettings.Instance.GlobalVehicleSuffix + GlobalSettings.Instance.GlobalManualCode + " - ";
            }
            ProcessName = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            BackCommand = new DelegateCommand(async () => await BackAction()).ObservesCanExecute(() => CanExecute);
            ItemGroupClicked = new DelegateCommand<CheckItemModel>(ItemGroupClickedAction).ObservesCanExecute(() => CanExecute);
            InspecCompleteCommand = new DelegateCommand(async () => await InspecCompleteAction()).ObservesCanExecute(() => CanExecute);
            HomeCommand = new DelegateCommand(async () => await HomeCommandAction()).ObservesCanExecute(() => CanExecute);
            ImageEditCommand = new DelegateCommand<CheckItemModel>(async (x) => await ImageEditAction(x)).ObservesCanExecute(() => CanExecute);
        }
        #region Methods
        /// <summary>
        /// Initialize.
        /// </summary>
        private void Init()
        {
            Console.WriteLine("On Start CheckItemVM Init");
            var getExistingDefects = App.Database.Get_AreaInspecDefects(CheckListCollection[0].areaId);

            if (getExistingDefects.Count > 0)
            {
                IsAreaDefect = true;
                foreach (var i in CheckListCollection)
                {
                    var data = new List<decimal>();
                    getExistingDefects.ForEach(x => data.Add(App.Database.Get_InspCheckId_BasedOnConMap(x.PK_ID_CHEKITEM_GR_ABR_CON)));
                    var imageDefects = getExistingDefects.Where(x => x.CHECKDEFECT_IMAGE_IN_BYTE != null).ToList();
                    if (data.Contains(i.CheckItemId))
                    {
                        i.CheckItemBgColor = Color.FromHex(StringResource.DefectHighlight);
                        if (imageDefects.Count > 0 && i.IsImage)
                        {
                            var image = imageDefects.Select(x => x.CHECKDEFECT_IMAGE_IN_BYTE).FirstOrDefault();
                            if (image != null)
                            {
                                i.CheckItemImage = ImageSource.FromStream(() => new MemoryStream(image.ToArray()));
                                if (GlobalSettings.Instance.GlobalCheckItemList.ContainsKey(CheckListCollection[0].areaId))
                                {
                                    var checkList = GlobalSettings.Instance.GlobalCheckItemList[CheckListCollection[0].areaId] as ObservableCollection<CheckItemModel>;
                                    CheckListCollection = checkList;
                                }

                            }
                        }

                    }
                    var nondefects = data.Distinct().ToList();
                    if (nondefects != null && nondefects.Count > 0 && !nondefects.Contains(i.CheckItemId))
                    {

                        i.CheckItemBgColor = Color.FromHex("#5dc4fc");

                    }

                }

            }
            else
            {
                CheckListCollection.ToList().ForEach(x => x.CheckItemBgColor = Color.FromHex("#5dc4fc"));
            }
            CheckListCollection.ToList().ForEach(x => { x.ListHeight = x.ItemGroupList.Count * 57; });
            Console.WriteLine("On Close CheckItemVM Init");
        }
        /// <summary>
        /// Go Back Action.
        /// </summary>
        public async Task BackAction()
        {
            Console.WriteLine("On Start CheckItemVM BackAction");
            if (!CanExecute) return;
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();

                    //App.Database.Delete_CheckItemDefects();
                    //foreach (var i in CheckListCollection)
                    //{
                    //    if (i.IsImage)
                    //    {
                    //        if(i.DefectDetails != null)
                    //        {
                    //            foreach (var defect in i.DefectDetails)
                    //            {
                    //                var checkItemDefect = new General_AssemblyModel
                    //                {
                    //                    areaId = i.areaId,
                    //                    Ab_con_Id = Convert.ToInt32(defect.Ab_Cond_Id),
                    //                    DefectPriority = Convert.ToInt32(i.PriorityId),
                    //                    ZoneID = defect.DefectZone.ZoneId,
                    //                    DefectImageasByte = defect.DefectImage
                    //                };
                    //                App.Database.SaveCheckItemImgDefect(checkItemDefect);
                    //            }
                    //        }
                    //    }
                    //}
                    SaveDefects();
                    await NavigationService.GoBackAsync();
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Check Item page: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
                Console.WriteLine("On End CheckItemVM BackAction");
            }
        }
        /// <summary>
        /// On click of complete inspection
        /// </summary>
        public async Task InspecCompleteAction()
        {
            Console.WriteLine("On Start CheckItemVM InspecCompleteAction");
            if (!CanExecute) return;

            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();
                    SaveDefects();
                    GlobalSettings.Instance.IsAreaInspecCompleted = true;
                    App.Database.DeleteCheckitem();

                    // Fetch list data from TB_R_CRITICAL_CHECKITEMS
                    var criticalCheckItems = App.Database.GetCriticalCheckItems(); // Assuming this method fetches data from the table
                    if ((criticalCheckItems != null && criticalCheckItems.Count > 0) || checkItemId > 0)
                    {


                        // Proceed with existing navigation logic
                        if (GlobalSettings.Instance.IsSpecInspecCompleted || GlobalSettings.Instance.GlobalSpecList.Count == 0)
                        {
                            var MainSpecList = GlobalSettings.Instance.GlobalSpecList;
                            var defectList = new List<SpecMainModel>();

                            foreach (var spec in MainSpecList)
                            {
                                if ((spec.SelectedItem != spec.StandardItem && spec.SelectedItem != 0) || spec.IS_FAMILY_DEFECT)
                                {
                                    defectList.Add(spec);
                                }
                            }

                            var completedSpec = MainSpecList
                                .Where(x => x.SelectedItem != 0)
                                .Select(x => x.SpecMappingId)
                                .ToList();

                            var specPendingList = App.Database.GetAll_SpecPending()
                                .Select(x => x.PK_ID_SPEC_CHECK_ITEM_MAP)
                                .ToList();

                            var specDefectList = App.Database.GetAll_SpecDefects()
                                .Select(x => x.PK_ID_SPEC_CHECK_ITEM_MAP)
                                .ToList();

                            completedSpec.ForEach(x =>
                            {
                                if (specPendingList.Contains(x))
                                    App.Database.DeleteSpecPending_BasedOnMappingId(x);

                                if (specDefectList.Contains(x))
                                    App.Database.DeleteSpecDefect_BasedOnMappingId(x);
                            });

                            var specPending = MainSpecList.Where(x => x.SelectedItem == 0).ToList();
                            specPending.ForEach(x => App.Database.SaveAll_SpecPending(x.SpecMappingId, x.SpecReason));

                            foreach (var i in defectList)
                            {
                                if (i.GALC_FLAG || i.PART_SCAN_FLAG)
                                {
                                    if (i.PART_SCAN_FLAG && i.IS_FAMILY_DEFECT)
                                    {
                                        App.Database.SaveSpecDefects(i.SpecMappingId, i.StandardItem, i.DefectDescrip, 10, i.Family_Name, i.IS_BASE_VALUE, i.STD_BASE_VALUE, i.IS_STD_COND_MISMATCH);
                                    }
                                    else
                                    {
                                        App.Database.SaveSpecDefects(i.SpecMappingId, i.StandardItem, i.DefectDescrip);
                                    }
                                }
                                else
                                {
                                    App.Database.SaveSpecDefects(i.SpecMappingId, i.SelectedItem, "");
                                }
                            }

                            var np = new NavigationParameters();
                            var completedList = MainSpecList.Where(x => x.SelectedItem != 0).ToList();
                            np.Add("CompletedSpec", completedList.Count);
                            np.Add("TotalSpec", MainSpecList.Count);
                            await NavigationService.NavigateAsync("VehicleInspectionCheckPage", np);
                        }
                        else
                        {
                            var np = new NavigationParameters();
                            np.Add("FromCompleteInspection", true);
                            if (GlobalSettings.Instance.IsPendingInspectionMain)
                            {
                                await NavigationService.NavigateAsync("VehicleInspectionCheckPage", np);
                            }
                            else
                            {
                                await NavigationService.NavigateAsync("../../", np);
                            }
                        }
                    }
                    else
                    {
                        // Call the API since the list is not empty
                        var henkatenCheckitemIP = new GetHenkatenCheckitemIP
                        {
                            userId = GlobalSettings.Instance.GlobalUserID,
                            processCode = GlobalSettings.Instance.GlobalProcessCode,
                            deviceId = GlobalSettings.Instance.Device_ID,
                            source = "mobile",
                            processID = Convert.ToInt32(App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId)?.PK_ID),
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
                                if (response.tB_M_CRITICAL_CHECKITEMS != null && response.tB_M_CRITICAL_CHECKITEMS.Count > 0)
                                {
                                    CheckitemList = new ObservableCollection<CriticalCheckitemModel>();

                                    foreach (var defect in response.tB_M_CRITICAL_CHECKITEMS)
                                    {
                                        App.Database.SaveCheckitem(defect);

                                        CheckitemList.Add(new CriticalCheckitemModel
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
                                            PK_ID_DEFECT_PRIORITY = defect.PK_ID_DEFECT_PRIORITY

                                        });
                                    }
                                }
                            }

                            bool isSameArea = CheckitemList.Any(x => x.PK_ID_AREA == SelectedAreaID);

                            if (GlobalSettings.Instance.IsPendingInspectionMain && !isSameArea)
                            {
                                await NavigationService.NavigateAsync("VehicleInspectionCheckPage");
                                return;
                            }

                            var np = new NavigationParameters
              {
                  { "CheckitemList", CheckitemList }
              };

                            await NavigationService.NavigateAsync("HenkatenCheckItemPage", np);
                        }
                        else
                        {
                            // Navigate to VehicleInspectionCheckPage if the response is null
                            await NavigationService.NavigateAsync("VehicleInspectionCheckPage");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Check Item page: " + ex.Message, ex.Source, $"{GlobalSettings.Instance.GlobalUserID}-{GlobalSettings.Instance.GlobalProcessCode}");
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
                Console.WriteLine("On End CheckItemVM InspecCompleteAction");
            }
        }




        /*  public async Task InspecCompleteAction()
          {
              if (!CanExecute) return;
              try
              {
                  if(CanExecute)
                  {
                      CanExecute = false;
                      //App.Database.Delete_CheckItemDefects();
                      //foreach (var i in CheckListCollection)
                      //{
                      //    if(i.IsImage)
                      //    {
                      //        if(i.DefectDetails != null)
                      //        {
                      //            foreach (var defect in i.DefectDetails)
                      //            {
                      //                var checkItemDefect = new General_AssemblyModel
                      //                {
                      //                    areaId = i.areaId,
                      //                    Ab_con_Id = Convert.ToInt32(defect.Ab_Cond_Id),
                      //                    DefectPriority = Convert.ToInt32(i.PriorityId),
                      //                    ZoneID = defect.DefectZone.ZoneId,
                      //                    DefectImageasByte = defect.DefectImage
                      //                };
                      //                App.Database.SaveCheckItemImgDefect(checkItemDefect);
                      //            }
                      //        }

                      //    }
                      //}
                      SaveDefects();

                      GlobalSettings.Instance.IsAreaInspecCompleted = true;
                      if (GlobalSettings.Instance.IsSpecInspecCompleted || GlobalSettings.Instance.GlobalSpecList.Count == 0)
                      {
                          var MainSpecList = GlobalSettings.Instance.GlobalSpecList;
                          ///Spec saves
                          //var defectList = MainSpecList.Where(x => x.SelectedItem != x.StandardItem && x.SelectedItem != 0).ToList();
                          var defectList = new List<SpecMainModel>();
                          foreach (var spec in MainSpecList)
                          {
                              if ((spec.SelectedItem != spec.StandardItem && spec.SelectedItem != 0) || (spec.IS_FAMILY_DEFECT))
                              {
                                  defectList.Add(spec);
                              }
                          }
                          var completedSpec = MainSpecList.Where(x => x.SelectedItem != 0).Select(x => x.SpecMappingId).ToList();
                          var specPendingList = App.Database.GetAll_SpecPending().Select(x => x.PK_ID_SPEC_CHECK_ITEM_MAP).ToList();
                          var specDefectList = App.Database.GetAll_SpecDefects().Select(x => x.PK_ID_SPEC_CHECK_ITEM_MAP).ToList();
                          completedSpec.ForEach(x => { if (specPendingList.Contains(x)) App.Database.DeleteSpecPending_BasedOnMappingId(x); if (specDefectList.Contains(x)) App.Database.DeleteSpecDefect_BasedOnMappingId(x); });

                          var specPending = MainSpecList.Where(x => x.SelectedItem == 0).ToList();
                          specPending.ForEach(x => App.Database.SaveAll_SpecPending(x.SpecMappingId, x.SpecReason));
                          foreach (var i in defectList)
                          {
                              if (i.GALC_FLAG || i.PART_SCAN_FLAG)
                              {
                                  if (i.PART_SCAN_FLAG && i.IS_FAMILY_DEFECT)
                                  {
                                      App.Database.SaveSpecDefects(i.SpecMappingId, i.StandardItem, i.DefectDescrip, 10, i.Family_Name, i.IS_BASE_VALUE, i.STD_BASE_VALUE, i.IS_STD_COND_MISMATCH);


                                  }
                                  else
                                  {
                                      App.Database.SaveSpecDefects(i.SpecMappingId, i.StandardItem, i.DefectDescrip);

                                  }


                              }
                              else App.Database.SaveSpecDefects(i.SpecMappingId, i.SelectedItem, "");
                          }
                          var np = new NavigationParameters();
                          ///To get Completed Spec items
                          var completedList = MainSpecList.Where(x => x.SelectedItem != 0).ToList();
                          np.Add("CompletedSpec", completedList.Count);
                          np.Add("TotalSpec", MainSpecList.Count);
                          await NavigationService.NavigateAsync("VehicleInspectionCheckPage", np);
                      }
                      //await NavigationService.NavigateAsync("VehicleInspectionCheckPage");
                      else
                      {
                          var np = new NavigationParameters();
                          np.Add("FromCompleteInspection", true);
                          if (GlobalSettings.Instance.IsPendingInspectionMain)
                          {
                              await NavigationService.NavigateAsync("VehicleInspectionCheckPage", np);
                          }
                          else
                          {
                              await NavigationService.NavigateAsync("../../", np);
                          }
                      }
                      var henkatenCheckitemIP = new GetHenkatenCheckitemIP { userId = GlobalSettings.Instance.GlobalUserID, processCode = GlobalSettings.Instance.GlobalProcessCode, deviceId = GlobalSettings.Instance.Device_ID, source = "mobile" };
                      henkatenCheckitemIP.processID = Convert.ToInt32(App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode)?.PK_ID);
                      henkatenCheckitemIP.isSubAssy = GlobalSettings.Instance.IsSubAssyLine;

                      // Conditionally assign vehicleVIN based on isSubAssy
                      if (henkatenCheckitemIP.isSubAssy)
                      {
                          henkatenCheckitemIP.vehicleVIN = GlobalSettings.Instance.GlobalSubAssyPart;
                      }
                      else
                      {
                          henkatenCheckitemIP.vehicleVIN = GlobalSettings.Instance.GlobalVehicleVIN;
                      }

                      var response = await _vDEMServices.GetHenkatenCheckitem(henkatenCheckitemIP);
                  }
              }
              catch(Exception ex)
              {
                  App.WriteLog.Log("Check Item page: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
              }
              finally
              {
                  CanExecute = true;
              }
          }*/
        /// <summary>
        /// group Item clicked action.
        /// </summary>
        /// <param name="itemGroupDetails">The item group details.</param>
        public async void ItemGroupClickedAction(CheckItemModel itemGroupDetails)
        {
            try
            {
                Console.WriteLine("On Start CheckItemVM ItemGroupClickedAction");
                if (CanExecute)
                {
                    CanExecute = false;
                    UserDialogs.Instance.ShowLoading();
                    var np = new NavigationParameters();
                    np.Add("ItemDetails", itemGroupDetails);
                    var n = CheckListCollection.Contains(itemGroupDetails);
                    if (n)
                    {
                        np.Add("checkItemInfo", itemGroupDetails.ItemDescription);
                    }
                    np.Add("problemSourceId", problemSourceId); // Add PK_ID_PROBLEM_SRC

                    await NavigationService.NavigateAsync("GeneralAppearancePage", np);
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Check Item page: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
                Console.WriteLine("On End CheckItemVM ItemGroupClickedAction");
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
                CanExecute = false;
                UserDialogs.Instance.ShowLoading();
                var page = new AbortActionPopup((x) => ConfirmAbort(x));
                if (!PopupNavigation.Instance.PopupStack.Any())
                {
                    await PopupNavigation.Instance.PushAsync(page);
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Area Inspection: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
            }
        }

        public async Task ImageEditAction(CheckItemModel checkItem)
        {
            if (!CanExecute) return;
            CanExecute = false;
            UserDialogs.Instance.ShowLoading();
            try
            {
                var a = checkItem.ItemDescription;
                var page = new CheckItemSurface(checkItem, (x, y, z) =>
                {
                    if (x)
                    {
                        //string strFileName = y.;
                        checkItem = y;
                        //var AreaDefectList = z;
                        //foreach (var AreaDefect in AreaDefectList)
                        //{
                        //    App.Database.SaveAreaInspec(AreaDefect);
                        //}
                        //checkItem.CheckItemImage = ImageSource.FromStream(() => new MemoryStream(y.ToArray()));
                    }

                });

                await PopupNavigation.Instance.PushAsync(page);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Check Item page: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
            }
        }

        public void SaveDefects()
        {
            Console.WriteLine("On Start CheckItemVM SaveDefects");
            UserDialogs.Instance.ShowLoading();
            try
            {


                // Delete existing area defects for the specified area
                App.Database.Delete_CheckItemDefects(CheckListCollection[0].areaId);

                // Save area defects
                foreach (var i in CheckListCollection)
                {
                    if (i.IsImage)
                    {
                        if (i.DefectDetails != null)
                        {
                            foreach (var defect in i.DefectDetails)
                            {
                                var checkItemDefect = new General_AssemblyModel
                                {
                                    areaId = i.areaId,
                                    Ab_con_Id = Convert.ToInt32(defect.Ab_Cond_Id),
                                    DefectPriority = Convert.ToInt32(i.PriorityId),
                                    ZoneID = defect.DefectZone.ZoneId,
                                    DefectImageasByte = defect.DefectImage,
                                    CheckItemWholeDefect = i.MarkedImageasByte
                                };
                                App.Database.SaveCheckItemImgDefect(checkItemDefect);
                            }
                        }

                        // Update GlobalCheckItemList for area defects
                        if (GlobalSettings.Instance.GlobalCheckItemList == null)
                            GlobalSettings.Instance.GlobalCheckItemList = new Dictionary<decimal, ObservableCollection<CheckItemModel>>();

                        if (GlobalSettings.Instance.GlobalCheckItemList.ContainsKey(CheckListCollection[0].areaId))
                        {
                            GlobalSettings.Instance.GlobalCheckItemList[CheckListCollection[0].areaId] = CheckListCollection;
                        }
                        else
                        {
                            GlobalSettings.Instance.GlobalCheckItemList.Add(CheckListCollection[0].areaId, CheckListCollection);
                        }
                    }
                }

                // Save spec defects if they exist
                var MainSpecList = GlobalSettings.Instance.GlobalSpecList;
                if (MainSpecList != null && MainSpecList.Count > 0)
                {
                    foreach (var spec in MainSpecList)
                    {
                        if ((spec.SelectedItem != spec.StandardItem && spec.SelectedItem != 0) || spec.IS_FAMILY_DEFECT)
                        {
                            if (spec.GALC_FLAG || spec.PART_SCAN_FLAG)
                            {
                                // Save spec defect with additional details for family defect
                                if (spec.PART_SCAN_FLAG && spec.IS_FAMILY_DEFECT)
                                {
                                    App.Database.SaveSpecDefects(
                                        spec.SpecMappingId,
                                        spec.StandardItem,
                                        spec.DefectDescrip,
                                        10,
                                        spec.Family_Name,
                                        spec.IS_BASE_VALUE,
                                        spec.STD_BASE_VALUE,
                                        spec.IS_STD_COND_MISMATCH
                                    );
                                }
                                else
                                {
                                    App.Database.SaveSpecDefects(spec.SpecMappingId, spec.StandardItem, spec.DefectDescrip);
                                }
                            }
                            else
                            {
                                App.Database.SaveSpecDefects(spec.SpecMappingId, spec.SelectedItem, "");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Check Item page: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);

            }
            finally
            {
                UserDialogs.Instance.HideLoading();
                Console.WriteLine("On End CheckItemVM SaveDefects");
            }
        }


        /// <summary>
        /// To Navigate back to summary page
        /// </summary>
        /// <param name="proceed"></param>
        private async void ConfirmAbort(bool proceed)
        {
            UserDialogs.Instance.ShowLoading();
            try
            {


                if (proceed)
                {
                    //Deleting all defects while aborting InspDection
                    App.Database.ClearAllDefects();
                    App.Database.ClearPendingDefects();
                    GlobalSettings.Instance.GlobalSpecList = null;
                    GlobalSettings.Instance.IsHenkatenSkipped = false;
              
                    App.Database.DeleteCheckitem();
                    if (GlobalSettings.Instance.FunctionalAccess == "Quality Gate" ||
                        ((GlobalSettings.Instance.FunctionalAccess == "Quality Gate+Pending Inspection+Inline Repair+Henkaten") &&
                         (GlobalSettings.Instance.IsVehicleInspection == true)))
                    {
                        var requestProvider = new RequestProvider();
                        var applicationProvider = new ApplicationProvider();
                        var pageDialogService = new PageDialogService(applicationProvider, new KeyboardMapper());
                        var vdemServices = new VDEMServices(requestProvider);
                        var processPending = new ProcessPending(NavigationService, pageDialogService, vdemServices);

                        // Call PendingActionAsync
                        await processPending.PendingAction();
                    }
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
                    //To vehicle summary
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Check Item page: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);

            }

            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }
        /// <summary>
        /// Called when [navigated to].
        /// </summary>
        /// <param name="parameters">The parameters.</param>

        public async override void OnNavigatedTo(INavigationParameters parameters)
        {
            Console.WriteLine("On Start CheckItemVM OnNavigatedTo");
            base.OnNavigatedTo(parameters);
            try
            {
                // Check if "areaDetails" parameter exists
                if (parameters.ContainsKey("areaDetails"))
                {
                    App.WriteLog.Log("Open", "Check Item DB Fetch", "");
                    var area = parameters["areaDetails"] as AreaInspectionModel;
                    SelectedAreaID = area.AreaId;
                    AreaName = area.AreaName.ToUpper();
                    var checkList = App.Database.GetInspecCheckItems(area.AreaId);
                    var checkListIds = checkList.Select(x => x.PK_ID).ToList(); // Keep as decimal
                    var sequenceList = App.Database.GetCheckItemSequenceList(checkListIds);
                    var MainList = new ObservableCollection<CheckItemModel>();
                    string areaSeq = area.AreaSeq.Replace("] ", ".");

                    foreach (var i in checkList)
                    {
                        var checkItem = new CheckItemModel
                        {
                            CheckItemSeq = areaSeq + sequenceList
                                .Where(x => x.PK_ID_INSP_CHECK_ITEM == i.PK_ID)
                                .Select(x => x.INSP_CHECK_ITEM_SEQUENCE).FirstOrDefault(),
                            PriorityId = i.PK_ID_DEFECT_PRIORITY,
                            areaId = area.AreaId,
                            CheckItemId = (int)i.PK_ID, // Convert to int for model
                            ItemDescription = i.VEHICLE_INSPECTION_CHECK_ITEM,
                            IsImage = Convert.ToBoolean(i.IS_PHOTOGRID),
                            ImageasByte = DependencyService.Get<IAccessFileService>()
                                .RetriveFileAsBytes(i.PHOTO_PATH),
                            CheckItemOriginalImage = DependencyService.Get<IAccessFileService>()
                                .RetriveFile(i.PHOTO_PATH),
                        };

                        if (checkItem.CheckItemImage == null)
                            checkItem.CheckItemImage = checkItem.CheckItemOriginalImage;

                        if (checkItem.IsImage)
                        {
                            var zones = App.Database.Fetch_Zones(checkItem.CheckItemId);
                            foreach (var z in zones)
                            {
                                var zone = new Zone
                                {
                                    ZoneId = z.PK_ID_ZONE,
                                    ZoneSeq = z.ROW_SEQUENCE,
                                    ZoneRatio = z.ROW_RATIO,
                                    ZoneName = App.Database.Fetch_ZoneName(z.PK_ID_ZONE)
                                };
                                checkItem.ZonesList.Add(zone);
                            }
                        }

                        var grpId = App.Database.GetConditions_CheckItems(checkItem.CheckItemId);
                        if (grpId > 0)
                        {
                            checkItem.PriorityImage = DependencyService.Get<IAccessFileService>()
                                .RetriveFile(App.Database.Get_PriorityForCheckItem(checkItem.PriorityId));
                            MainList.Add(checkItem);
                        }
                    }

                    CheckListCollection = new ObservableCollection<CheckItemModel>(MainList);

                    App.WriteLog.Log("Close", "Check Item DB Fetch", "");
                }

                Init();
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Check Item page: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            Console.WriteLine("On End CheckItemVM OnNavigatedTo");
        }




        /* public override void OnNavigatedTo(INavigationParameters parameters)
         {
             base.OnNavigatedTo(parameters);
             try
             {
                 if (parameters.ContainsKey("areaDetails"))
                 {
                     App.WriteLog.Log("Open", "Check Item DB Fetch", "");
                     var area = parameters["areaDetails"] as AreaInspectionModel;
                     AreaName = area.AreaName.ToUpper();
                     var checkList = App.Database.GetInspecCheckItems(area.AreaId);
                     var checkListIds = checkList.Select(x => x.PK_ID).ToList();
                     var sequenceList = App.Database.GetCheckItemSequenceList(checkListIds);
                     var MainList = new ObservableCollection<CheckItemModel>();
                     string areaSeq = area.AreaSeq.Replace("] ",".");
                     foreach (var i in checkList)
                     {
                         var checkItem = new CheckItemModel {CheckItemSeq = areaSeq + sequenceList.Where(x => x.PK_ID_INSP_CHECK_ITEM == i.PK_ID)
                             .Select(x => x.INSP_CHECK_ITEM_SEQUENCE).FirstOrDefault(), 
                             PriorityId = i.PK_ID_DEFECT_PRIORITY,areaId = area.AreaId, 
                             CheckItemId = i.PK_ID, ItemDescription = i.VEHICLE_INSPECTION_CHECK_ITEM,
                             IsImage = Convert.ToBoolean(i.IS_PHOTOGRID),
                             ImageasByte = DependencyService.Get<IAccessFileService>().RetriveFileAsBytes(i.PHOTO_PATH),
                             CheckItemOriginalImage = DependencyService.Get<IAccessFileService>().RetriveFile(i.PHOTO_PATH),
                         };
                         if(checkItem.CheckItemImage == null)
                             checkItem.CheckItemImage = checkItem.CheckItemOriginalImage;

                         if (checkItem.IsImage)
                         {
                             var zones = App.Database.Fetch_Zones(checkItem.CheckItemId);
                             foreach(var z in zones)
                             {
                                 var zone = new Zone
                                 {
                                     ZoneId = z.PK_ID_ZONE,
                                     ZoneSeq = z.ROW_SEQUENCE,
                                     ZoneRatio = z.ROW_RATIO,
                                     ZoneName = App.Database.Fetch_ZoneName(z.PK_ID_ZONE)
                                 };
                                 checkItem.ZonesList.Add(zone);
                             }

                         }
                         var grpId = App.Database.GetConditions_CheckItems(checkItem.CheckItemId);
                         if (grpId > 0)
                         {
                             checkItem.PriorityImage = DependencyService.Get<IAccessFileService>().RetriveFile(App.Database.Get_PriorityForCheckItem(checkItem.PriorityId));
                             MainList.Add(checkItem);
                         }
                     }
                     CheckListCollection = new ObservableCollection<CheckItemModel>(MainList);
                     App.WriteLog.Log("Close", "Check Item DB Fetch", "");
                 }
                 //if (parameters.ContainsKey("AreaDefectList"))
                 //{
                 //    var AreaDefectList = parameters["AreaDefectList"] as List<General_AssemblyModel>;
                 //    foreach (var AreaDefect in AreaDefectList)
                 //    {
                 //        App.Database.SaveAreaInspec(AreaDefect);
                 //    }
                 //}
                 Init();
             }
             catch(Exception ex)
             {
                 App.WriteLog.Log("Check Item page: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
             }
         }*/


        #endregion

    }
}
