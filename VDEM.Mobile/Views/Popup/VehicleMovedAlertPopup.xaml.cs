using System;
using System.Threading.Tasks;
using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views.Popup
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class VehicleMovedAlertPopup : PopupPage
    {
        private readonly TaskCompletionSource<bool> _tcs = new TaskCompletionSource<bool>();
        public Task<bool> WaitAsync() => _tcs.Task;

        public VehicleMovedAlertPopup() => InitializeComponent();

        async void OnClickOfYes(object sender, EventArgs e)
        {
            _tcs.TrySetResult(true);          
            await PopupNavigation.Instance.PopAsync();
        }

        async void OnClickOfNo(object sender, EventArgs e)
        {
            _tcs.TrySetResult(false);        
            await PopupNavigation.Instance.PopAsync();
        }

        protected override void OnDisappearing()
        {
            _tcs.TrySetResult(false);
            base.OnDisappearing();
        }
    }
}
