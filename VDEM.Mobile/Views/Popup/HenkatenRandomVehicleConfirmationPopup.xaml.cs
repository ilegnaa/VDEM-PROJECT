using Prism.Navigation;
using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using System;
using VDEM.Mobile.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views.Popup
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class HenkatenRandomVehicleConfirmationPopup : PopupPage
    {


        public HenkatenRandomVehicleConfirmationPopup(bool IsSubAssy, string VIN, INavigationService navigationService)
        {
            try
            {
                InitializeComponent();
                BindingContext = new HenkatenRandomVehConfirmationViewModel(navigationService);
                scannedText.Text = IsSubAssy ? "For Scanned Sub - Assy Part" : "For scanned Vehicle";
                scannedVIN.Text = VIN;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error initializing popup: {ex.Message}");
            }
        }



    }
}