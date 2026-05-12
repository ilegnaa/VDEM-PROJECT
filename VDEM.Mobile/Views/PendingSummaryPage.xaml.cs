using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using VDEM.Mobile.Models;
using VDEM.Mobile.Services;
using VDEM.Mobile.ViewModels;



using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PendingSummaryPage : ContentPage
    {

        private PendingSummaryViewModel _pendingSummaryViewModel;

        public PendingSummaryPage(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices)
        {
            InitializeComponent();
            _pendingSummaryViewModel = new PendingSummaryViewModel(navigationService, pageDialogService, vDEMServices);

            //  BindingContext = new TB_DefectSummary();
            BindingContext = new PendingSummaryViewModel(navigationService, pageDialogService, vDEMServices);



        }


        private void TapGestureRecognizer_Tapped(object sender, EventArgs e)
        {


        }
        protected override bool OnBackButtonPressed()
        {
            _pendingSummaryViewModel.OnCancel();
            return true;
        }

    }
}

