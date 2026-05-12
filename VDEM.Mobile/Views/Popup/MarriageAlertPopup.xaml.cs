using Prism.Navigation;
using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views.Popup
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MarriageAlertPopup : PopupPage
    {
        public event EventHandler<string> OnPopupClosed;
        public MarriageAlertPopup(INavigationService navigationService, string scannedText)
        {
            InitializeComponent();
            DefectText.Text = scannedText;
        }

        private async void OnEnterDefectClicked(object sender, EventArgs e)
        {
            try
            {

                OnPopupClosed?.Invoke(this, "DEFECT");
                await PopupNavigation.Instance.PopAsync();
            }
            catch(Exception ex)
            {

            }
        }

        private async void OnReScanClicked(object sender, EventArgs e)
        {
            try
            {
                OnPopupClosed?.Invoke(this, "RESCAN");
                await PopupNavigation.Instance.PopAsync();
            }
            catch (Exception ex)
            {

            }

        }
        protected override bool OnBackButtonPressed()
        {
            return true; 
        }
    }
}