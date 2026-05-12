using Prism.Navigation;
using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Models;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views.Popup
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class PreviousHenkatenMapPopup : PopupPage
	{
        public event EventHandler<string> OnPopupClosed;
        public PreviousHenkatenMapPopup (List<OpenHenkatenModel> openHenkatens, INavigationService navigation)
		{
			InitializeComponent ();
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
        private async void OK_Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                OnPopupClosed?.Invoke(this, "OK");
                await PopupNavigation.Instance.PopAsync();

            }
            catch (Exception ex)
            {

            }
        }
    }
}