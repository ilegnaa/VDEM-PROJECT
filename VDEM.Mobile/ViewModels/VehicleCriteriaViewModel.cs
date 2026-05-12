using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Lib.Database;
using VDEM.Mobile.CustomRenderers;
using VDEM.Mobile.Database;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.Views;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;

namespace VDEM.Mobile.ViewModels
{
    public class VehicleCriteriaViewModel : ViewModelBase
    {
        #region Properties
        private IPageDialogService _pageDialogService { get; set; }
        private IVDEMServices _vdemServices;

        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        private List<string> _second;
        public List<string> Second
        {
            get { return _second; }
            set { SetProperty(ref _second, value); }

        }

        private int _typeMasterIndex;
        public int TypeMasterIndex
        {
            get { return _typeMasterIndex; }
            set 
            {
                SetProperty(ref _typeMasterIndex, value);
                if (_typeMasterIndex > 0)
                {
                    if (RespectiveTypeList.Count > 0)
                    {
                        RespectiveTypeList = null;
                        RespectiveTypeStringList = new List<string> { StringResource.SelectText };

                        var returnType = MultiSelectDropDown.ItemsSourceProperty.PropertyName;
                        Second = new List<string> { returnType.ToString() };
                    }
                    RespectiveTypeList.Clear();
                    IsRespectiveDropdownEnabled = true;
                    FilteredRespectiveListByTypeMaster(Convert.ToInt32(TypeMasterList[_typeMasterIndex - 1].PK_ID));
                }
                else
                {
                    IsRespectiveDropdownEnabled = false;
                    RespectiveTypeList = new List<string>() { StringResource.SelectText };
                    RespectiveTypeIndex = 0;
                }
                
            }
        }
        private List<TB_M_TYPEMASTER> _typeMasterList;
        public List<TB_M_TYPEMASTER> TypeMasterList
        {
            get { return _typeMasterList; }
            set { SetProperty(ref _typeMasterList, value); }
        }
        private int _respectiveTypeIndex;
        public int RespectiveTypeIndex
        {
            get { return _respectiveTypeIndex; }
            set 
            { 
                SetProperty(ref _respectiveTypeIndex, value);
            }
        }
        private List<string> _typeMasterStringList;
        public List<string> TypeMasterStringList
        {
            get { return _typeMasterStringList; }
            set { SetProperty(ref _typeMasterStringList, value); }
        }

        private List<string> _respectiveTypeList;
        public List<string> RespectiveTypeList
        {
            get { return _respectiveTypeList; }
            set { SetProperty(ref _respectiveTypeList, value); }
        }
        private List<string> _respectiveTypeStringList;
        public List<string> RespectiveTypeStringList
        {
            get { return _respectiveTypeStringList; }
            set 
            { 
                SetProperty(ref _respectiveTypeStringList, value); 
            }
        }

        private bool _isRespectiveDropdownEnabled;
        public bool IsRespectiveDropdownEnabled
        {
            get { return _isRespectiveDropdownEnabled; }
            set { SetProperty(ref _isRespectiveDropdownEnabled, value); }
        }

        private List<string> _filteredRespectiveList;
        public List<string> FilteredRespectiveList
        {
            get { return _filteredRespectiveList; }
            set { SetProperty(ref _filteredRespectiveList, value); }
        }
        public ObservableCollection<string> Suffixes { get; set; }

        // Collection to include "All" option in the dropdown
        public ObservableCollection<string> SuffixesWithAllOption { get; set; }

        // Collection to store selected suffixes
        public ObservableCollection<string> SelectedSuffixes { get; set; }

        #endregion
        public ICommand CancelCommand { get; set; }
        public ICommand SubmitCommand { get; set; }
        public Command TypeMasterDropdownCommand { get; set; }
        public Command RespectiveTypeDropdown { get; set; }
        public ICommand HomeCommand { get; set; }

        public ICommand RemoveSuffixCommand => new Command<string>(suffix =>
        {
            if (!string.IsNullOrEmpty(suffix) && SelectedSuffixes.Contains(suffix))
            {
                SelectedSuffixes.Remove(suffix);
            }
        });
        private string _selectedSuffix;

        // Property for the currently selected suffix
        public string SelectedSuffix
        {
            get => _selectedSuffix;
            set
            {
                if (_selectedSuffix != value)
                {
                    _selectedSuffix = value;

                    if (!string.IsNullOrEmpty(value))
                    {
                        if (value == "All")
                        {
                            // Add all suffixes to the selected list
                            foreach (var suffix in Suffixes)
                            {
                                if (!SelectedSuffixes.Contains(suffix))
                                    SelectedSuffixes.Add(suffix);
                            }
                        }
                        else if (!SelectedSuffixes.Contains(value))
                        {
                            // Add the selected suffix to the list
                            SelectedSuffixes.Add(value);
                        }
                    }

                    OnPropertyChanged();
                }
            }
        }


        #region Commands
        #endregion

        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleCriteria"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        /// <param name="pageDialogService">The page dialog service.</param>
        /// <param name="vDEMServices">The v dem services.</param>
        public VehicleCriteriaViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            try
            {

                _pageDialogService = pageDialogService;
                _vdemServices = vDEMServices;
                CanExecute = true;
                CancelCommand = new DelegateCommand(async () => await CancelAction()).ObservesCanExecute(() => CanExecute);
                SubmitCommand = new DelegateCommand(async () => await SubmitAction()).ObservesCanExecute(() => CanExecute);
                HomeCommand = new DelegateCommand(async () => await HomeCommandAction()).ObservesCanExecute(() => CanExecute);

                TypeMasterList = App.Database.GetTypeMasterList();
                TypeMasterStringList = new List<string>() { StringResource.SelectText };
                TypeMasterList.ForEach(x => TypeMasterStringList.Add(x.TYPEOFTYPEMASTER));

                RespectiveTypeList = null;
                RespectiveTypeStringList = new List<string> { StringResource.SelectText };
                IsRespectiveDropdownEnabled = false;
                //RespectiveTypeList.ForEach(x => RespectiveTypeList.Add("123"));

                Suffixes = new ObservableCollection<string>
                {
                    "All",
                    "S1",
                    "S2",
                    "S3",
                    "S4",
                };
                SuffixesWithAllOption = new ObservableCollection<string>(Suffixes);

                // Initialize the selected suffixes collection
                SelectedSuffixes = new ObservableCollection<string>();


            }
            catch (Exception ex)
            {
                App.WriteLog.Log(" VehicleCriteria :Constructor " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        // INotifyPropertyChanged implementation
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        /// <summary>
        /// To Abort action
        /// </summary>
        /// <returns></returns>
        public async Task HomeCommandAction()
        {
            if (!CanExecute) return;
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;

                    var page = new AbortActionPopup((x) => ConfirmAbort(x));
                    await PopupNavigation.Instance.PushAsync(page);
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Capture Defect HomeCommandAction: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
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
            if (proceed)
            {
                //Deleting all defects while aborting Inspection
                App.Database.ClearAllDefects();
                GlobalSettings.Instance.GlobalSpecList = null;
                GlobalSettings.Instance.IsDeclaration = false;
                if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.FunctionalAccess == "Inline Repair+Henkaten")
                {
                    App.Database.ClearAllDefectForInlineRepair();
                    await NavigationService.NavigateAsync("DefectSummaryPage");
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

            private void FilteredRespectiveListByTypeMaster(int TypeId)
        {
            var filteredTableName = TypeMasterList.Where(t => t.PK_ID == TypeId)
                                                  .Select(t => t.TYPEOFTYPEMASTER).FirstOrDefault(); 

            //var filteredColumnName = App.Database.GetColumnNameForTable(filteredTableName.ToString());
            var FilteredRespectiveList = App.Database.GetRespectiveList(filteredTableName);
            if (RespectiveTypeStringList.Any())
                RespectiveTypeStringList.Clear();
            FilteredRespectiveList.ForEach(item => RespectiveTypeStringList.Add(item));
        }

        public async Task CancelAction()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    await NavigationService.GoBackAsync();
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("VehicleCriteria : Constructor" + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }
        public async Task SubmitAction()
        {

        }
    }
}
