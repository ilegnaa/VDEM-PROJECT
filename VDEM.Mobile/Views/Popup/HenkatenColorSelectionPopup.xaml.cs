using Rg.Plugins.Popup.Pages;
using System;
using System.Collections.ObjectModel;
using VDEM.Mobile.Models;
using VDEM.Mobile.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views.Popup
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class HenkatenColorSelectionPopup : PopupPage
    {
        HenkatenColorSelectionViewModel viewModel;

        public HenkatenColorSelectionPopup(
            ObservableCollection<HenkatenColorModel> colorLists,
            bool isAllColorsSelected,
            Action<ObservableCollection<HenkatenColorModel>, bool> onCloseAction,
            ObservableCollection<HenkatenSuffixModel> selectedSuffixLists)
        {
            try
            {
                InitializeComponent();
                BindingContext = viewModel = new HenkatenColorSelectionViewModel(
                    colorLists,
                    isAllColorsSelected,
                    onCloseAction,
                    selectedSuffixLists);
            }
            catch(Exception ex)
            {

            }
        }

        private void Color_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            try
            {
                viewModel.UpdateSelectAllCheckbox();
            }
            catch (Exception ex)
            {
                // Optional: log or handle error
            }
        }

        private void SelectAll_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            try
            {
                viewModel.SelectAllChecked();
            }
            catch (Exception ex)
            {
                // Optional: log or handle error
            }
        }
    }
}
