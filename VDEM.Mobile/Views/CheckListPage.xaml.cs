using DLToolkit.Forms.Controls;
using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.CustomRenderers;
using VDEM.Mobile.Database;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using VDEM.Mobile.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using ZXing.Mobile;
using ZXing.Net.Mobile.Forms;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CheckListPage : ContentPage
    {
        private CheckListPageViewModel _checkListVM;
        public IPageDialogService _pageDialogService { get; set; }
        public INavigationService navigationService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }
        public bool IsFirstTime { get; set; }
        public bool FromEntry2 { get; set; }
        private TB_R_DEFECT_DETAILS _DefectDetail;
        private bool _manualEntryActive = false;

        public TB_R_DEFECT_DETAILS DefectDetail
        {
            get { return _DefectDetail; }
            set { _DefectDetail = value; }
        }

        public CheckListPage(INavigationService navigation, IPageDialogService pageDialog, IVDEMServices vDEMServices)
        {
            InitializeComponent();
            BindingContext = _checkListVM;
            navigationService = navigation;
            _checkListVM = new CheckListPageViewModel(navigation, pageDialog, vDEMServices);
            DefectDetail = App.Database.Get_DEFECT_DETAILS();
            if (!GlobalSettings.Instance.Is_Mobile_NotSynced)
            {
                _checkListVM.FetchSpecItems();
            }

            if (!GlobalSettings.Instance.IsPendingInspectionMain && GlobalSettings.Instance.FunctionalAccess != "InLine Repair" && GlobalSettings.Instance.FunctionalAccess != "Inline Repair+Henkaten" && !GlobalSettings.Instance.IsDefectSummary)
            {
                GlobalSettings.Instance.GlobalSpecList = new ObservableCollection<SpecMainModel>(_checkListVM.MainSpecList);
            }

            floatingButton.IsVisible = false;
            entryField.Focus();
            entryField.IsVisible = true;
            TickButton.IsVisible = false;
            _manualEntryActive = false;

            if (_checkListVM.MainSpecList.Count > 0)
            {
                lblText.Text = _checkListVM.MainSpecList[0].SpecItemSeq + ") ";
                lblTitle.Text = _checkListVM.MainSpecList[0].SpecName;
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            IsFirstTime = true;

            if (BindingContext is CheckListPageViewModel vm)
            {
                vm.RequestFocus -= Vm_RequestFocus;
                vm.RequestFocus += Vm_RequestFocus;
            }
        }

        private async void Vm_RequestFocus()
        {

            await Device.InvokeOnMainThreadAsync(async () =>
            {
                entryField.Focus();
                entryField.Text = string.Empty;
                await Task.Delay(200);
                DependencyService.Get<IForceKeyboardDismissal>().DismissKeyboard();
            });
            _manualEntryActive = false;
            TickButton.IsVisible = false;
        }

        protected override bool OnBackButtonPressed()
        {
            _checkListVM.GoBack();
            return true;
        }

        private void SpecSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            if (GlobalSettings.Instance.FunctionalAccess != "InLine Repair" && GlobalSettings.Instance.FunctionalAccess != "Inline Repair+Henkaten" && !GlobalSettings.Instance.IsDefectSummary)
            {
                if (_checkListVM.PK_ID_SPEC_CHECK_ITEM == 0 && _checkListVM.PK_ID_INSPECTION_CHECK_ITEM == 0)
                {
                    try
                    {
                        entryField.Text = "";
                        var newStep = Math.Round(e.NewValue / 1);
                        SpecSlider.Value = newStep;
                        var st = SpecSlider.Value.ToString().Split('.');
                        var id = Convert.ToInt32(st[0]);
                        if (_checkListVM.MainSpecList.Count > 0)
                        {
                            lblText.Text = _checkListVM.MainSpecList[id].SpecItemSeq + ") ";
                            lblTitle.Text = _checkListVM.MainSpecList[id].SpecName;
                            if (!GlobalSettings.Instance.sliderNotDragged)
                            {
                                BoxViewStatus.BackgroundColor = Color.FromHex(_checkListVM.MainSpecList[id].SliderColor);
                            }
                        }
                        GlobalSettings.Instance.sliderNotDragged = false;
                    }
                    catch (Exception ex)
                    {
                        string ms = ex.Message;
                    }
                }
            }
        }

        private void areaFlowList_Scrolled_1(object sender, ItemsViewScrolledEventArgs e)
        {
            if (AreaPage.IsVisible)
            {
                var obj = sender as CollectionView;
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
            }
        }

        private void CollectionView_Scrolled(object sender, ItemsViewScrolledEventArgs e)
        {
            if (PendingStack.IsVisible)
            {
                var obj = sender as CollectionView;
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
            }
        }

        private async void ImageButton_Clicked(object sender, EventArgs e)
        {
            try
            {
                _manualEntryActive = false;
                TickButton.IsVisible = false;

                entryField.Unfocus();
                await Task.Delay(50);

                CameraScan();
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Abnormal Condition: " + ex.Message, ex.Source,
                    GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        private void CameraScan()
        {
            entryField.Text = "";
            var options = new MobileBarcodeScanningOptions
            {
                AutoRotate = false,
                UseFrontCameraIfAvailable = false,
                TryHarder = true,
                UseNativeScanning = true
            };

            var scannerPage = new ZXingScannerPage(options)
            {
                DefaultOverlayTopText = "Align the barcode within the frame",
                DefaultOverlayBottomText = string.Empty,
                DefaultOverlayShowFlashButton = true
            };

            scannerPage.OnScanResult += (result) =>
            {
                scannerPage.IsScanning = false;
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Navigation.PopAsync(true);
                    entryField.Text = result.Text;
                });
            };

            scannerPage.Title = "Scan " + Title;
            Navigation.PushAsync(scannerPage);
        }

        private void entryField_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {

            if (e.PropertyName == "Placeholder")
            {

                if (GALCStdFieldValueLabel.IsVisible)
                {
                    var len = entryField.Placeholder.Substring(5).Replace("-", "+");
                    if ((len.Equals(StringResource.EngineNumber)
                        || len.Equals(StringResource.KeyNumber)
                        || len.Equals(StringResource.EngPref_EngNo)
                        || len.Equals(StringResource.Vin_EngPref_EngNo)
                        || len.Equals(StringResource.VINNumber)
                        || len.Equals(StringResource.CNGTankID)
                        || len.Equals(StringResource.Vin_EngCode)
                        || len.Equals("Part")) && GlobalSettings.Instance.test == 0)
                    {
                        GlobalSettings.Instance.test = 1;
                    }
                    else
                        entryField.Unfocus();
                    TickButton.IsVisible = false;
                    if (len.Equals(StringResource.KeyNumber))
                        entryField.Keyboard = Keyboard.Numeric;
                    else
                        entryField.Keyboard = Keyboard.Default;
                }
            }
        }

        private void Button_Pressed(object sender, EventArgs e)
        {
            entryField.Focus();
            TickButton.IsVisible = true;
            _manualEntryActive = true;
        }

        private void entryField_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(entryField.Text))
            {
                if (_manualEntryActive)
                {
                    TickButton.IsVisible = true;
                }
                else
                {
                    TickButton.IsVisible = false;
                }

                _manualEntryActive = false;
                _checkListVM.EntryFieldValue = entryField.Text;

                if (_checkListVM.MainSpecList.Count > 0 &&
                    _checkListVM.MainSpecList[GlobalSettings.Instance.GlobalCurrentSpecID].SpecInspecList.Count > 0)
                {
                    _checkListVM.SpecItemTappedAction(
                        _checkListVM.MainSpecList[GlobalSettings.Instance.GlobalCurrentSpecID].SpecInspecList[0]
                    );
                }

                entryField.Text = string.Empty;
            }
        }

        private void entryField_Unfocused(object sender, FocusEventArgs e)
        {
            try
            {
                DependencyService.Get<IForceKeyboardDismissal>().DismissKeyboard();

                if (!_manualEntryActive)
                    TickButton.IsVisible = false;
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("CheckListPage: entryField_Unfocused " + ex.Message, ex.Source,
                    GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }


        private void AreaPage_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            var obj = sender as StackLayout;
            if (e.PropertyName == "IsVisible")
            {
                floatingButton.IsVisible = obj.IsVisible;
            }
        }
    }
}
