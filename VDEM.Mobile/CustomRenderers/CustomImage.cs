using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace VDEM.Mobile.CustomRenderers
{
    public class CustomImage : Image
    {
        public event EventHandler<PointEventArgs> TapEvent;
        public void OnTapEvent(int x, int y)
        {
            var method = TapEvent;
            if (method != null)
            {
                method(this, new PointEventArgs(x, y));
            }
        }
        public class PointEventArgs : EventArgs
        {
            public int X { get; set; }
            public int Y { get; set; }
            public PointEventArgs(int x, int y)
            {
                X = x;
                Y = y;
            }
        }
    }
}
