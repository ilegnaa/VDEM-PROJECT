using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace VDEM.Mobile.CustomRenderers
{
    public interface IImageResizer
    {
        byte[] MakeViewShot(Xamarin.Forms.View view);
        byte[] RotateImage(byte[] bytes);
        Task<byte[]> ResizeImage(byte[] imageData, float width, float height);
    }
}
