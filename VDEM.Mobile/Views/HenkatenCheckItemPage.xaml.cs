using Prism.Navigation;

using Prism.Services;

using System;

using System.Collections.Generic;

using System.Linq;

using System.Text;

using System.Threading.Tasks;

using VDEM.Mobile.Models;

using VDEM.Mobile.Services;

using VDEM.Mobile.ViewModels;

using Xamarin.Forms;

using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views

{

    [XamlCompilation(XamlCompilationOptions.Compile)]

    public partial class HenkatenCheckItemPage : ContentPage

    {
        private HenkatenCheckItemVM _henkatenCheckItemVM;

        public HenkatenCheckItemPage(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices)

        {

            InitializeComponent();
            _henkatenCheckItemVM = new HenkatenCheckItemVM(navigationService, pageDialogService, vDEMServices);

            floatingButton.IsVisible = false;

            BindingContext = new HenkatenCheckItemVM(navigationService, pageDialogService, vDEMServices);

        }
        protected override bool OnBackButtonPressed()
        {
            _henkatenCheckItemVM.CancelCommandAction();
            return true;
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
            var totalCount = obj.ItemsSource.Cast<object>().Count();

            if (totalCount == 0) return;

            // At both top & bottom (single page of items)
            if (e.FirstVisibleItemIndex == 0 && e.LastVisibleItemIndex == totalCount - 1)
            {
                floatingButton.IsVisible = false;
            }
            // At bottom
            else if (e.LastVisibleItemIndex == totalCount - 1)
            {
                floatingButton.IsVisible = true;
                Float_Image.Source = "Double_UpArrow.png";
            }
            // At top
            else if (e.FirstVisibleItemIndex == 0)
            {
                floatingButton.IsVisible = true;
                Float_Image.Source = "Double_DownArrow.png";
            }
            // Somewhere in the middle
            else
            {
                floatingButton.IsVisible = true;
                Float_Image.Source = "Double_DownArrow.png"; // default direction
            }
        }

        private void FloatingButton_Tapped(object sender, EventArgs e)
        {
            if (CheckItemList.ItemsSource == null) return;

            var items = CheckItemList.ItemsSource.Cast<object>().ToList();
            if (!items.Any()) return;

            if (Float_Image.Source.ToString().Contains("DownArrow"))
            {
                // Scroll to last item
                var lastItem = items.Last();
                CheckItemList.ScrollTo(lastItem, position: ScrollToPosition.End, animate: true);
            }
            else
            {
                // Scroll to first item
                var firstItem = items.First();
                CheckItemList.ScrollTo(firstItem, position: ScrollToPosition.Start, animate: true);
            }
        }

        private void ScrollView_Scrolled(object sender, ScrolledEventArgs e)

        {

            //double spaceAvailableForScrolling = CheckItemScroll.ContentSize.Height - CheckItemScroll.Height;

            //double buffer = 32;

            //Float_Image.Source = spaceAvailableForScrolling > e.ScrollY + buffer ? "Double_DownArrow.png" : "Double_UpArrow.png";

        }

    }

}
