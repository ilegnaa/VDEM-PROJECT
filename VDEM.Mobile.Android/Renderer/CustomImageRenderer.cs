using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VDEM.Mobile.CustomRenderers;
using VDEM.Mobile.Droid.Renderer;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;


[assembly: ExportRenderer(typeof(CustomImage), typeof(CustomImageRenderer))]
namespace VDEM.Mobile.Droid.Renderer
{
    [Obsolete]
    public class CustomImageRenderer : ImageRenderer, GestureDetector.IOnGestureListener, Android.Views.View.IOnTouchListener
    {

        #region properties
        private CustomImage formsElement;
        private ImageView nativeElement;
        private GestureDetector _gestureDetector;
        #endregion

        protected override void OnElementChanged(ElementChangedEventArgs<Image> e)
        {
            base.OnElementChanged(e);
            if (e.NewElement != null)
            {
                // Grab the Xamarin.Forms element from the incoming event
                formsElement = e.NewElement as CustomImage;
                // Grab the native implementation of the Xamarin.Forms element from the incoming event
                nativeElement = Control as ImageView;
                // Use this object to handle the touch events coming from the native elemtn
                nativeElement.SetOnTouchListener(this);
                // Create a gesture detector, and use this object to handle its events
                _gestureDetector = new GestureDetector(this);
            }
        }

        public bool OnSingleTapUp(MotionEvent e)
        {
            formsElement.OnTapEvent((int)e.GetX(), (int)e.GetY());
            return true;
        }

        public bool OnTouch(Android.Views.View v, MotionEvent e)
        {
            _gestureDetector.OnTouchEvent(e);
            return true;
        }
        public bool OnDown(MotionEvent e)
        {
            return true;
        }
        public bool OnFling(MotionEvent e1, MotionEvent e2, float velocityX, float velocityY)
        {
            return false;
        }

        public void OnLongPress(MotionEvent e)
        {
        }

        public bool OnScroll(MotionEvent e1, MotionEvent e2, float distanceX, float distanceY)
        {
            return false;
        }

        public void OnShowPress(MotionEvent e)
        {
        }
    }
}