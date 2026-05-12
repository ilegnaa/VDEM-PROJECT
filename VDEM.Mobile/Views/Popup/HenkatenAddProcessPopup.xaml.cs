using Prism.Navigation;
using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using VDEM.Mobile.Models;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views.Popup
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class HenkatenAddProcessPopup : PopupPage
    {
        public event EventHandler<string> OnPopupClosed;

        public HenkatenAddProcessPopup(List<OpenHenkatenModel> openHenkatens, INavigationService navigation)
        {
            InitializeComponent();

            OpenHenkaten.ItemsSource = openHenkatens;

            if (openHenkatens != null && openHenkatens.Count > 0)
            {
                ItemCountLabel.Text = $"{openHenkatens.Count} No. Record of ";
            }
            else
            {
                ItemCountLabel.Text = "0 No. Record of ";
            }
        }

        private async void AddNew_Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                OnPopupClosed?.Invoke(this, "Add New");
                await PopupNavigation.Instance.PopAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in AddNew: {ex.Message}");
            }
        }

        private async void Cancel_Clicked(object sender, EventArgs e)
        {
            try
            {
                OnPopupClosed?.Invoke(this, "Cancel");
                await PopupNavigation.Instance.PopAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in Cancel: {ex.Message}");
            }
        }
    }
}
