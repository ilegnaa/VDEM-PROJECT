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
    public partial class HenkatenSelectionCriteriaPage : ContentPage
    {
        private HenkatenSelectionCriteriaViewModel _henkatenSelectionCriteriaViewModel;

        public HenkatenSelectionCriteriaPage(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices)
        {
            InitializeComponent();
            _henkatenSelectionCriteriaViewModel = new HenkatenSelectionCriteriaViewModel(navigationService, pageDialogService, vDEMServices);

        }
        protected override bool OnBackButtonPressed()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await _henkatenSelectionCriteriaViewModel.CancelAction();
            });

            return true;
        }

    }

}