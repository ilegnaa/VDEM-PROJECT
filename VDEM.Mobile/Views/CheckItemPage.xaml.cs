using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Models;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CheckItemPage : ContentPage
    {
        public CheckItemPage()
        {
            InitializeComponent();
            floatingButton.IsVisible = false;
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            //if (CheckItemList.VerticalScrollBarVisibility != ScrollBarVisibility.Never) floatingButton.IsVisible = true;
            //else floatingButton.IsVisible = false;
        }

        private void CheckItemList_Scrolled(object sender, ItemsViewScrolledEventArgs e)
        {
            var obj = sender as CollectionView;
            var list = obj.ItemsSource as List<CheckItemModel>;
            if (e.LastVisibleItemIndex == obj.ItemsSource.Cast<object>().Count() - 1)
            {
                if (e.FirstVisibleItemIndex == 0)
                    floatingButton.IsVisible = false;
                else
                {
                    floatingButton.IsVisible = true;
                    Float_Image.Source = "Double_UpArrow.png";
                }
            }
            else if (e.FirstVisibleItemIndex == 0)
            {
                floatingButton.IsVisible = true;
                Float_Image.Source = "Double_DownArrow.png";
            }
            //if (e.LastVisibleItemIndex == obj.ItemsSource.Cast<object>().Count() - 1) floatingButton.IsVisible = false;
            //else floatingButton.IsVisible = true;
        }

        private void ScrollView_Scrolled(object sender, ScrolledEventArgs e)
        {
            //double spaceAvailableForScrolling = CheckItemScroll.ContentSize.Height - CheckItemScroll.Height;
            //double buffer = 32;
            //Float_Image.Source = spaceAvailableForScrolling > e.ScrollY + buffer ? "Double_DownArrow.png" : "Double_UpArrow.png";
        }
        protected override bool OnBackButtonPressed()
        {
           
            return true;
        }

    }
}