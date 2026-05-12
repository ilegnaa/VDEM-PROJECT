using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views.Popup
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SpecificationPopup : PopupPage
    {
        public SpecificationPopup(ImageSource imageSource, string specName, string standardCondition)
        {
            InitializeComponent();
            popupImage.Source = imageSource;
            specNameLabel.FormattedText = new FormattedString
            {
                Spans =
    {
        new Span
        {
            Text = "Specification Name: ",
            FontAttributes = FontAttributes.Bold,
            FontSize = 16
        },
        new Span
        {
            Text = specName,
            FontAttributes = FontAttributes.None,
            FontSize = 16

        }
    }
            };
            standardConditionLabel.Text = $"Standard Condition: {standardCondition}";
            //bottomLabel.Text = bottomText;
        }

        private async void CloseButton_Clicked(object sender, EventArgs e)
        {
            await PopupNavigation.Instance.PopAsync();
        }

        protected override bool OnBackButtonPressed()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await PopupNavigation.Instance.PopAsync();
            });

            return true;
        }
    }
}
