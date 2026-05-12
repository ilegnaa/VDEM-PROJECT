using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
            App.Database.DeleteAllFamilyProcessRecords();

        }
        /// <summary>
        /// Application developers can override this method to provide behavior when the back button is pressed.
        /// </summary>
        /// <returns>
        /// Whether or not the back navigation was handled by the override.
        /// </returns>
        /// <remarks>
        /// <para>If you want to handle or cancel the navigation yourself, you can do so in this method and then return true.</para>
        /// <para>Note that this only works on Android and UWP for the hardware back-button. On iOS, this method will never be called because there is no hardware back-button.</para>
        /// </remarks>
        protected override bool OnBackButtonPressed()
        {
            ReturnValue();
            return true;
        }
        /// <summary>
        /// Returns the value.
        /// </summary>
        public async void ReturnValue()
        {
            var exit = await DisplayAlert("EXIT", "Exit the App?", "OK", "CANCEL");
            if (exit)
            {
                DependencyService.Get<ICloseApplication>().CloseApp();
            }
        }

    }
}