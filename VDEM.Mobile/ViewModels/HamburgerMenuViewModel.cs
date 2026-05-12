using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Views;
using Xamarin.Forms;

namespace VDEM.Mobile.ViewModels
{
    public class HamburgerMenuViewModel : ViewModelBase
    {
        #region Properties
        private ObservableCollection<HamburgerMenuItem> _hamburgerItemsList;
        public ObservableCollection<HamburgerMenuItem> HamburgerItemsList
        {
            get { return _hamburgerItemsList; }
            set { SetProperty(ref _hamburgerItemsList, value); }
        }
        public IPageDialogService _pageDialogService { get; set; }
        private bool _isPresent;
        public bool IsPresent
        {
            get { return _isPresent; }
            set { SetProperty(ref _isPresent, value); }
        }
        #endregion
        #region Commands
        public ICommand HamburgerSelectedCommand { get; set; }
        public ICommand HamburgerFocused { get; set; }
        #endregion
        /// <summary>
        /// Initializes a new instance of the <see cref="HamburgerMenuViewModel"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        public HamburgerMenuViewModel(INavigationService navigationService, IPageDialogService pageDialogService) : base(navigationService)
        {
            _pageDialogService = pageDialogService;
            HamburgerFocused = new Command(() => { LoadData(); });
            LoadData();
        }
        #region Methods
        private void LoadData()
        {
            HamburgerItemsList = new ObservableCollection<HamburgerMenuItem>
            {
                new HamburgerMenuItem{Id=3, Title="User: " , Value= GlobalSettings.Instance.GlobalUserID},
                new HamburgerMenuItem{Id=4, Title="Role: " ,Value= GlobalSettings.Instance.RoleName },
                new HamburgerMenuItem{Id=5, Title="Shop: " ,Value= GlobalSettings.Instance.GlobalShopName },
                new HamburgerMenuItem{Title = "VEHICLE INFO", ItemBG = Color.White },
                new HamburgerMenuItem{Id=5, Title="Line: ", Value= GlobalSettings.Instance.GlobalLineCode},
                new HamburgerMenuItem{Id=6, Title="Vehicle ID: " ,Value= GlobalSettings.Instance.GlobalVehicleID},
                new HamburgerMenuItem{Id=7, Title="Body No: " ,Value= GlobalSettings.Instance.GlobalVehicleBodyNo},
                new HamburgerMenuItem
                {
                  Id = 8,
                  Title = "Suffix: ",
                  Value = string.IsNullOrWhiteSpace(GlobalSettings.Instance.GlobalManualCode) || GlobalSettings.Instance.GlobalManualCode.Trim() == "#" ?
                  GlobalSettings.Instance.GlobalVehicleSuffix :
                  GlobalSettings.Instance.GlobalVehicleSuffix + GlobalSettings.Instance.GlobalManualCode
                },                
                new HamburgerMenuItem{Id=9, Title="Assembly No: " },
                new HamburgerMenuItem{Id=10, Title="Katashiki: " , Value = GlobalSettings.Instance.GlobalKatashikiCode},
                new HamburgerMenuItem{Id=11, Title="VIN: " , Value = GlobalSettings.Instance.GlobalVehicleVIN},
                new HamburgerMenuItem{Id=12, Title="Color Code: " ,Value = GlobalSettings.Instance.GlobalVehicleColorCode},
                new HamburgerMenuItem{Id=13, Title="Engine Type: " },
                new HamburgerMenuItem{Id=14, Title="Grade: "},
                new HamburgerMenuItem{Title = "APP INFO",ItemBG = Color.White},
                new HamburgerMenuItem{Id=1, Title="Software:", Value = "VDEM"},
                new HamburgerMenuItem{Id=2, Title="Version: ", Value= GlobalSettings.Instance.AppVersion},
            };
            HamburgerSelectedCommand = new Command(HamburgerSelectedAction);
        }
        /// <summary>
        /// Hamburger menu selected action.
        /// </summary>
        /// <param name="selectedItem">The selected item.</param>
        public async void HamburgerSelectedAction()
        {
            try
            {
                var isSignout = await _pageDialogService.DisplayAlertAsync(StringResource.SignOutText, StringResource.SignOutFromApp, StringResource.YesText, StringResource.NoText);
                if (isSignout)
                {
                    GlobalSettings.Instance.GlobalUserID = string.Empty;
                    GlobalSettings.Instance.GlobalShiftID = string.Empty;
                    GlobalSettings.Instance.GlobalShiftName = string.Empty;
                    GlobalSettings.Instance.AccessToken = string.Empty;
                    GlobalSettings.Instance.GlobalPlantCode = string.Empty;
                    GlobalSettings.Instance.GlobalProcessCode = string.Empty;
                    GlobalSettings.Instance.GlobalProcessName = string.Empty;
                    GlobalSettings.Instance.UserRoleID = 0;
                    GlobalSettings.Instance.GlobalVehicleID = string.Empty;
                    GlobalSettings.Instance.GlobalVehicleBodyNo = string.Empty;
                    GlobalSettings.Instance.GlobalVehicleSuffix = string.Empty;
                    GlobalSettings.Instance.GlobalVehicleVIN = string.Empty;
                    GlobalSettings.Instance.GlobalSubAssyPart = string.Empty;
                    GlobalSettings.Instance.GlobalVehicleURN = string.Empty;
                    GlobalSettings.Instance.GlobalVehicleColorCode = string.Empty;
                    GlobalSettings.Instance.GlobalVehicleEngine = string.Empty;
                    GlobalSettings.Instance.ScannedVIN = string.Empty;
                    GlobalSettings.Instance.GlobalVehicleEntry = 0;
                    GlobalSettings.Instance.RoleName = string.Empty;
                    GlobalSettings.Instance.PreviousVehicle = string.Empty;
                    GlobalSettings.Instance.isVehicleInfo = false;
                    GlobalSettings.Instance.IsSingleDefectAddition = false;
                    GlobalSettings.Instance.GlobalLineCode = string.Empty;
                    GlobalSettings.Instance.IsSpecInspecCompleted = false;
                    GlobalSettings.Instance.IsAreaInspecCompleted = false;
                    GlobalSettings.Instance.GlobalManualCode = string.Empty;
                    GlobalSettings.Instance.GlobalKatashikiCode = string.Empty;
                    App.Database.ClearAllDefects();
                    App.Database.DeletePendingVehicleMiss();
                    App.Database.ClearAllDefectForInlineRepair();
                    (Application.Current as App)?.StopHenkatenTimer();
                    //GC.Collect();
                    DependencyService.Get<IToastMessage>().Show("Signed Out !");
                    await NavigationService.NavigateAsync("VDEM.Mobile:///LoginPage");
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Hamburger Menu: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        #endregion
    }
}
