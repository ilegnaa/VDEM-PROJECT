using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class CaptureHenkatenPage : ContentPage
	{
		public CaptureHenkatenPage ()
		{
			InitializeComponent ();
            this.Appearing += OnPageAppearing;
        }
        private async void Vm_ScrollToActionDescriptionRequested()
        {
            await Task.Delay(200); // give time for UI layout
            await MainScroll.ScrollToAsync(ActionDescriptionEditor, ScrollToPosition.Start, true);
            ActionDescriptionEditor.Focus();
        }
        private void OnPageAppearing(object sender, EventArgs e)
        {
            if (BindingContext is CaptureHenkatenViewModel vm)
            {
                // prevent multiple subscriptions
                vm.RequestScrollToActionDescription -= Vm_ScrollToActionDescriptionRequested;
                vm.RequestScrollToActionDescription += Vm_ScrollToActionDescriptionRequested;
            }
        }
    }
}