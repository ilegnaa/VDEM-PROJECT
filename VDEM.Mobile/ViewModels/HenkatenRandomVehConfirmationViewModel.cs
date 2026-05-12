using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation;
using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.ViewModels
{

    public class HenkatenRandomVehConfirmationViewModel : BindableBase
    {
        private readonly INavigationService _navigationService;

        public DelegateCommand OKCommand { get; }

        public HenkatenRandomVehConfirmationViewModel(INavigationService navigationService)
        {
            try
            {
                _navigationService = navigationService;
                OKCommand = new DelegateCommand(OnOKClicked);

            }
            catch (Exception ex)
            {

            }
        }

        private async void OnOKClicked()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("OK button clicked");
                await Rg.Plugins.Popup.Services.PopupNavigation.Instance.PopAsync();
                App.Database.ClearHenkatenDetails();
                await _navigationService.NavigateAsync("HenkatenListPage");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in OnOKClicked: {ex.Message}");
            }
        }
    }

}