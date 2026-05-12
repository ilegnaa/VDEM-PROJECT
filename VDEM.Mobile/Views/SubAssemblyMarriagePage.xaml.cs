using Prism.Navigation;
using Prism.Services;
using System;
using System.Threading.Tasks;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.Services;
using VDEM.Mobile.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using ZXing.Mobile;
using ZXing.Net.Mobile.Forms;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SubAssemblyMarriagePage : ContentPage
    {
        private SubAssemblyMarriageVM _subAssyVM;
        public IPageDialogService _pageDialogService { get; set; }
        public INavigationService navigationService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }

        private bool _manualEntryActive = false;
        public SubAssemblyMarriagePage(INavigationService navigation, IPageDialogService pageDialog, IVDEMServices vDEMServices)
        {
            try
            {
                InitializeComponent();
                _subAssyVM = new SubAssemblyMarriageVM(navigation, pageDialog, vDEMServices);
                navigationService = navigation;
                _pageDialogService = pageDialog;
                _vDEMServices = vDEMServices;
                BindingContext = _subAssyVM;

                TickButton.IsVisible = false;
                entryField.IsVisible = true;
                entryField.Focus();
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SubAssemblyMarriagePage: Constructor " + ex.Message, ex.Source,
                    GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            try
            {
                TickButton.IsVisible = false;
                _manualEntryActive = false;

                if (BindingContext is SubAssemblyMarriageVM vm)
                {
                    vm.RequestFocus -= Vm_RequestFocus;
                    vm.RequestFocus += Vm_RequestFocus;
                }

                entryField.Unfocus();
                DependencyService.Get<IForceKeyboardDismissal>().DismissKeyboard();
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SubAssemblyMarriagePage: OnAppearing " + ex.Message, ex.Source,
                    GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            try
            {
                if (BindingContext is SubAssemblyMarriageVM vm)
                {
                    vm.RequestFocus -= Vm_RequestFocus;
                }

                TickButton.IsVisible = false;
                _manualEntryActive = false;
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SubAssemblyMarriagePage: OnDisappearing " + ex.Message, ex.Source,
                    GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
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
            return true;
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
                App.WriteLog.Log("SubAssemblyMarriagePage: entryField_Unfocused " + ex.Message, ex.Source,
                    GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        private void Button_Pressed(object sender, EventArgs e)
        {
            try
            {
                entryField.Focus();
                TickButton.IsVisible = true;
                _manualEntryActive = true;
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SubAssemblyMarriagePage: Button_Pressed " + ex.Message, ex.Source,
                    GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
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

        private void entryField_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(entryField.Text))
                {
                    if (_manualEntryActive)
                        TickButton.IsVisible = true;
                    else
                        TickButton.IsVisible = false;

                    _manualEntryActive = false;

                    _subAssyVM.EntryFieldValue = entryField.Text;


                    entryField.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SubAssemblyMarriagePage: entryField_TextChanged " + ex.Message, ex.Source,
                    GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        private void SpecSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            try
            {
                entryField.Text = "";
                var newStep = Math.Round(e.NewValue / 1);
                SpecSlider.Value = newStep;
                var st = SpecSlider.Value.ToString().Split('.');
                var id = Convert.ToInt32(st[0]);

                if (_subAssyVM.SubAssyPartList.Count > 0)
                {
                    lblText.Text = _subAssyVM.SubAssyPartList[id].SubAssyPartSeq + ") ";
                    lblTitle.Text = _subAssyVM.SubAssyPartList[id].SubAssyPartName;

                    if (!GlobalSettings.Instance.sliderNotDragged)
                    {
                        BoxViewStatus.BackgroundColor = Color.FromHex(_subAssyVM.SubAssyPartList[id].SliderColor);
                    }
                }

                GlobalSettings.Instance.sliderNotDragged = false;
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("SubAssemblyMarriagePage: SpecSlider_ValueChanged " + ex.Message, ex.Source,
                    GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
    }
}
