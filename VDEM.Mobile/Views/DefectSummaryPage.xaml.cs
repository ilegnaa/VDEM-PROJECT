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
    public partial class DefectSummaryPage : ContentPage
    {
        private DefectSummaryViewModel _defectSummaryViewModel;

        public DefectSummaryPage(INavigationService navigation, IPageDialogService pageDialog, IVDEMServices vDEMServices)
        {
            try
            {
                InitializeComponent();
                _defectSummaryViewModel = new DefectSummaryViewModel(navigation, pageDialog, vDEMServices);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DefectSummaryPage" + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }

        }
        protected override bool OnBackButtonPressed()
        {
            _defectSummaryViewModel.OnCancel();
            return true;
        }

    }

}

