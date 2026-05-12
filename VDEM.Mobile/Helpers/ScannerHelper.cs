using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ZXing.Mobile;

namespace VDEM.Mobile.Helpers
{
    public class ScannerHelper
    {
        public static async Task<ZXing.Result> ScanConnection()
        {
            try
            {
                MobileBarcodeScanningOptions options = new ZXing.Mobile.MobileBarcodeScanningOptions()
                {
                    AutoRotate = false,
                    UseNativeScanning = true,
                    DisableAutofocus = true,
                    TryHarder = true,
                    PossibleFormats = new List<ZXing.BarcodeFormat>() { ZXing.BarcodeFormat.QR_CODE }
                };
                //ZXing.Mobile.

                MobileBarcodeScanner scanner = new ZXing.Mobile.MobileBarcodeScanner();
                scanner.TopText = GlobalSettings.Instance.GlobalUserID + "  " + "Shift " + GlobalSettings.Instance.GlobalShiftName;
                scanner.BottomText = "Wait for the barcode to automatically scan!";
                scanner.CancelButtonText = "Cancel";
                
                scanner.Cancel();

                scanner.AutoFocus();
                ZXing.Result result = await scanner.Scan(options);
                //if(result == null)
                //{
                    
                //}

                return result;
            }
            catch(Exception ex)
            {
                return null;
            }
            
        }
    }
}
