using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Models;
using VDEM.Mobile.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
namespace VDEM.Mobile.Views.Popup
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ImageCountPopup : PopupPage
    {
        public ImageCountPopup(List<FolderImageCountModel> folderList)
        {
            InitializeComponent();
            BindingContext = new ImageCountPopupViewModel(folderList);
        }
        private async void ClosePopup_Clicked(object sender, EventArgs e)
        {
            await PopupNavigation.Instance.PopAsync();
        }

    }

}
