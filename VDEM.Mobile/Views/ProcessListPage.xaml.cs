using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Models;
using VDEM.Mobile.Services;
using VDEM.Mobile.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ProcessListPage : ContentPage
    {
        ProcessListViewModel model;
        public ProcessListPage(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices)
        {
            InitializeComponent();
            BindingContext = model = new ProcessListViewModel(navigationService, pageDialogService, vDEMServices);
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            if(model.Lists != null)
            {
                foreach (var item in model.Lists)
                {
                    item.IsSelected = false;
                }
                
            }
            model.IsSelectAllChecked = false;
        }

        private void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            try
            {
                model.SelectAllChecked();

            }
            catch (Exception ex) { }
        }

        private void ProcessCheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            try
            {
                var checkbox = (CheckBox)sender;
                var item = (InspectionProcessModel)checkbox.BindingContext;

                // Update the IsSelected property of the item, and/or handle logic here
                item.IsSelected = e.Value;

                // Update overall checkbox if necessary
                
                model.UpdateSelectAllCheckbox();

            }
            catch (Exception ex) { }
        }
        private void OnFrameTapped(object sender, EventArgs e)
        {
            try
            {
                if (sender is Frame frame && frame.BindingContext is InspectionProcessModel item)
                {
                    item.IsSelected = !item.IsSelected;
                    model.UpdateSelectAllCheckbox();
                }
            }
            catch (Exception ex)
            {
                // Optionally log or handle
            }
        }

    }
}