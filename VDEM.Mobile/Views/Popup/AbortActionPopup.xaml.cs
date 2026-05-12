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
    public partial class AbortActionPopup : PopupPage
    {
        private Action<bool> Callback { get; set; }
        public AbortActionPopup(Action<bool> callback)
        {
            InitializeComponent();
            Callback = callback;
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            await PopupNavigation.Instance.PopAsync();
            GlobalSettings.Instance.IsSpecInspecCompleted = false;
            GlobalSettings.Instance.IsSyncPendingConfirmed = false;
            GlobalSettings.Instance.IsAreaInspecCompleted = false;
            if (GlobalSettings.Instance.IsSingleDefectAddition) { GlobalSettings.Instance.IsSingleDefectAddition = false; }
            if(GlobalSettings.Instance.isVehicleInfo) { GlobalSettings.Instance.isVehicleInfo = false; }
            GC.Collect();
            GC.SuppressFinalize(this);
            Callback.Invoke(true);
            
        }

        private async void Cancel_Clicked(object sender, EventArgs e)
        {
            await PopupNavigation.Instance.PopAsync();
        }
    }
}