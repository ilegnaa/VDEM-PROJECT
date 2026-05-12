using Rg.Plugins.Popup.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Models;
using VDEM.Mobile.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using static Android.Graphics.ColorSpace;

namespace VDEM.Mobile.Views.Popup
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    
    public partial class HenkatenSuffixSelectionPopup : PopupPage
    {
        HenkatenSuffixSelectionViewModel model;
        public HenkatenSuffixSelectionPopup(ObservableCollection<HenkatenSuffixModel> selectedSuffix, Action<List<HenkatenSuffixModel>> onCloseAction)
        {
            InitializeComponent();
            BindingContext = model = new HenkatenSuffixSelectionViewModel(selectedSuffix, onCloseAction);
        }

        private void SelectAll_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            try
            {
                model.SelectAllChecked();

            }
            catch(Exception ex)
            {

            }

        }

        private void Suffix_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            try
            {
                try
                {
                    var checkbox = (CheckBox)sender;
                    var item = (HenkatenSuffixModel)checkbox.BindingContext;

                    // Update the IsSelected property of the item, and/or handle logic here
                    item.IsSelected = e.Value;

                    // Update overall checkbox if necessary

                    model.UpdateSelectAllCheckbox();

                }
                catch (Exception ex) { }

            }
            catch (Exception ex)
            {

            }
        }
    }
}