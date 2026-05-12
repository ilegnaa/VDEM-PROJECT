using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class GeneralAppearancePage : ContentPage
    {
        public IPageDialogService _pageDialogService { get; set; }
        public INavigationService _navigationService { get; set; }
        public bool IsActEntryFocused { get; set; }
        public GeneralAppearancePage(INavigationService navigationService, IPageDialogService pageDialog)
        {
            InitializeComponent();
            _navigationService = navigationService;
            _pageDialogService = pageDialog;
            IsActEntryFocused = false;
        }
        public async void BackMethod()
        {
            var exit = await _pageDialogService.DisplayAlertAsync("Unsaved Changes", "Do you want to Exit?", "Yes", "No");
            if (exit)
            {
                await _navigationService.GoBackAsync();
            }
        }
        protected override bool OnBackButtonPressed()
        {
            BackMethod();
            return true;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
        }

        private void conditionScroll_Scrolled(object sender, ScrolledEventArgs e)
        {
            //if(!IsActEntryFocused)
            //{
            double spaceAvailableForScrolling = conditionScroll.ContentSize.Height - conditionScroll.Height;
            double buffer = 32;
            Float_Image.Source = spaceAvailableForScrolling > e.ScrollY + buffer ? "Double_DownArrow.png" : "Double_UpArrow.png";
            //}
        }

        private void BorderlessEntry_Focused(object sender, FocusEventArgs e)
        {
            Float_Image.IsVisible = false;
            floatingButton.BackgroundColor = Color.Transparent;
            IsActEntryFocused = true;
        }

        private void BorderlessEntry_Unfocused(object sender, FocusEventArgs e)
        {
            Float_Image.IsVisible = true;
            floatingButton.BackgroundColor = Color.White;
        }
    }
}