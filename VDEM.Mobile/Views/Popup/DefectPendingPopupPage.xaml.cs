using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views.Popup
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class DefectPendingPopupPage : PopupPage
	{
		public DefectPendingPopupPage ()
		{
			InitializeComponent ();
		}

        private async void Button_Clicked(object sender, EventArgs e)
        {
			await PopupNavigation.Instance.PopAsync();
			MessagingCenter.Send<DefectPendingPopupPage>(this, "DefectAlert");
		}
    }
}