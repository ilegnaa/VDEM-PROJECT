using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class DefectDetailsPage : ContentPage
    {
        public DefectDetailsPage()
        {
            InitializeComponent();
        }

        protected override bool OnBackButtonPressed()
        {
            return true; 
        }

        //private async void TapGestureRecognizer_Tapped(object sender, EventArgs e)
        //{
        //    var imageSource = ((Image)sender).Source;
        //    var popup = new DefectImagePopup(imageSource);
        //    await PopupNavigation.Instance.PushAsync(popup);
        //}
    }
}