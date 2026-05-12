using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Globalization;

using VDEM.Mobile.Models;
using VDEM.Mobile.Services;
using VDEM.Mobile.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class FilterDefectSummaryPage : ContentPage
    {

        private FilterDefectSummaryViewModel _filterDefectSummaryViewModel;
        public FilterDefectSummaryPage(INavigationService navigation, IPageDialogService pageDialog, IVDEMServices vDEMServices)
        {
            InitializeComponent();
            _filterDefectSummaryViewModel = new FilterDefectSummaryViewModel(navigation, pageDialog, vDEMServices);
        }
        protected override bool OnBackButtonPressed()
        {
            _filterDefectSummaryViewModel.OnCancel();
            return true;
        }
    }
    
}

