using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows.Input;
using VDEM.Mobile.Models;
using Xamarin.Forms;
using Rg.Plugins.Popup.Services;
using System.ComponentModel;

namespace VDEM.Mobile.ViewModels
{

    public class HenkatenSuffixSelectionViewModel:INotifyPropertyChanged
    {
        public ObservableCollection<HenkatenSuffixModel> SuffixList { get;  }
        public ICommand CloseCommand { get; set; }
        public ICommand BackCommand { get; set; }
        public event PropertyChangedEventHandler PropertyChanged;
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

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private bool _isAllSelected;
        public bool IsAllSelected
        {
            get => _isAllSelected;
            set
            {
                if (_isAllSelected != value)
                {
                    _isAllSelected = value;
                    OnPropertyChanged(nameof(IsAllSelected));

                   
                }
            }
        }

        public HenkatenSuffixSelectionViewModel(ObservableCollection<HenkatenSuffixModel> selectedSuffix, Action<List<HenkatenSuffixModel>> closePopup)
        {
            SuffixList = selectedSuffix;
            CloseCommand = new Command(async () =>
            {
                var SelectedItems = SuffixList.ToList();
                closePopup?.Invoke(SelectedItems);
                await PopupNavigation.Instance.PopAsync(); 
            });
            BackCommand = new Command(async () =>
            {
                await PopupNavigation.Instance.PopAsync(); 
            });

        }
        public void SelectAllChecked()
        {
            try
            {
                IsSelectAllProcessing = true;
                if (!IsIndividualCheckboxProcessing)
                {
                    foreach (var process in SuffixList)
                    {
                        if (IsAllSelected)
                        {
                            process.IsSelected = IsAllSelected;
                        }
                        else
                        {
                            process.IsSelected = false;
                        }

                    }

                }
                IsSelectAllProcessing = false;
                

            }
            catch (Exception ex)
            {

            }
        }
        public void UpdateSelectAllCheckbox()
        {
            try
            {
                IsIndividualCheckboxProcessing = true;
                if (!IsSelectAllProcessing)
                {

                    IsAllSelected = SuffixList.All(item => item.IsSelected);
                    OnPropertyChanged(nameof(IsAllSelected));
                    

                }

                
                IsIndividualCheckboxProcessing = false;
            }
            catch (Exception ex)
            {
                // Handle the exception
            }
           

        }


    }
}
