using Android.App;
using Android.Content;
using Android.Graphics;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.CustomRenderers;
using VDEM.Mobile.Droid.Renderer;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: Dependency(typeof(ImageResizer))]
namespace VDEM.Mobile.Droid.Renderer
{
    public class ImageResizer : IImageResizer
    {
        public ImageResizer()
        {
        }
        public async Task<byte[]> ResizeImage(byte[] imageData, float width, float height)
        {
            return ResizeImageAndroid(imageData, width, height);
        }
        public static byte[] ResizeImageAndroid(byte[] imageData, float width, float height)
        {
            // Load the bitmap
            Bitmap originalImage = BitmapFactory.DecodeByteArray(imageData, 0, imageData.Length);
            //Bitmap resizedImage = Bitmap.CreateScaledBitmap(originalImage, (int)width, (int)height, false);
            using (MemoryStream ms = new MemoryStream())
            {
                originalImage.Compress(Bitmap.CompressFormat.Jpeg, 20, ms);
                return ms.ToArray();
            }
        }
        public byte[] RotateImage(byte[] bytes)
        {
            Bitmap bitmap = BitmapFactory.DecodeByteArray(bytes, 0, bytes.Length);
            Matrix matrix = new Matrix();
            matrix.PreRotate(90);
            var rotatedBitmap = Bitmap.CreateBitmap(bitmap, 0, 0, bitmap.Width, bitmap.Height, matrix, true);
            MemoryStream stream = new MemoryStream();
            rotatedBitmap.Compress(Bitmap.CompressFormat.Png, 100, stream);
            return stream.ToArray();
        }

        public byte[] MakeViewShot(Xamarin.Forms.View view)
        {
            var nativeView = view.GetRenderer().View;
            var wasDrawingCacheEnabled = nativeView.DrawingCacheEnabled;
            nativeView.DrawingCacheEnabled = true;
            nativeView.BuildDrawingCache(false);
            var bitmap = nativeView.GetDrawingCache(false);
            // TODO: Save bitmap and return filepath
            MemoryStream stream = new MemoryStream();
            bitmap.Compress(Bitmap.CompressFormat.Png, 100, stream);
            return stream.ToArray();

            //nativeView.DrawingCacheEnabled = wasDrawingCacheEnabled;
        }
    }
}