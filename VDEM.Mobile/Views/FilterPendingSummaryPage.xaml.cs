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
	public partial class FilterPendingSummaryPage : ContentPage
	{
        private FilterPendingSummaryViewModel _filterPendingSummaryViewModel;

        public FilterPendingSummaryPage(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices)
        {
			InitializeComponent ();
            _filterPendingSummaryViewModel = new FilterPendingSummaryViewModel(navigationService, pageDialogService, vDEMServices);
            BindingContext = new FilterPendingSummaryViewModel(navigationService, pageDialogService, vDEMServices);
        }
        protected override bool OnBackButtonPressed()
        {
            _filterPendingSummaryViewModel.OnCancel();
            return true;
        }
    }
}