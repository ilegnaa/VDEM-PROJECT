using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using VDEM.Mobile.Models;
using Xamarin.Forms;
using Rg.Plugins.Popup.Services;

namespace VDEM.Mobile.ViewModels
{
    public class HenkatenColorSelectionViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<HenkatenColorModel> ColorList { get; private set; }
        public ObservableCollection<HenkatenColorModel> FilteredColorList { get; private set; } = new ObservableCollection<HenkatenColorModel>();
        public ObservableCollection<HenkatenSuffixModel> SelectedSuffixLists { get; private set; }

        public ICommand CloseCommand { get; private set; }
        public ICommand BackCommand { get; private set; }

        private bool _isAllColorsSelected;
        public bool IsAllColorsSelected
        {
            get => _isAllColorsSelected;
            set
            {
                if (_isAllColorsSelected != value)
                {
                    _isAllColorsSelected = value;
                    OnPropertyChanged(nameof(IsAllColorsSelected));
                    SelectAllChecked();
                    UpdateControlState();
                }
            }
        }

        private bool _isSelectAllProcessing;
        public bool IsSelectAllProcessing
        {
            get => _isSelectAllProcessing;
            set
            {
                if (_isSelectAllProcessing != value)
                {
                    _isSelectAllProcessing = value;
                    OnPropertyChanged(nameof(IsSelectAllProcessing));
                }
            }
        }

        private bool _isIndividualCheckboxProcessing;
        public bool IsIndividualCheckboxProcessing
        {
            get => _isIndividualCheckboxProcessing;
            set
            {
                if (_isIndividualCheckboxProcessing != value)
                {
                    _isIndividualCheckboxProcessing = value;
                    OnPropertyChanged(nameof(IsIndividualCheckboxProcessing));
                }
            }
        }

        private bool _isSelectAllCheckboxEnabled = true;
        public bool IsSelectAllCheckboxEnabled
        {
            get => _isSelectAllCheckboxEnabled;
            set
            {
                if (_isSelectAllCheckboxEnabled != value)
                {
                    _isSelectAllCheckboxEnabled = value;
                    OnPropertyChanged(nameof(IsSelectAllCheckboxEnabled));
                }
            }
        }

        private bool _isSuffixPickerEnabled = true;
        public bool IsSuffixPickerEnabled
        {
            get => _isSuffixPickerEnabled;
            set
            {
                if (_isSuffixPickerEnabled != value)
                {
                    _isSuffixPickerEnabled = value;
                    OnPropertyChanged(nameof(IsSuffixPickerEnabled));
                }
            }
        }

        private List<string> _selectedSuffixNames = new List<string>();
        public List<string> SelectedSuffixNames
        {
            get => _selectedSuffixNames;
            set
            {
                _selectedSuffixNames = value;
                OnPropertyChanged(nameof(SelectedSuffixNames));
            }
        }

        private string _selectedSuffix;
        public string SelectedSuffix
        {
            get => _selectedSuffix;
            set
            {
                if (_selectedSuffix != value)
                {
                    _selectedSuffix = value;
                    OnPropertyChanged(nameof(SelectedSuffix));
                    FilterColorsBySelectedSuffix();
                }
            }
        }

        public HenkatenColorSelectionViewModel(
            ObservableCollection<HenkatenColorModel> colorList,
            bool isAllColorsSuffixSelected,
            Action<ObservableCollection<HenkatenColorModel>, bool> closePopup,
            ObservableCollection<HenkatenSuffixModel> selectedSuffixLists)
        {
            try
            {
                ColorList = colorList;
                SelectedSuffixLists = selectedSuffixLists;

                SelectedSuffixNames = SelectedSuffixLists
                    .Where(s => s.IsSelected)
                    .Select(s => s.DisplayText)
                    .ToList();

                foreach (var color in ColorList)
                {
                    color.PropertyChanged += (sender, args) =>
                    {
                        if (args.PropertyName == nameof(HenkatenColorModel.IsSelected))
                        {
                            UpdateSelectAllCheckbox();
                        }
                    };
                }

                CloseCommand = new Command(async () =>
                {
                    closePopup?.Invoke(ColorList, IsAllColorsSelected);
                    await PopupNavigation.Instance.PopAsync();
                });

                BackCommand = new Command(async () =>
                {
                    await PopupNavigation.Instance.PopAsync();
                });

                IsAllColorsSelected = isAllColorsSuffixSelected;
                FilterColorsBySelectedSuffix();
                UpdateControlState();
            }
            catch (Exception ex)
            {
                // handle/log if needed
            }
        }

        private void FilterColorsBySelectedSuffix()
        {
            FilteredColorList.Clear();

            var filtered = string.IsNullOrWhiteSpace(SelectedSuffix)
                ? ColorList
                : new ObservableCollection<HenkatenColorModel>(
                    ColorList.Where(c =>
                        SelectedSuffixLists.Any(s =>
                            s.DisplayText == SelectedSuffix &&
                            $"{c.Suffix}{c.ManualCode}".Replace("#", "").Trim()
                                == s.DisplayText)));

            foreach (var item in filtered)
            {
                item.IsEnabled = true;
                FilteredColorList.Add(item);
            }

            UpdateSelectAllCheckbox();
            IsSelectAllCheckboxEnabled = FilteredColorList.Any();
        }

        public void SelectAllChecked()
        {
            try
            {
                IsSelectAllProcessing = true;

                if (!IsIndividualCheckboxProcessing)
                {
                    foreach (var color in ColorList)
                    {
                        color.IsSelected = IsAllColorsSelected;
                        color.IsEnabled = true;
                    }

                    SelectedSuffix = null;
                }

                FilterColorsBySelectedSuffix();
            }
            finally
            {
                IsSelectAllProcessing = false;
            }
        }

        public void UpdateSelectAllCheckbox()
        {
            try
            {
                IsIndividualCheckboxProcessing = true;

                if (!IsSelectAllProcessing)
                {
                    bool allSelected = ColorList.All(c => c.IsSelected);

                    if (_isAllColorsSelected != allSelected)
                    {
                        _isAllColorsSelected = allSelected;
                        OnPropertyChanged(nameof(IsAllColorsSelected));
                    }

                    IsSelectAllCheckboxEnabled = ColorList.Any(c => c.IsSelected || c.IsEnabled);
                }
            }
            finally
            {
                IsIndividualCheckboxProcessing = false;
            }

            UpdateControlState();
        }

        private void UpdateControlState()
        {
            IsSuffixPickerEnabled = !IsAllColorsSelected;
        }

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
