using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Models;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views.Popup
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AddDefectDescription : PopupPage
    {
        private bool _isBusy;
        public bool IsBusy
        {
            get { return _isBusy; }
            set { _isBusy = value; }
        }
        public AddDefectDescription(string descrip, string Title)
        {
            InitializeComponent();
            editorField.Focus();
            editorField.Text = descrip;
            IsBusy = false;
            DescriptionText.Text = Title;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            editorField.Focus();
        }


        private async void Cancel_Clicked(object sender, EventArgs e)
        {
            await PopupNavigation.Instance.PopAsync();
        }

        private async void Confirm_Clicked(object sender, EventArgs e)
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                await Go_Back();
            }
            catch (Exception ex) { }
            finally { IsBusy = false; }
        }

        private void Reset_Clicked(object sender, EventArgs e)
        {
            editorField.Text = string.Empty;
            editorField.Focus();
        }

        public async Task Go_Back()
        {
            MessagingCenter.Send(new AddDefectDescriptionDetail() { messageDescription = editorField.Text.ToString() }, "PopUpData");
            await PopupNavigation.Instance.PopAsync();
        }


        protected override bool OnBackButtonPressed()
        {
            
            editorField.Unfocus();
            //MessagingCenter.Send(new AddDefectDescriptionDetail() { messageDescription = editorField.Text.ToString() }, "PopUpData");
            //PopupNavigation.Instance.PopAsync();
            //return base.OnBackButtonPressed();
            //Rg.Plugins.Popup.Services.PopupNavigation.Instance.SendBackPressed(base.OnBackPressed);
            return true;
            //return true;
        }
    }
}