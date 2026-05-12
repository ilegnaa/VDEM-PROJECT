using Rg.Plugins.Popup.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Rg.Plugins.Popup.Pages;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Prism.Navigation;
using VDEM.Mobile.ViewModels;

namespace VDEM.Mobile.Views.Popup
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class HenkatenAlertPopup : PopupPage
    {
		public HenkatenAlertPopup (INavigationService navigationService)
		{
			InitializeComponent ();
            BindingContext = new HenkatenAlertViewModel(navigationService);
        }
	}
}