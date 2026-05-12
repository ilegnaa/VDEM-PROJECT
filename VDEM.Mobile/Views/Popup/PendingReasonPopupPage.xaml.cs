using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.Database;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views.Popup
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PendingReasonPopupPage : PopupPage
    {
        public Action<bool, int> callBack { get; set; }
        public PendingReasonPopupPage(Action<bool, int> callback)
        {
            InitializeComponent();
            callBack = callback;
            var reasons = App.Database.Get_Pending_Reasons();
            reasonList.ItemsSource = new List<TB_M_REASON_MASTER>(reasons);
        }

        private async void reasonList_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            var selected = e.SelectedItem as TB_M_REASON_MASTER;
            await PopupNavigation.Instance.PopAsync();
            callBack.Invoke(true, Convert.ToInt32(selected.PK_ID));
        }
    }
}