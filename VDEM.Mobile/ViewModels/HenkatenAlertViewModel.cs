using Prism.Mvvm;
using Prism.Navigation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;

namespace VDEM.Mobile.ViewModels
{
    public class HenkatenAlertViewModel: BindableBase
    {
        private readonly INavigationService _navigationService;

        public ICommand YesCommand { get; }
        public ICommand NoCommand { get; }
        public HenkatenAlertViewModel(INavigationService navigationService)
        {
            try
            {
                _navigationService = navigationService;
                YesCommand = new Command(OnYesClicked);
                NoCommand = new Command(OnNoClicked);
            }
            catch(Exception ex)
            {

            }
            
        }
        private async void OnYesClicked()
        {
            try
            {
                await Rg.Plugins.Popup.Services.PopupNavigation.Instance.PopAsync();
                App.Database.ClearHenkatenDetails();
                await _navigationService.NavigateAsync("ProcessListPage");
            }
            catch(Exception ex)
            {

            }
            
        }
        private async void OnNoClicked()
        {
            try
            {
                await Rg.Plugins.Popup.Services.PopupNavigation.Instance.PopAsync();
            }
            catch(Exception ex)
            {

            }

            
        }
    }
}
