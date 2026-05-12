using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Rg.Plugins.Popup.Pages;


namespace VDEM.Mobile.Views.Popup
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class HenkatenEndVehiclePopup : PopupPage
    {
        public event Action<bool> OnPopupClosed;

        public HenkatenEndVehiclePopup()
        {
            InitializeComponent();
        }
        private async void OnYesClicked(object sender, EventArgs e)
        {
            
            OnPopupClosed?.Invoke(true);

            
            await PopupNavigation.Instance.PopAsync();
        }
        private async void OnNoClicked(object sender, EventArgs e)
        {
           
            OnPopupClosed?.Invoke(false);

            
            await PopupNavigation.Instance.PopAsync();
        }
    }
}