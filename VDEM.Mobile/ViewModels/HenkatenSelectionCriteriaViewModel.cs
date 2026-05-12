using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using VDEM.Lib.Database;
using VDEM.Mobile.Database;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.Views.Popup;
using Acr.UserDialogs;
using System.Linq;
using static Android.Icu.Text.AlphabeticIndex;
using System.Collections.ObjectModel;
using VDEM.Mobile.Models;
using Xamarin.Forms;
using System.ComponentModel;
using static Android.App.Assist.AssistStructure;
using Xamarin.Forms.Internals;
using static Android.Content.ClipData;
using static Android.Graphics.ColorSpace;
using Java.IO;
using System.Linq.Expressions;
using Unity.Injection;
using VDEM.Lib.Interface.HenkatenUpdateDetails;
using VDEM.Lib.Interface.HenkathenList;
using static Java.Lang.Character;
namespace VDEM.Mobile.ViewModels
{

    public class HenkatenSelectionCriteriaViewModel : ViewModelBase
    {
        #region properties

        private List<TB_M_MODEL_MASTER> _modelList;
        public List<TB_M_MODEL_MASTER> ModelList
        {
            get { return _modelList; }
            set { SetProperty(ref _modelList, value); }
        }
        private List<string> _modelStringList;
        public List<string> ModelStringList
        {
            get { return _modelStringList; }
            set { SetProperty(ref _modelStringList, value); }
        }
        private List<string> _typeStringList;
        public List<string> TypeStringList
        {
            get { return _typeStringList; }
            set { SetProperty(ref _typeStringList, value); }
        }
        private ObservableCollection<string> _respectiveTypeStringList;
        public ObservableCollection<string> RespectiveTypeStringList
        {
            get { return _respectiveTypeStringList; }
            set { SetProperty(ref _respectiveTypeStringList, value); }
        }
        private ObservableCollection<string> _selectedTypes;
        public ObservableCollection<string> SelectedTypes
        {
            get { return _selectedTypes; }
            set { SetProperty(ref _selectedTypes, value); }
        }

        private List<TB_M_TYPEMASTER> _typelist;
        public List<TB_M_TYPEMASTER> TypeList
        {
            get { return _typelist; }
            set { SetProperty(ref _typelist, value); }
        }
        private int _respectiveTypeIndex;
        public int RespectiveTypeIndex
        {
            get { return _respectiveTypeIndex; }
            set { SetProperty(ref _respectiveTypeIndex, value); }
        }
        private string _alertText;
        public string AlertText
        {
            get { return _alertText; }
            set { SetProperty(ref _alertText, value); }
        }
        private int _typeIndex;
        public int TypeIndex
        {
            get { return _typeIndex; }
            set
            {
                SetProperty(ref _typeIndex, value);
                if (_typeIndex > 0)
                {
                    if (RespectiveTypeStringList.Count > 0)
                    {
                        RespectiveTypeStringList = null;
                        RespectiveTypeStringList = new ObservableCollection<string>();

                    }
                    RespectiveTypeStringList.Clear();

                    IsRespectiveDropdownEnabled = true;
                    IsRespectiveTypePlaceHolderVisible = true;
                    IsRespectiveTypeItemsVisible = false;
                    FilteredRespectiveListByTypeMaster(Convert.ToInt32(TypeList[_typeIndex - 1].PK_ID));
                }
                else
                {
                    IsRespectiveDropdownEnabled = false;
                    RespectiveTypeStringList = new ObservableCollection<string>();
                    RespectiveTypeIndex = 0;
                    IsRespectiveTypePlaceHolderVisible = true;
                    IsRespectiveTypeItemsVisible = false;
                }
                SuffixLists.Clear();
                SelectedSuffixLists.Clear();
                ColorLists.Clear();
                SelectedColorLists.Clear();
                IsColorDropdownEnabled = false;
                IsColorPlaceHolderVisible = true;
                IsColorItemsVisible = false;
                IsSuffixDropdownEnabled = false;
                IsSuffixItemsVisible = false;
                IsSuffixPlaceHolderVisible = true;
            }
        }

        private int _suffixIndex;
        public int SuffixIndex
        {
            get { return _suffixIndex; }
            set { SetProperty(ref _suffixIndex, value); }
        }
        private int _modelIndex;
        public int ModelIndex
        {
            get { return _modelIndex; }
            set
            {
                SetProperty(ref _modelIndex, value);
                if (_modelIndex > 1)
                {
                    PK_ID_MODEL = Convert.ToInt32(ModelList[_modelIndex - 2].PK_ID);
                    IsTypeEnabled = true;
                    MandatoryAsterisk = "*";

                }
                else
                {
                    PK_ID_MODEL = 0;
                    IsTypeEnabled = false;
                    MandatoryAsterisk = "";

                }
                ClearSelectedTypes();
            }
        }
        private bool _alert;
        public bool Alert
        {
            get { return _alert; }
            set { SetProperty(ref _alert, value); }
        }
        private int _colorIndex;
        public int ColorIndex
        {
            get { return _colorIndex; }
            set { SetProperty(ref _colorIndex, value); }
        }
        private bool _isRandomChecked;
        public bool IsRandomChecked
        {
            get { return _isRandomChecked; }
            set
            {
                SetProperty(ref _isRandomChecked, value);
                if (_isRandomChecked)
                {
                    ClearSelectedTypes();
                    ModelIndex = 0;
                    TypeIndex = 0;
                    IsModelEnabled = false;
                    IsTypeEnabled = false;
                    IsSuffixDropdownEnabled = false;
                    IsColorDropdownEnabled = false;
                    AlertText = "Please click submit Button";
                    Alert = true;

                }
                else
                {
                    ClearSelectedTypes();
                    IsModelEnabled = true;
                    IsTypeEnabled = false;
                    IsSuffixDropdownEnabled = false;
                    IsColorDropdownEnabled = false;
                    AlertText = "";
                    Alert = false;
                    
                }
            }
        }

       
        private bool _isCriteriaChecked;
        public bool IsCriteriaChecked
        {
            get { return _isCriteriaChecked; }
            set
            {
                SetProperty(ref _isCriteriaChecked, value);
                if (_isCriteriaChecked)
                {
                    
                    AlertText = "";
                    Alert = false;
                    ClearSelectedTypes();
                    IsModelEnabled = true;

                }
                
            }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        private ObservableCollection<RespectiveTypeModel> _respectiveTypes;
        public ObservableCollection<RespectiveTypeModel> RespectiveTypes
        {
            get { return _respectiveTypes; }
            set { SetProperty(ref _respectiveTypes, value); }
        }
        private bool _isRespectiveTypesDropdownVisible;
        public bool IsRespectiveTypesDropdownVisible
        {
            get { return _isRespectiveTypesDropdownVisible; }
            set { SetProperty(ref _isRespectiveTypesDropdownVisible, value); }
        }
        private bool _isRespectiveDropdownEnabled;
        public bool IsRespectiveDropdownEnabled
        {
            get { return _isRespectiveDropdownEnabled; }
            set { SetProperty(ref _isRespectiveDropdownEnabled, value); }
        }
        private bool _isRespectiveTypePlaceHolderVisible;
        public bool IsRespectiveTypePlaceHolderVisible
        {
            get { return _isRespectiveTypePlaceHolderVisible; }
            set { SetProperty(ref _isRespectiveTypePlaceHolderVisible, value); }
        }
        private bool _isRespectiveTypeItemsVisible;
        public bool IsRespectiveTypeItemsVisible
        {
            get { return _isRespectiveTypeItemsVisible; }
            set { SetProperty(ref _isRespectiveTypeItemsVisible, value); }
        }
        private bool _isSuffixDropdownEnabled;
        public bool IsSuffixDropdownEnabled
        {
            get { return _isSuffixDropdownEnabled; }
            set { SetProperty(ref _isSuffixDropdownEnabled, value); }
        }
        private bool _isSuffixPlaceHolderVisible;
        public bool IsSuffixPlaceHolderVisible
        {
            get { return _isSuffixPlaceHolderVisible; }
            set { SetProperty(ref _isSuffixPlaceHolderVisible, value); }
        }
        private bool _isSuffixItemsVisible;
        public bool IsSuffixItemsVisible
        {
            get { return _isSuffixItemsVisible; }
            set { SetProperty(ref _isSuffixItemsVisible, value); }
        }
        private VehicleSuffixModel _vehiclesuffixes;
        public VehicleSuffixModel VehicleSuffixModel
        {
            get { return _vehiclesuffixes; }
            set { SetProperty(ref _vehiclesuffixes, value); }
        }
        private string _selectedTable;
        public string SelectedTable
        {
            get { return _selectedTable; }
            set { SetProperty(ref _selectedTable, value); }
        }
        private string _selectedColumn;
        public string SelectedColumn
        {
            get { return _selectedColumn; }
            set { SetProperty(ref _selectedColumn, value); }
        }
        private string _selectedTypeName;
        public string SelectedTypeName
        {
            get { return _selectedTypeName; }
            set { SetProperty(ref _selectedTypeName, value); }
        }
        private ObservableCollection<HenkatenSuffixModel> _suffixLists;
        public ObservableCollection<HenkatenSuffixModel> SuffixLists
        {
            get { return _suffixLists; }
            set { SetProperty(ref _suffixLists, value); }
        }
        private ObservableCollection<HenkatenSuffixModel> _selectedSuffixLists;
        public ObservableCollection<HenkatenSuffixModel> SelectedSuffixLists
        {
            get { return _selectedSuffixLists; }
            set { SetProperty(ref _selectedSuffixLists, value); }
        }
        private bool _isColorDropdownEnabled;
        public bool IsColorDropdownEnabled
        {
            get { return _isColorDropdownEnabled; }
            set { SetProperty(ref _isColorDropdownEnabled, value); }
        }
        private bool _isColorPlaceHolderVisible;
        public bool IsColorPlaceHolderVisible
        {
            get { return _isColorPlaceHolderVisible; }
            set { SetProperty(ref _isColorPlaceHolderVisible, value); }
        }
        private bool _isColorItemsVisible;
        public bool IsColorItemsVisible
        {
            get { return _isColorItemsVisible; }
            set { SetProperty(ref _isColorItemsVisible, value); }
        }

        private bool _isCloseVisible;
        public bool IsCloseVisible
        {
            get { return _isCloseVisible; }
            set { SetProperty(ref _isCloseVisible, value); }
        }
        private bool _isSubmitVisible;
        public bool IsSubmitVisible
        {
            get { return _isSubmitVisible; }
            set { SetProperty(ref _isSubmitVisible, value); }
        }
        private ObservableCollection<HenkatenColorModel> _colorLists;
        public ObservableCollection<HenkatenColorModel> ColorLists
        {
            get { return _colorLists; }
            set { SetProperty(ref _colorLists, value); }
        }
        private ObservableCollection<HenkatenColorModel> _selectedColorLists;
        public ObservableCollection<HenkatenColorModel> SelectedColorLists
        {
            get { return _selectedColorLists; }
            set { SetProperty(ref _selectedColorLists, value); }
        }
        private ObservableCollection<HenkatenColorModel> _displayedColorItems;
        public ObservableCollection<HenkatenColorModel> DisplayedColorItems
        {
            get { return _displayedColorItems; }
            set { SetProperty(ref _displayedColorItems, value); }
        }
        private bool _isModelEnabled;
        public bool IsModelEnabled
        {
            get { return _isModelEnabled; }
            set { SetProperty(ref _isModelEnabled, value); }
        }
        private bool _isTypeEnabled;
        public bool IsTypeEnabled
        {
            get { return _isTypeEnabled; }
            set { SetProperty(ref _isTypeEnabled, value); }
        }
        private bool _isClearEnabled;
        public bool IsClearEnabled
        {
            get { return _isClearEnabled; }
            set { SetProperty(ref _isClearEnabled, value); }
        }
        private bool _isCheckBoxStackEnabled;
        public bool IsCheckBoxStackEnabled
        {
            get { return _isCheckBoxStackEnabled; }
            set { SetProperty(ref _isCheckBoxStackEnabled, value); }
        }
        private int _PK_ID_MODEL;
        public int PK_ID_MODEL
        {
            get { return _PK_ID_MODEL; }
            set { SetProperty(ref _PK_ID_MODEL, value); }
        }
        private string _mandatoryAsterisk;
        public string MandatoryAsterisk
        {
            get { return _mandatoryAsterisk; }
            set { SetProperty(ref _mandatoryAsterisk, value); }
        }
        private bool _isSelectedTypeEnabled;
        public bool IsSelectedTypeEnabled
        {
            get { return _isSelectedTypeEnabled; }
            set { SetProperty(ref _isSelectedTypeEnabled, value); }
        }
        private bool _isColorClearBtnEnabled;
        public bool IsColorClearBtnEnabled
        {
            get { return _isColorClearBtnEnabled; }
            set { SetProperty(ref _isColorClearBtnEnabled, value); }
        }
        private bool _isSuffixClearBtnEnabled;
        public bool IsSuffixClearBtnEnabled
        {
            get { return _isSuffixClearBtnEnabled; }
            set { SetProperty(ref _isSuffixClearBtnEnabled, value); }
        }


        public double PK_ID_HENKATEN { get; private set; }
        private IPageDialogService _pageDialogService { get; set; }
        private IVDEMServices _vdemServices { get; set; }
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region Commands
        public ICommand CancelCommand { get; set; }
        public ICommand SubmitCommand { get; set; }
        public ICommand ToggleRespectiveTypesDropdownCommand { get; set; }
        public ICommand RemoveRespectiveTypeCommand { get; set; }
        public ICommand RemoveSelectedTypeCommand { get; set; }
        public ICommand ClearSelectedTypesCommand { get; set; }
        public ICommand ToggleSuffixCommand { get; set; }
        public ICommand ToggleColorCommand { get; set; }
        public ICommand RemoveSuffixCommand { get; set; }
        public ICommand RemoveColorCommand { get; set; }
        #endregion
        public HenkatenSelectionCriteriaViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            try
            {
                _pageDialogService = pageDialogService;
                _vdemServices = vDEMServices;

                ModelList = App.Database.GetModelMasterList();
                ModelStringList = new List<string>() { StringResource.SelectText, StringResource.SelectAll };
                ModelList.ForEach(x => ModelStringList.Add(x.MODEL_NAME));


                TypeList = App.Database.GetTypeMasterList();
                TypeStringList = new List<string>() { StringResource.SelectTypeMaster };
                TypeList.ForEach(x => TypeStringList.Add(x.TYPEOFTYPEMASTER));

                RespectiveTypeStringList = new ObservableCollection<string>();
                SelectedTypes = new ObservableCollection<string>();
                RespectiveTypes = new ObservableCollection<RespectiveTypeModel>();

                CanExecute = true;
                CancelCommand = new DelegateCommand(async () => await CancelAction()).ObservesCanExecute(() => CanExecute);
                SubmitCommand = new DelegateCommand(async () => await SubmitAction()).ObservesCanExecute(() => CanExecute);

                RemoveRespectiveTypeCommand = new Command<string>(RemoveRespectiveType);
                RemoveSelectedTypeCommand = new Command<string>(RemoveSelectedType);
                RemoveSuffixCommand = new Command<HenkatenSuffixModel>(RemoveSuffixType);
                RemoveColorCommand = new Command<HenkatenColorModel>(RemoveColorType);
                ClearSelectedTypesCommand = new Command(ClearSelectedTypes);



                VehicleSuffixModel = new VehicleSuffixModel();
                VehicleSuffixModel.EMISSION_TYPE_ID = new List<int>();
                VehicleSuffixModel.BRAND_TYPE_ID = new List<int>();
                VehicleSuffixModel.ENGINE_TYPE_ID = new List<int>();
                VehicleSuffixModel.HANDLE_TYPE_ID = new List<int>();
                VehicleSuffixModel.GRADE_TYPE_ID = new List<int>();
                VehicleSuffixModel.FUEL_TYPE_ID = new List<int>();
                VehicleSuffixModel.TRANSMISSION_TYPE_ID = new List<int>();
                VehicleSuffixModel.DESTINATION_TYPE_ID = new List<int>();
                VehicleSuffixModel.DRIVE_TYPE_ID = new List<int>();

                ToggleRespectiveTypesDropdownCommand = new Command(OnSelectRespectiveTypeClicked);
                ToggleSuffixCommand = new Command(OnSelectSuffixDropdownClicked);
                ToggleColorCommand = new Command(OnSelectColorDropdownClicked);
                SuffixLists = new ObservableCollection<HenkatenSuffixModel>();
                SelectedSuffixLists = new ObservableCollection<HenkatenSuffixModel>();
                ColorLists = new ObservableCollection<HenkatenColorModel>();
                SelectedColorLists = new ObservableCollection<HenkatenColorModel>();
                DisplayedColorItems = new ObservableCollection<HenkatenColorModel>();

                IsSuffixPlaceHolderVisible = true;
                IsSuffixDropdownEnabled = false;
                IsSuffixItemsVisible = false;

                IsColorPlaceHolderVisible = true;
                IsColorDropdownEnabled = false;
                IsColorItemsVisible = true;

                IsSubmitVisible = true;
                IsCloseVisible = false;
                IsTypeEnabled = false;

            }
            catch (Exception ex)
            {
            }

        }
        private async void OnSelectRespectiveTypeClicked()
        {
            try
            {
                // Sync selection state before opening popup
                foreach (var respectiveType in RespectiveTypes)
                {
                    respectiveType.IsSelected = SelectedTypes.Contains(respectiveType.RespectiveTypeName);
                }

                var popup = new HenkatenMultiSelectPopup(SelectedTypeName, RespectiveTypes, selectedItems =>
                {
                    foreach (var item in selectedItems)
                    {
                        if (!SelectedTypes.Contains(item.RespectiveTypeName) && item.IsSelected)
                        {
                            SelectedTypes.Add(item.RespectiveTypeName);
                        }
                        else if (SelectedTypes.Contains(item.RespectiveTypeName) && !item.IsSelected)
                        {
                            SelectedTypes.Remove(item.RespectiveTypeName);
                        }

                        if (!RespectiveTypeStringList.Contains(item.RespectiveTypeName) && item.IsSelected)
                        {
                            RespectiveTypeStringList.Add(item.RespectiveTypeName);
                        }
                        else if (RespectiveTypeStringList.Contains(item.RespectiveTypeName) && !item.IsSelected)
                        {
                            RespectiveTypeStringList.Remove(item.RespectiveTypeName);
                        }

                        if (item.IsSelected)
                        {
                            var id = App.Database.GetIDForRespectiveType(SelectedTable, item.RespectiveTypeName, SelectedColumn);

                            switch (SelectedTable)
                            {
                                case "TB_M_ENGINE_TYPE":
                                    if (!VehicleSuffixModel.ENGINE_TYPE_ID.Contains(id)) VehicleSuffixModel.ENGINE_TYPE_ID.Add(id);
                                    break;
                                case "TB_M_BRAND_NAME":
                                    if (!VehicleSuffixModel.BRAND_TYPE_ID.Contains(id)) VehicleSuffixModel.BRAND_TYPE_ID.Add(id);
                                    break;
                                case "TB_M_TRANSMISSION_TYPE":
                                    if (!VehicleSuffixModel.TRANSMISSION_TYPE_ID.Contains(id)) VehicleSuffixModel.TRANSMISSION_TYPE_ID.Add(id);
                                    break;
                                case "TB_M_DRIVE_TYPE":
                                    if (!VehicleSuffixModel.DRIVE_TYPE_ID.Contains(id)) VehicleSuffixModel.DRIVE_TYPE_ID.Add(id);
                                    break;
                                case "TB_M_HANDLE_TYPE":
                                    if (!VehicleSuffixModel.HANDLE_TYPE_ID.Contains(id)) VehicleSuffixModel.HANDLE_TYPE_ID.Add(id);
                                    break;
                                case "TB_M_FUEL_TYPE":
                                    if (!VehicleSuffixModel.FUEL_TYPE_ID.Contains(id)) VehicleSuffixModel.FUEL_TYPE_ID.Add(id);
                                    break;
                                case "TB_M_GRADE_TYPE":
                                    if (!VehicleSuffixModel.GRADE_TYPE_ID.Contains(id)) VehicleSuffixModel.GRADE_TYPE_ID.Add(id);
                                    break;
                                case "TB_M_DESTINATION":
                                    if (!VehicleSuffixModel.DESTINATION_TYPE_ID.Contains(id)) VehicleSuffixModel.DESTINATION_TYPE_ID.Add(id);
                                    break;
                                case "TB_M_EMISSION_TYPE":
                                    if (!VehicleSuffixModel.EMISSION_TYPE_ID.Contains(id)) VehicleSuffixModel.EMISSION_TYPE_ID.Add(id);
                                    break;
                            }
                        }
                    }

                    FilterSuffixList(VehicleSuffixModel);

                    IsRespectiveTypeItemsVisible = RespectiveTypeStringList.Count > 0;
                    IsRespectiveTypePlaceHolderVisible = !IsRespectiveTypeItemsVisible;
                });

                await PopupNavigation.Instance.PushAsync(popup);
            }
            catch (Exception ex)
            {
                // Handle or log exception
            }
        }
        private void FilterSuffixList(VehicleSuffixModel model)
        {
            try
            {
                string query = "SELECT * FROM TB_M_SUFFIX_MASTER WHERE IS_ACTIVE = 1 AND PK_ID_MODEL = " + PK_ID_MODEL;

                if (model.ENGINE_TYPE_ID != null && model.ENGINE_TYPE_ID.Any())
                    query += $" AND PK_ID_ENGINE_TYPE IN ({string.Join(",", model.ENGINE_TYPE_ID)})";
                if (model.BRAND_TYPE_ID != null && model.BRAND_TYPE_ID.Any())
                    query += $" AND PK_ID_BRAND_NAME IN ({string.Join(",", model.BRAND_TYPE_ID)})";
                if (model.TRANSMISSION_TYPE_ID != null && model.TRANSMISSION_TYPE_ID.Any())
                    query += $" AND PK_ID_TRANSMISSION_TYPE IN ({string.Join(",", model.TRANSMISSION_TYPE_ID)})";
                if (model.DRIVE_TYPE_ID != null && model.DRIVE_TYPE_ID.Any())
                    query += $" AND PK_ID_DRIVE_TYPE IN ({string.Join(",", model.DRIVE_TYPE_ID)})";
                if (model.HANDLE_TYPE_ID != null && model.HANDLE_TYPE_ID.Any())
                    query += $" AND PK_ID_HANDLE_TYPE IN ({string.Join(",", model.HANDLE_TYPE_ID)})";
                if (model.FUEL_TYPE_ID != null && model.FUEL_TYPE_ID.Any())
                    query += $" AND PK_ID_FUEL_TYPE IN ({string.Join(",", model.FUEL_TYPE_ID)})";
                if (model.GRADE_TYPE_ID != null && model.GRADE_TYPE_ID.Any())
                    query += $" AND PK_ID_GRADE_TYPE IN ({string.Join(",", model.GRADE_TYPE_ID)})";
                if (model.DESTINATION_TYPE_ID != null && model.DESTINATION_TYPE_ID.Any())
                    query += $" AND PK_ID_DESTINATION IN ({string.Join(",", model.DESTINATION_TYPE_ID)})";
                if (model.EMISSION_TYPE_ID != null && model.EMISSION_TYPE_ID.Any())
                    query += $" AND PK_ID_EMISSION_TYPE IN ({string.Join(",", model.EMISSION_TYPE_ID)})";

                var filteredSuffix = App.Database.GetFilteredSuffix(query);
                SuffixLists.Clear();

                foreach (var suffix in filteredSuffix)
                {
                    var colors = App.Database.GetColorCodeFromSuffix(new List<decimal> { suffix.PK_ID });
                    if (colors == null || colors.Count == 0)
                        continue;

                    bool hasRealColor = colors.Any(c => c.VEHICLE_COLOR_CODE.ToUpper() != "NO COLOR");
                    bool hasNoColor = colors.Any(c => c.VEHICLE_COLOR_CODE.ToUpper() == "NO COLOR");

                    if (GlobalSettings.Instance.IsSubAssyLine && !GlobalSettings.Instance.IsColorRequired)
                    {
                        if (!hasNoColor) continue;
                    }
                    else
                    {
                        if (!hasRealColor) continue;
                    }

                    var manualCodeList = App.Database.GetManualCodesBySuffixId(new List<decimal> { suffix.PK_ID });

                    if (manualCodeList == null || !manualCodeList.Any())
                        continue;

                    foreach (var manual in manualCodeList)
                    {
                        var manualMapId = App.Database.GetManualIdBySuffixAndCode(suffix.PK_ID, manual.VEHICLE_MANUAL_CODE);
                        SuffixLists.Add(new HenkatenSuffixModel
                        {
                            SuffixName = suffix.VEHICLE_SUFFIX_CODE,
                            SuffixId = suffix.PK_ID,
                            ManualCode = manual.VEHICLE_MANUAL_CODE,
                            PK_ID_MANUAL_SFX_MAP = manualMapId
                        });
                    }
                }

                SuffixLists = new ObservableCollection<HenkatenSuffixModel>(
                    SuffixLists.OrderBy(s => s.SuffixName).ToList()
                );
                
                if(SelectedTypes.Count > 0)
                {
                    IsSelectedTypeEnabled = true;
                    IsSuffixDropdownEnabled = true;
                }
                else
                {
                    IsSelectedTypeEnabled = false;
                    IsSuffixDropdownEnabled = false;
                }
                IsSuffixPlaceHolderVisible = true;
                IsSuffixItemsVisible = false;
            }
            catch (Exception ex)
            {
                // log error if needed
            }
        }
        private void FilterColorFromSuffix()
        {
            try
            {
                if(SelectedSuffixLists.Count > 0)
                {
                    IsColorDropdownEnabled = true;
                    IsSuffixPlaceHolderVisible = false;
                }
                else
                {
                    IsColorDropdownEnabled = false;
                    IsSuffixPlaceHolderVisible = true;
                }
                

                var Pk_ID = SelectedSuffixLists.Select(x => x.SuffixId).ToList();
                var filteredColors = App.Database.GetColorCodeFromSuffix(Pk_ID);
                var filteredColorIds = App.Database.GetColorIdFromSuffix(Pk_ID);

                for (int i = 0; i < filteredColors.Count; i++)
                {
                    var suffixId = filteredColors[i].PK_ID_SUFFIX;
                    var suffix = SelectedSuffixLists.FirstOrDefault(x => x.SuffixId == suffixId);

                    if (suffix == null)
                        continue;

                    int pkIdManual = App.Database.GetManualIdBySuffixAndCode(suffixId, suffix?.ManualCode);

                    HenkatenColorModel henkatenColorModel = new HenkatenColorModel
                    {
                        ColorName = filteredColors[i].VEHICLE_COLOR_CODE,
                        ColorId = filteredColorIds[i],
                        SuffixId = suffixId,
                        Suffix = suffix?.SuffixName,
                        ManualCode = suffix?.ManualCode,
                        PK_ID_MANUAL_SFX_MAP = pkIdManual
                    };

                    ColorLists.Add(henkatenColorModel);
                }

                ColorLists = new ObservableCollection<HenkatenColorModel>(
                    ColorLists.OrderBy(c => c.ColorName, StringComparer.OrdinalIgnoreCase)
                );
            }
            catch (Exception ex)
            {
                // log or handle exception
            }
        }


        private async void OnSelectSuffixDropdownClicked()
        {
            try
            {
                var tempSuffixList = new ObservableCollection<HenkatenSuffixModel>(
                    SuffixLists.Select(x => new HenkatenSuffixModel
                    {
                        SuffixId = x.SuffixId,
                        SuffixName = x.SuffixName,
                        ManualCode = x.ManualCode,
                        PK_ID_MANUAL_SFX_MAP = x.PK_ID_MANUAL_SFX_MAP, 
                        IsSelected = SelectedSuffixLists.Any(sel =>
                            sel.SuffixName == x.SuffixName && sel.ManualCode == x.ManualCode)
                    })
                );

                var popup = new HenkatenSuffixSelectionPopup(tempSuffixList, selectedItems =>
                {
                    var newlySelected = selectedItems
                        .Where(item => item.IsSelected)
                        .GroupBy(item => new { item.SuffixName, item.ManualCode })
                        .Select(group => group.First())
                        .ToList();

                    SelectedSuffixLists.Clear();
                    foreach (var item in newlySelected)
                    {
                        if (!SelectedSuffixLists.Any(x =>
                            x.SuffixName == item.SuffixName && x.ManualCode == item.ManualCode))
                        {
                            SelectedSuffixLists.Add(new HenkatenSuffixModel
                            {
                                SuffixId = item.SuffixId,
                                SuffixName = item.SuffixName,
                                ManualCode = item.ManualCode,
                                PK_ID_MANUAL_SFX_MAP = item.PK_ID_MANUAL_SFX_MAP, 
                                IsSelected = true
                            });
                        }
                    }

                    foreach (var suffix in SuffixLists)
                    {
                        suffix.IsSelected = SelectedSuffixLists.Any(x =>
                            x.SuffixName == suffix.SuffixName && x.ManualCode == suffix.ManualCode);
                    }

                    IsSuffixItemsVisible = SelectedSuffixLists.Count > 0;
                    IsSuffixPlaceHolderVisible = SelectedSuffixLists.Count == 0;

                    ColorLists.Clear();
                    SelectedColorLists.Clear();
                    DisplayedColorItems.Clear();
                    IsColorPlaceHolderVisible = true;
                    FilterColorFromSuffix();
                });

                await PopupNavigation.Instance.PushAsync(popup);
            }
            catch (Exception ex)
            {
               
            }
        }

        private async void OnSelectColorDropdownClicked()
        {
            bool isAllSelected = false;
            try
            {
                isAllSelected = SelectedColorLists.Any(x => x.ColorName == "All Colors of Selected Suffix");

                var activeSuffixList = SelectedSuffixLists.Any(s => s.IsSelected)
                    ? SelectedSuffixLists.Where(s => s.IsSelected)
                    : SelectedSuffixLists;

                var colorWithSuffixList = new ObservableCollection<HenkatenColorModel>();
                bool autoSelectNoColor = GlobalSettings.Instance.IsSubAssyLine && !GlobalSettings.Instance.IsColorRequired;

                foreach (var suffix in activeSuffixList)
                {
                    string basePrefix = suffix.SuffixName.Length >= 2 ? suffix.SuffixName.Substring(0, 2) : suffix.SuffixName;

                    var baseMappedColors = ColorLists
                        .Where(c => c.Suffix.StartsWith(basePrefix, StringComparison.OrdinalIgnoreCase))
                        .GroupBy(c => c.ColorId)
                        .Select(g => g.First())
                        .ToList();

                    var manualCodes = SelectedSuffixLists
                        .Where(x => x.SuffixId == suffix.SuffixId)
                        .Select(x => x.ManualCode)
                        .Distinct()
                        .ToList();

                    foreach (var manualCode in manualCodes)
                    {
                        foreach (var color in baseMappedColors)
                        {
                            bool isNoColor = color.ColorName.Trim().ToUpper() == "NO COLOR";

                            if (autoSelectNoColor && isNoColor)
                            {
                                if (!colorWithSuffixList.Any(c =>
                                    c.ColorId == color.ColorId &&
                                    c.SuffixId == suffix.SuffixId &&
                                    c.ManualCode == manualCode))
                                {
                                    colorWithSuffixList.Add(new HenkatenColorModel
                                    {
                                        ColorName = color.ColorName,
                                        ColorId = color.ColorId,
                                        Suffix = suffix.SuffixName,
                                        SuffixId = suffix.SuffixId,
                                        ManualCode = manualCode,
                                        PK_ID_MANUAL_SFX_MAP = App.Database.GetManualIdBySuffixAndCode(suffix.SuffixId, manualCode),
                                        IsSelected = true
                                    });
                                }
                            }
                            else if (!autoSelectNoColor && !isNoColor)
                            {
                                bool isPreSelected = isAllSelected || SelectedColorLists.Any(x =>
                                    x.ColorId == color.ColorId &&
                                    x.SuffixId == suffix.SuffixId &&
                                    x.ManualCode == manualCode);

                                if (!colorWithSuffixList.Any(c =>
                                    c.ColorId == color.ColorId &&
                                    c.SuffixId == suffix.SuffixId &&
                                    c.ManualCode == manualCode))
                                {
                                    colorWithSuffixList.Add(new HenkatenColorModel
                                    {
                                        ColorName = color.ColorName,
                                        ColorId = color.ColorId,
                                        Suffix = suffix.SuffixName,
                                        SuffixId = suffix.SuffixId,
                                        ManualCode = manualCode,
                                        PK_ID_MANUAL_SFX_MAP = App.Database.GetManualIdBySuffixAndCode(suffix.SuffixId, manualCode),
                                        IsSelected = isPreSelected
                                    });
                                }
                            }
                        }
                    }
                }

                IsSuffixDropdownEnabled = !autoSelectNoColor;

                var popup = new HenkatenColorSelectionPopup(colorWithSuffixList, isAllSelected, (selectedItems, allColorsSuffixSelected) =>
                {
                    SelectedColorLists.Clear();

                    var selectedColorTempList = new ObservableCollection<HenkatenColorModel>();

                    if (allColorsSuffixSelected)
                    {
                        var distinctColorList = ColorLists
                            .GroupBy(c => new { c.ColorId, c.SuffixId })
                            .Select(g => g.First())
                            .ToList();

                        foreach (var suffix in activeSuffixList)
                        {
                            string basePrefix = suffix.SuffixName.Length >= 2 ? suffix.SuffixName.Substring(0, 2) : suffix.SuffixName;
                            var manualCodes = SelectedSuffixLists
                                .Where(x => x.SuffixId == suffix.SuffixId)
                                .Select(x => x.ManualCode)
                                .Distinct()
                                .ToList();

                            foreach (var manualCode in manualCodes)
                            {
                                foreach (var color in distinctColorList
                                    .Where(c => c.Suffix.StartsWith(basePrefix, StringComparison.OrdinalIgnoreCase)))
                                {
                                    bool isNoColor = color.ColorName.Trim().ToUpper() == "NO COLOR";

                                    if (!selectedColorTempList.Any(c => c.ColorId == color.ColorId && c.SuffixId == suffix.SuffixId && c.ManualCode == manualCode))
                                    {
                                        if ((autoSelectNoColor && isNoColor) || (!autoSelectNoColor && !isNoColor))
                                        {
                                            selectedColorTempList.Add(new HenkatenColorModel
                                            {
                                                ColorName = color.ColorName,
                                                ColorId = color.ColorId,
                                                Suffix = suffix.SuffixName,
                                                SuffixId = suffix.SuffixId,
                                                ManualCode = manualCode,
                                                PK_ID_MANUAL_SFX_MAP = App.Database.GetManualIdBySuffixAndCode(suffix.SuffixId, manualCode),
                                                IsSelected = true
                                            });
                                        }
                                    }
                                }
                            }
                        }

                        SelectedColorLists = selectedColorTempList;

                        DisplayedColorItems = new ObservableCollection<HenkatenColorModel>
                {
                    new HenkatenColorModel { ColorName = "All Colors of Selected Suffix" }
                };
                    }
                    else
                    {
                        foreach (var item in selectedItems)
                        {
                            if (item.IsSelected &&
                                item.ColorName != "All Colors of Selected Suffix" &&
                                !selectedColorTempList.Any(c => c.ColorId == item.ColorId && c.SuffixId == item.SuffixId && c.ManualCode == item.ManualCode))
                            {
                                selectedColorTempList.Add(new HenkatenColorModel
                                {
                                    ColorName = item.ColorName,
                                    ColorId = item.ColorId,
                                    Suffix = item.Suffix,
                                    SuffixId = item.SuffixId,
                                    ManualCode = item.ManualCode,
                                    PK_ID_MANUAL_SFX_MAP = App.Database.GetManualIdBySuffixAndCode(item.SuffixId, item.ManualCode),
                                    IsSelected = true
                                });
                            }
                        }

                        SelectedColorLists = selectedColorTempList;
                        DisplayedColorItems = new ObservableCollection<HenkatenColorModel>(SelectedColorLists);
                    }

                    IsColorItemsVisible = SelectedColorLists.Any(x => x.ColorName != "All Colors of Selected Suffix");
                    IsColorPlaceHolderVisible = !SelectedColorLists.Any();
                }, SelectedSuffixLists);

                await PopupNavigation.Instance.PushAsync(popup);
            }
            catch (Exception ex)
            {
            }
        }



        private void RemoveRespectiveType(string type)
        {
            if (RespectiveTypeStringList.Contains(type))
                RespectiveTypeStringList.Remove(type);
            if (SelectedTypes.Contains(type))
                SelectedTypes.Remove(type);

            var item = RespectiveTypes.FirstOrDefault(x => x.RespectiveTypeName == type);
            if (item != null)
                item.IsSelected = false;

            var id = App.Database.GetIDForRespectiveType(SelectedTable, type, SelectedColumn);

            switch (SelectedTable)
            {
                case "TB_M_ENGINE_TYPE":
                    VehicleSuffixModel.ENGINE_TYPE_ID.Remove(id);
                    break;
                case "TB_M_BRAND_NAME":
                    VehicleSuffixModel.BRAND_TYPE_ID.Remove(id);
                    break;
                case "TB_M_TRANSMISSION_TYPE":
                    VehicleSuffixModel.TRANSMISSION_TYPE_ID.Remove(id);
                    break;
                case "TB_M_DRIVE_TYPE":
                    VehicleSuffixModel.DRIVE_TYPE_ID.Remove(id);
                    break;
                case "TB_M_HANDLE_TYPE":
                    VehicleSuffixModel.HANDLE_TYPE_ID.Remove(id);
                    break;
                case "TB_M_FUEL_TYPE":
                    VehicleSuffixModel.FUEL_TYPE_ID.Remove(id);
                    break;
                case "TB_M_GRADE_TYPE":
                    VehicleSuffixModel.GRADE_TYPE_ID.Remove(id);
                    break;
                case "TB_M_DESTINATION":
                    VehicleSuffixModel.DESTINATION_TYPE_ID.Remove(id);
                    break;
                case "TB_M_EMISSION_TYPE":
                    VehicleSuffixModel.EMISSION_TYPE_ID.Remove(id);
                    break;
            }
            SuffixLists.Clear();
            SelectedSuffixLists.Clear();
            ColorLists.Clear();
            SelectedColorLists.Clear();
            DisplayedColorItems.Clear();
            IsColorPlaceHolderVisible = true;
            IsColorDropdownEnabled = false;
            FilterSuffixList(VehicleSuffixModel);
        }

        private void RemoveSelectedType(string type)
        {
            if (SelectedTypes.Contains(type))
                SelectedTypes.Remove(type);
        }
        private void RemoveSuffixType(HenkatenSuffixModel type)
        {
            if (IsSuffixClearBtnEnabled)
            {
                var selectedMatch = SelectedSuffixLists.FirstOrDefault(s => s.SuffixId == type.SuffixId);
                if (selectedMatch != null)
                    SelectedSuffixLists.Remove(selectedMatch);

                var mainListMatch = SuffixLists.FirstOrDefault(s => s.SuffixId == type.SuffixId);
                if (mainListMatch != null)
                    mainListMatch.IsSelected = false;

                ColorLists.Clear();
                SelectedColorLists.Clear();
                DisplayedColorItems.Clear();
                IsColorPlaceHolderVisible = true;
                FilterColorFromSuffix();
            }
        }
        private void RemoveColorType(HenkatenColorModel type)
        {
            if (IsColorClearBtnEnabled)
            {
                var selectedMatch = SelectedColorLists.FirstOrDefault(c => c.ColorId == type.ColorId && c.SuffixId == type.SuffixId);
                if (selectedMatch != null)
                    SelectedColorLists.Remove(selectedMatch);

                var displayedMatch = DisplayedColorItems.FirstOrDefault(c => c.ColorId == type.ColorId && c.SuffixId == type.SuffixId);
                if (displayedMatch != null)
                    DisplayedColorItems.Remove(displayedMatch);

                var colorMatch = ColorLists.FirstOrDefault(c => c.ColorId == type.ColorId && c.SuffixId == type.SuffixId);
                if (colorMatch != null)
                    colorMatch.IsSelected = false;
            }
        }
        private void ClearSelectedTypes()
        {
            try
            {

                SelectedTypes.Clear();
                RespectiveTypeStringList.Clear();
                SelectedSuffixLists.Clear();
                SuffixLists.Clear();
                SelectedColorLists.Clear();
                DisplayedColorItems.Clear();
                ColorLists.Clear();
                TypeIndex = 0;
                IsSelectedTypeEnabled = false;
                IsRespectiveTypePlaceHolderVisible = true;
                IsRespectiveDropdownEnabled = false;
                IsSuffixDropdownEnabled = false;
                IsSuffixPlaceHolderVisible = true;
                IsSuffixItemsVisible = false;
                IsColorDropdownEnabled = false;
                IsColorItemsVisible = false;
                IsColorPlaceHolderVisible = true;
                VehicleSuffixModel = new VehicleSuffixModel();
                VehicleSuffixModel = new VehicleSuffixModel();
                VehicleSuffixModel.EMISSION_TYPE_ID = new List<int>();
                VehicleSuffixModel.BRAND_TYPE_ID = new List<int>();
                VehicleSuffixModel.ENGINE_TYPE_ID = new List<int>();
                VehicleSuffixModel.HANDLE_TYPE_ID = new List<int>();
                VehicleSuffixModel.GRADE_TYPE_ID = new List<int>();
                VehicleSuffixModel.FUEL_TYPE_ID = new List<int>();
                VehicleSuffixModel.TRANSMISSION_TYPE_ID = new List<int>();
                VehicleSuffixModel.DESTINATION_TYPE_ID = new List<int>();
                VehicleSuffixModel.DRIVE_TYPE_ID = new List<int>();
            }
            catch (Exception ex) { }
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
                App.WriteLog.Log("Capture Defect: Constructor" + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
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
                App.Database.ClearAllDefects();
                GlobalSettings.Instance.GlobalSpecList = null;
                GlobalSettings.Instance.IsDeclaration = false;
                App.Database.ClearHenkatenDetails();
                await NavigationService.NavigateAsync("HenkatenListPage");

            }
        }

        public async Task SubmitAction()
        {
            if (!CanExecute)
                return;

            CanExecute = false;
            UserDialogs.Instance.ShowLoading("Adding Henkaten...");

            try
            {
                if (IsRandomChecked || IsCriteriaChecked)
                {
                    if (IsCriteriaChecked)
                    {
                        bool isValidCriteria = (SelectedTypes != null && SelectedTypes.Count > 0);
                        bool isValidSuffix = SelectedSuffixLists != null && SelectedSuffixLists.Count > 0;
                        bool isValidColor = SelectedColorLists != null && SelectedColorLists.Count > 0;

                        if (((SelectedTypes == null || SelectedTypes.Count == 0) && ModelIndex == 1) ||
                            (isValidCriteria && isValidSuffix && isValidColor))
                        {
                            var popup = new HenkatenSuffixConfirmationPopup(NavigationService);

                            popup.OnPopupClosed += async (s, response) =>
                            {
                                if (response == "YES")
                                {
                                    ProcessSubmitValidation();
                                }
                            };

                            await PopupNavigation.Instance.PushAsync(popup);
                        }
                        else if (!isValidSuffix && ModelIndex > 0)
                        {
                            await _pageDialogService.DisplayAlertAsync("Alert", "Please select suffix to proceed", StringResource.OkText);
                        }
                        else if (!GlobalSettings.Instance.IsColorRequired &&
                                 !isValidColor && ModelIndex > 0)
                        {
                            await _pageDialogService.DisplayAlertAsync("Alert", "Please select color to proceed", StringResource.OkText);
                        }
                        else if (ModelIndex == 0)
                        {
                            await _pageDialogService.DisplayAlertAsync("Alert", "Please enter required Model", StringResource.OkText);
                        }
                        else
                        {
                            await _pageDialogService.DisplayAlertAsync("Alert", "Please enter required fields", StringResource.OkText);
                        }
                    }
                    else
                    {
                        ProcessSubmitValidation();
                    }
                }
                else
                {
                    await _pageDialogService.DisplayAlertAsync("Alert", "Please select criteria", StringResource.OkText);
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Henkaten Criteria :SubmitAction " + ex.Message, ex.Source,
                                 GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
                CanExecute = true;
            }
        }
        public void UpdateSelectedTypes(List<RespectiveTypeModel> selectedItems)
        {
            SelectedTypes.Clear();
            foreach (var item in selectedItems)
            {
                SelectedTypes.Add(item.RespectiveTypeName);
            }
        }
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private async void ProcessSubmitValidation()
        {
            try
            {
                var henkatendetails = App.Database.GetAddHenkatenDetails();
                var selectedTypes = SelectedTypes?.ToList() ?? new List<string>();

                henkatendetails.SELECTED_TYPES = string.Join(", ", selectedTypes);
                henkatendetails.SELECTED_CRITERIA = IsRandomChecked ? 1 : (IsCriteriaChecked ? 2 : 0);
                App.Database.SaveHenkatenAddDetails(henkatendetails);

                // Save suffix details
                App.Database.DeleteHenkatenSuffixDetails();
                foreach (var item in SelectedSuffixLists)
                {
                    var suffixDetails = new TB_R_HENKATEN_SUFFIX_DETAILS
                    {
                        PK_ID_HENKATEN = 1,
                        PK_ID_SUFFIX = item.SuffixId,
                        MANUAL_CODE = item.ManualCode,
                        PK_ID_MANUAL_SFX_MAP = item.PK_ID_MANUAL_SFX_MAP
                    };
                    App.Database.SaveHenkatenSuffixDetails(suffixDetails);
                }

                App.Database.DeleteHenkatenColorDetails();

                if (SelectedColorLists.Any(x => x.ColorName == "All Colors of Selected Suffix"))
                {
                    var uniqueColors = new HashSet<string>();

                    foreach (var suffix in SelectedSuffixLists)
                    {
                        var colors = App.Database.GetColorsForSelectedSuffix(suffix.SuffixId);
                        foreach (var color in colors)
                        {
                            uniqueColors.Add(color);
                        }
                    }

                    foreach (var color in uniqueColors)
                    {
                        var henkatenColorDetails = new TB_R_HENKATEN_COLOR_DETAILS
                        {
                            PK_ID_HENKATEN = 1,
                            COLOR_NAME = color,
                            PK_ID_COLOR = 0, 
                            PK_ID_MANUAL_SFX_MAP = 0
                        };
                        App.Database.SaveHenkatenColorDetails(henkatenColorDetails);
                    }
                }
                else
                {
                    foreach (var item in SelectedColorLists)
                    {
                        var matchingSuffix = SelectedSuffixLists.FirstOrDefault(s =>
                            s.SuffixId == item.SuffixId &&
                            s.ManualCode == item.ManualCode);

                        var colorDetails = new TB_R_HENKATEN_COLOR_DETAILS
                        {
                            PK_ID_HENKATEN = 1,
                            COLOR_NAME = item.ColorName,
                            PK_ID_COLOR = item.ColorId,
                            PK_ID_MANUAL_SFX_MAP = matchingSuffix?.PK_ID_MANUAL_SFX_MAP ?? 0
                        };
                        App.Database.SaveHenkatenColorDetails(colorDetails);
                    }
                }

                GlobalSettings.Instance.IsAddHenkaten = true;
                await NavigationService.NavigateAsync("VehicleScanPage");
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Henkaten Criteria :ProcessSubmitValidation " + ex.Message, ex.Source,
                                 GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        private void FilteredRespectiveListByTypeMaster(int TypeId)
        {
            try
            {

                var selecteditem = TypeList.Where(x => x.PK_ID-- == TypeId).FirstOrDefault();
                var filteredTableName = selecteditem.TYPEOFTYPEMASTER;
                SelectedTable = selecteditem.TABLENAME;
                SelectedColumn = selecteditem.COLUMNNAME;
                SelectedTypeName = selecteditem.TYPEOFTYPEMASTER;
                //var filteredColumnName = App.Database.GetColumnNameForTable(filteredTableName.ToString());
                var FilteredRespectiveList = App.Database.GetRespectiveList(filteredTableName);
                RespectiveTypes = new ObservableCollection<RespectiveTypeModel>();
                if (FilteredRespectiveList != null && FilteredRespectiveList.Count > 0)
                {
                    foreach (var item in FilteredRespectiveList)
                    {
                        RespectiveTypeModel respectiveTypeModel = new RespectiveTypeModel();
                        if (SelectedTable == "TB_M_ENGINE_TYPE")
                        {
                            var id = App.Database.FilterTypeNamesFromSuffix(SelectedTable, item, SelectedColumn, "PK_ID_ENGINE_TYPE", PK_ID_MODEL);
                            if (id)
                            {
                                respectiveTypeModel.RespectiveTypeName = item;
                                RespectiveTypes.Add(respectiveTypeModel);
                            }

                        }
                        else if (SelectedTable == "TB_M_BRAND_NAME")
                        {
                            var id = App.Database.FilterTypeNamesFromSuffix(SelectedTable, item, SelectedColumn, "PK_ID_BRAND_NAME", PK_ID_MODEL);
                            if (id)
                            {
                                respectiveTypeModel.RespectiveTypeName = item;
                                RespectiveTypes.Add(respectiveTypeModel);
                            }
                        }
                        else if (SelectedTable == "TB_M_TRANSMISSION_TYPE")
                        {
                            var id = App.Database.FilterTypeNamesFromSuffix(SelectedTable, item, SelectedColumn, "PK_ID_TRANSMISSION_TYPE", PK_ID_MODEL);
                            if (id)
                            {
                                respectiveTypeModel.RespectiveTypeName = item;
                                RespectiveTypes.Add(respectiveTypeModel);
                            }
                        }
                        else if (SelectedTable == "TB_M_DRIVE_TYPE")
                        {
                            var id = App.Database.FilterTypeNamesFromSuffix(SelectedTable, item, SelectedColumn, "PK_ID_DRIVE_TYPE", PK_ID_MODEL);
                            if (id)
                            {
                                respectiveTypeModel.RespectiveTypeName = item;
                                RespectiveTypes.Add(respectiveTypeModel);
                            }
                        }
                        else if (SelectedTable == "TB_M_HANDLE_TYPE")
                        {
                            var id = App.Database.FilterTypeNamesFromSuffix(SelectedTable, item, SelectedColumn, "PK_ID_HANDLE_TYPE", PK_ID_MODEL);
                            if (id)
                            {
                                respectiveTypeModel.RespectiveTypeName = item;
                                RespectiveTypes.Add(respectiveTypeModel);
                            }
                        }
                        else if (SelectedTable == "TB_M_FUEL_TYPE")
                        {
                            var id = App.Database.FilterTypeNamesFromSuffix(SelectedTable, item, SelectedColumn, "PK_ID_FUEL_TYPE", PK_ID_MODEL);
                            if (id)
                            {
                                respectiveTypeModel.RespectiveTypeName = item;
                                RespectiveTypes.Add(respectiveTypeModel);
                            }
                        }
                        else if (SelectedTable == "TB_M_GRADE_TYPE")
                        {
                            var id = App.Database.FilterTypeNamesFromSuffix(SelectedTable, item, SelectedColumn, "PK_ID_GRADE_TYPE", PK_ID_MODEL);
                            if (id)
                            {
                                respectiveTypeModel.RespectiveTypeName = item;
                                RespectiveTypes.Add(respectiveTypeModel);
                            }
                        }
                        else if (SelectedTable == "TB_M_DESTINATION")
                        {
                            var id = App.Database.FilterTypeNamesFromSuffix(SelectedTable, item, SelectedColumn, "PK_ID_DESTINATION", PK_ID_MODEL);
                            if (id)
                            {
                                respectiveTypeModel.RespectiveTypeName = item;
                                RespectiveTypes.Add(respectiveTypeModel);
                            }
                        }
                        else if (SelectedTable == "TB_M_EMISSION_TYPE")
                        {
                            var id = App.Database.FilterTypeNamesFromSuffix(SelectedTable, item, SelectedColumn, "PK_ID_EMISSION_TYPE", PK_ID_MODEL);
                            if (id)
                            {
                                respectiveTypeModel.RespectiveTypeName = item;
                                RespectiveTypes.Add(respectiveTypeModel);
                            }
                        }

                    }


                }







            }
            catch (Exception ex) { }

        }

        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            if (parameters.ContainsKey("AppliedCriteria"))
            {
                var action = parameters["AppliedCriteria"] as string;
                if (action == "HenkatenSelectionCriteriaPage" && parameters.ContainsKey("PK_ID_HENKATEN"))
                {
                    PK_ID_HENKATEN = (double)parameters["PK_ID_HENKATEN"];
                    var getHenkathenAppliedCriteriasIP = new GetHenkathenAppliedCriteriasIP { userId = GlobalSettings.Instance.GlobalUserID, processCode = GlobalSettings.Instance.GlobalProcessCode, deviceId = GlobalSettings.Instance.Device_ID, source = "mobile" };

                    getHenkathenAppliedCriteriasIP.pk_Id_Henkaten = parameters.GetValue<int>("PK_ID_HENKATEN");
                    
                    OnLoadAppliedCriterias(getHenkathenAppliedCriteriasIP);
                    IsCheckBoxStackEnabled = false;
                    IsSubmitVisible = false;
                    IsCloseVisible = true;
                    IsColorClearBtnEnabled = false;
                    IsSuffixClearBtnEnabled = false;
                }


            }
            else
            {
                IsSubmitVisible = true;
                IsCloseVisible = false;
                IsColorClearBtnEnabled = true;
                IsSuffixClearBtnEnabled = true;
                ClearSelectedTypes();
                ModelIndex = 0;
                TypeIndex = 0;
                IsModelEnabled = false;
                IsTypeEnabled = false;
                IsSuffixDropdownEnabled = false;
                IsColorDropdownEnabled = false;
                IsClearEnabled = true;
                IsSelectedTypeEnabled = false;
                IsCheckBoxStackEnabled = true;
                if(!IsRandomChecked && !IsCriteriaChecked)
                {
                    AlertText = "Please select Henkaten Type: Random Or Criteria";
                    Alert = true;
                }
                else
                {
                    AlertText = "";
                    Alert = false;
                }
                

            }
        }
        async void OnLoadSelectionCriteria()
        {
            RespectiveTypeStringList = new ObservableCollection<string>();
            SelectedTypes = new ObservableCollection<string>();
            RespectiveTypes = new ObservableCollection<RespectiveTypeModel>();
        }
        async void OnLoadAppliedCriterias(GetHenkathenAppliedCriteriasIP getHenkathenAppliedCriteriasIP)
        {
            UserDialogs.Instance.ShowLoading("Loading..");
            try
            {
                var response = await _vdemServices.GetHenkathenAppliedCriterias(getHenkathenAppliedCriteriasIP);
                if (response != null)
                {
                    if (response.selectionCriteria == 1)
                    {
                        IsRandomChecked = true;
                        IsCriteriaChecked = false;
                    }
                    else if (response.selectionCriteria == 2)
                    {
                        IsRandomChecked = false;
                        IsCriteriaChecked = true;
                    }
                    if (response.selectionCriteria == 1 || (response.selectionCriteria == 2 || response.selectionCriteria == 3 && response.suffix != null && response.color != null && response.suffix.Count > 0 && response.color.Count > 0 && response.selected_Type.Count > 0))
                    {
                        if (response.model != null && response.model.Count > 0)
                        {
                            ModelIndex = ModelList.FindIndex(x => x.PK_ID == response.model[0]) + 2;

                        }
                        else
                        {
                            ModelIndex = 1;
                        }
                        IsTypeEnabled = false;
                        SelectedSuffixLists = new ObservableCollection<HenkatenSuffixModel>(
                                                response.suffix.Select(s => new HenkatenSuffixModel { SuffixName = s }));

                        DisplayedColorItems = new ObservableCollection<HenkatenColorModel>(
                                     response.color.Select(c => new HenkatenColorModel { ColorName = c }));

                        SelectedTypes = new ObservableCollection<string>();
                        foreach (var type in response.selected_Type)
                        {
                            SelectedTypes.Add(type);
                        }
                        IsModelEnabled = false;
                        IsTypeEnabled = false;
                        IsSuffixDropdownEnabled = false;
                        IsColorDropdownEnabled = false;
                        

                        IsSuffixPlaceHolderVisible = false;
                        IsSuffixDropdownEnabled = false;
                        IsSuffixItemsVisible = true;

                        IsColorPlaceHolderVisible = false;
                        IsColorDropdownEnabled = false;
                        IsColorItemsVisible = true;

                    }




                }

            }
            catch (Exception ex)
            {

            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }
    }
}
