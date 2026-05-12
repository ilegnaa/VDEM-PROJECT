using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views.Popup
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AbnormalConditionPopup : PopupPage
    {
        public bool IsDefect { get; set; }
        public Action<bool, string> CallBack { get; set; }
        //public AbnormalConditionPopup(List<Tuple<decimal, string>> abnormalConditions, Action<bool, string> callBack)
        //{
        //    InitializeComponent();
        //    CallBack = callBack;
        //    var list = abnormalConditions.Select(x => x.Item2).ToList();
        //    AbConditionFlowList.FlowItemsSource = new List<string>(list);
        //    deleteButton.IsVisible = false;
        //}
        
        private async void AbConditionFlowList_FlowItemTapped(object sender, ItemTappedEventArgs e)
        {
            try
            {
                var a = sender as General_AssemblyModel;
                var b = e.Item as General_AssemblyModel;
                var c = b.Ab_Con_Name;
                //var obj = sender as string;
                await PopupNavigation.Instance.PopAsync();
                CallBack.Invoke(true, c);
            }
            catch (Exception ex)
            {

            }
            
            
        }

        private async void closeIcon_Clicked(object sender, EventArgs e)
        {
            await PopupNavigation.Instance.PopAsync();
        }

        public AbnormalConditionPopup(List<General_AssemblyModel> abnormalConditions, Action<bool, string> callBack, string markedAbnormalCondition = "")
        {
            InitializeComponent();
            CallBack = callBack;
            var list = abnormalConditions.Select(x => x.Ab_Con_Name).ToList();
            abnormalConditions.ForEach(x =>
            {
                if (markedAbnormalCondition.Equals(x.Ab_Con_Name))
                {
                    x.ItemBgColor = Color.FromHex(StringResource.DefectHighlight);
                }
                else x.ItemBgColor = Color.FromHex("#e3e4e8");
            });
            AbConditionFlowList.FlowItemsSource = abnormalConditions;

            deleteButton.IsVisible = markedAbnormalCondition.Equals(string.Empty) ? false : true;
            //deleteButton.IsVisible = true;
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            await PopupNavigation.Instance.PopAsync();
            CallBack.Invoke(true, "");
        }
    }
}