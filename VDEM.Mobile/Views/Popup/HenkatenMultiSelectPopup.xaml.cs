using Rg.Plugins.Popup.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using VDEM.Mobile.Models;
using VDEM.Mobile.ViewModels;
using Rg.Plugins.Popup.Services;
namespace VDEM.Mobile.Views.Popup
   
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class HenkatenMultiSelectPopup : PopupPage
    {
        private Action<List<RespectiveTypeModel>> _onSelectionChanged;
        private List<RespectiveTypeModel> _respectiveTypes;
        public HenkatenMultiSelectPopup(string title, ObservableCollection<RespectiveTypeModel> respectiveTypes, Action<List<RespectiveTypeModel>> onCloseAction)
        {
            InitializeComponent();
            BindingContext = new MultiSelectPopupViewModel(respectiveTypes, onCloseAction);
            RespectiveTypeHeader.Text = "Select " + title;
        }
       


    }
}