using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Input;
using VDEM.Mobile.Models;
using Xamarin.Forms;

namespace VDEM.Mobile.ViewModels
{
    public class MultiSelectPopupViewModel
    {
        public ObservableCollection<RespectiveTypeModel> RespectiveTypes { get; }
        public ICommand CloseCommand { get; set; }
        public ICommand BackCommand { get; set; }
       
        public MultiSelectPopupViewModel(ObservableCollection<RespectiveTypeModel> respectiveTypes, Action<List<RespectiveTypeModel>> closePopup)
        {
            RespectiveTypes = respectiveTypes;
            CloseCommand = new Command(async () =>
            {
                var SelectedItems = RespectiveTypes.ToList();
                closePopup?.Invoke(SelectedItems);
                await PopupNavigation.Instance.PopAsync(); // Close the popup
            });
            BackCommand = new Command(async () =>
            {
                await PopupNavigation.Instance.PopAsync(); // Close the popup
            });

        }
        
    }
}
