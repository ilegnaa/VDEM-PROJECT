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
	public partial class HenkatenSuffixConfirmationPopup : PopupPage
	{
        public event EventHandler<string> OnPopupClosed;
        public HenkatenSuffixConfirmationPopup (INavigationService navigationService)
		{
			InitializeComponent ();
		}
        private async void OnYesClicked(object sender, EventArgs e)
        {
            try
            {
                OnPopupClosed?.Invoke(this, "YES");
                await PopupNavigation.Instance.PopAsync();

            }
            catch (Exception ex)
            {

            }
        }

        private async void OnNoClicked(object sender, EventArgs e)
        {
            try
            {
                OnPopupClosed?.Invoke(this, "NO");
                await PopupNavigation.Instance.PopAsync();
            }
            catch (Exception ex)
            {

            }
        }
    }
}