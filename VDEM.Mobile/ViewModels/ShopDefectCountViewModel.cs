using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Mobile.Services;
using VDEM.Mobile.Services.Base;
using System.Collections.ObjectModel;
using VDEM.Lib.Database;
using Xamarin.Forms;
using VDEM.Mobile.Models;
using Org.W3c.Dom;
using Acr.UserDialogs;
using VDEM.Lib.Interface.ShopDefectCount;
using VDEM.Mobile.Resources.AppResources;

namespace VDEM.Mobile.ViewModels
{
    public class ShopDefectCountViewModel : ViewModelBase
    {
        readonly IRequestProvider _requestProvider = new RequestProvider();

        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }
        private ObservableCollection<ShopDefectCountModel> _lists;


        public ObservableCollection<ShopDefectCountModel> Lists
        {
            get => _lists;
            set => SetProperty(ref _lists, value);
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
        private string _declaredOnShopText;
        public string DeclaredOnShopText
        {
            get { return _declaredOnShopText; }
            set { _declaredOnShopText = value; }
        }
        private string _declaredByShopText;
        public string DeclaredByShopText
        {
            get { return _declaredByShopText; }
            set { _declaredByShopText = value; }
        }


        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }
        private bool _isDeclaredOnShopEnabled;
        public bool IsDeclaredOnShopEnabled
        {
            get { return _isDeclaredOnShopEnabled; }
            set { SetProperty(ref _isDeclaredOnShopEnabled, value); }
        }
        private bool _isDeclaredByShopEnabled;
        public bool IsDeclaredByShopEnabled
        {
            get { return _isDeclaredByShopEnabled; }
            set { SetProperty(ref _isDeclaredByShopEnabled, value); }
        }


        private string _processCode;
        public string ProcessCode
        {
            get { return _processCode; }
            set { SetProperty(ref _processCode, value); }
        }
        private string _title;
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }

        public ICommand CancelCommand { get; }
        public ICommand OnShopClicked { get; }

        public ICommand ByShopClicked { get; }

        public ICommand qualityInspection { get; }
        public ICommand ItemTapped { get; set; }

        private ObservableCollection<ShopDefectCountModel> _shopDefectCountCollection;
        public ObservableCollection<ShopDefectCountModel> ShopDefectCountCollection
        {
            get { return _shopDefectCountCollection; }
            set { SetProperty(ref _shopDefectCountCollection, value); }
        }


        public ShopDefectCountViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            // Details = new ObservableCollection<TrimLineModel>();
            // _ = GetData();
            /*  var codeList = App.Database.GetAllProcessQRCode(ProcessCode);
              isProcess = codeList.PROCESS_CATEGORY;*/
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            CanExecute = true;
            ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
            CancelCommand = new DelegateCommand(() => OnCancel()).ObservesCanExecute(() => CanExecute);
            OnShopClicked = new DelegateCommand(OnShopTapped).ObservesCanExecute(() => CanExecute);
            ByShopClicked = new DelegateCommand(ByShopTapped).ObservesCanExecute(() => CanExecute);
            ItemTapped = new DelegateCommand<ShopDefectCountModel>(ItemClickAction).ObservesCanExecute(() => CanExecute);
            Title = GlobalSettings.Instance.PageTitle;
            DeclaredOnShopText = "On " + GlobalSettings.Instance.DeptName;
            DeclaredByShopText = "By " + GlobalSettings.Instance.DeptName;
            if (GlobalSettings.Instance.ByShopDeclared == true)
            {
                GlobalSettings.Instance.OnShopDeclared = false;
                IsDeclaredOnShopEnabled = false;
                IsDeclaredByShopEnabled = true;
            }
            else
            {
                GlobalSettings.Instance.OnShopDeclared = true;
                IsDeclaredOnShopEnabled = true;
                IsDeclaredByShopEnabled = false;
            }

            GlobalSettings.Instance.IsInlineRepairMain = false;



        }
        public async override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            await OnLoad();
        }
        async Task OnLoad()
        {
            try
            {
                UserDialogs.Instance.ShowLoading("Loading..");

                var shopDefectCountIP = new GetShopDefectCountIP { userId = GlobalSettings.Instance.GlobalUserID, processCode = GlobalSettings.Instance.GlobalProcessCode, deviceId = GlobalSettings.Instance.Device_ID, source = "mobile" };
                shopDefectCountIP.userDivID = GlobalSettings.Instance.UserDivId;
                shopDefectCountIP.userShopID = GlobalSettings.Instance.UserShopId;
                shopDefectCountIP.OnShopSelected = GlobalSettings.Instance.OnShopDeclared;
                shopDefectCountIP.ByShopSelected = GlobalSettings.Instance.ByShopDeclared;
                shopDefectCountIP.IsSubAssy = GlobalSettings.Instance.IsSubAssyLine;
                var access = GlobalSettings.Instance.FunctionalAccess;
                shopDefectCountIP.isInspectionProcess = (access == "Quality Inspection+Pending Inspection+Henkaten" || access == "Quality Gate+Pending Inspection+Inline Repair+Henkaten") ? 1 : 0;
                if (GlobalSettings.Instance.IsLineScanned)
                {
                    shopDefectCountIP.lineID = Convert.ToInt32(App.Database.GetAllLineQRCode(GlobalSettings.Instance.GlobalLineCode, GlobalSettings.Instance.UserDivId)?.PK_ID);

                }
                else if (GlobalSettings.Instance.IsGroupScanned)
                {
                    shopDefectCountIP.groupID = Convert.ToInt32(App.Database.GetAllGroupQRCode(GlobalSettings.Instance.GlobalGroupCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }
                else
                {
                    shopDefectCountIP.processID = Convert.ToInt32(App.Database.GetAllProcessQRCode(GlobalSettings.Instance.GlobalProcessCode, GlobalSettings.Instance.UserDivId)?.PK_ID);
                }
                var response = await _vDEMServices.GetShopDefectCount(shopDefectCountIP);
                if (response != null)
                {
                    if (response.returnValue >= 0)
                    {
                        if (response.tB_M_SHOP_DEFECT_COUNT != null && response.tB_M_SHOP_DEFECT_COUNT.Count > 0)
                        {
                            ShopDefectCountCollection = new ObservableCollection<ShopDefectCountModel>();
                            foreach (var defect in response.tB_M_SHOP_DEFECT_COUNT)
                            {

                                ShopDefectCountModel shopDefectCount = new ShopDefectCountModel();
                                shopDefectCount.DEFECT_COUNT = defect.DEFECT_COUNT;
                                shopDefectCount.SHOP_NAME = defect.SHOP_NAME;
                                shopDefectCount.PK_ID_DIVISION = defect.PK_ID_DIVISION;
                                shopDefectCount.PK_ID_DEFECT_RESP = defect.PK_ID_DEFECT_RESP;
                                ShopDefectCountCollection.Add(shopDefectCount);

                            }
                        }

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
                App.WriteLog.Log("On Load: ShopDefectCountViewModel: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }

        }
        private void ItemClickAction(ShopDefectCountModel model)
        {
            try
            {

                if (CanExecute)
                {
                    CanExecute = false;

                    var navigationParams = new NavigationParameters();
                    GlobalSettings.Instance.SelectedDivId = model.PK_ID_DIVISION;
                    GlobalSettings.Instance.SelectedShopId = model.PK_ID_DEFECT_RESP;
                    NavigationService.NavigateAsync("DefectSummaryPage", navigationParams);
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

        private async void OnShopTapped()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;

                    IsDeclaredOnShopEnabled = GlobalSettings.Instance.OnShopDeclared = true;
                    IsDeclaredByShopEnabled = GlobalSettings.Instance.ByShopDeclared = false;
                    await OnLoad();

                }

            }
            catch (Exception ex)
            {
            }
            finally
            {
                CanExecute = true;
            }
        }

        private async void ByShopTapped()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;

                    IsDeclaredByShopEnabled = GlobalSettings.Instance.ByShopDeclared = true;
                    IsDeclaredOnShopEnabled = GlobalSettings.Instance.OnShopDeclared = false;
                    await OnLoad();

                }

            }
            catch (Exception ex)
            {
            }
            finally
            {
                CanExecute = true;
            }
        }


        private void OnCancel()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    App.Database.ClearAllDefectForInlineRepair();
                    if(GlobalSettings.Instance.FunctionalAccess == "Quality Gate+Pending Inspection+Inline Repair+Henkaten" || GlobalSettings.Instance.FunctionalAccess == "Quality Inspection+Pending Inspection+Henkaten")
                    {
                        NavigationService.NavigateAsync("FunctionSelectionPage");
                    }
                    else if(GlobalSettings.Instance.FunctionalAccess == "Inline Repair+Henkaten")
                    {
                        NavigationService.NavigateAsync("ManagementPage");
                    }
                    else
                    {
                        NavigationService.NavigateAsync("ProcessScanPage");

                    }
                    
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                CanExecute = true;
            }
        }



    }
}
