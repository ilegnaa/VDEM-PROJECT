using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Services;
using VDEM.Mobile.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class HenkatenDetailsPage : ContentPage
	{
        private HenkatenDetailsViewModel _henkatenDetailsVM;
        public HenkatenDetailsPage (INavigationService navigation, IPageDialogService pageDialog, IVDEMServices vDEMServices)
		{
			InitializeComponent ();
            _henkatenDetailsVM = new HenkatenDetailsViewModel(navigation, pageDialog, vDEMServices);

        }
        protected override bool OnBackButtonPressed()
        {
            _henkatenDetailsVM.OnCancel();
            return true;
        }

        private async void OnSwipeRight(object sender, SwipedEventArgs e)
        {
            await SwipeIcon.TranslateTo(200, 0, 250, Easing.CubicOut);

            await SwipeIcon.TranslateTo(0, 0, 250, Easing.CubicIn);

            if (BindingContext is HenkatenDetailsViewModel vm)
            {
                var henkatenDetails = App.Database.GetHenkatenList();
                await _henkatenDetailsVM.OnSwipeAction(henkatenDetails.PK_ID_HENKATEN, henkatenDetails.HENKATEN_REG_NO);
            }
        }



    }
}