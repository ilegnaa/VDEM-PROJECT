using Android.App;
using Android.Content;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Views.InputMethods;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using VDEM.Mobile.CustomRenderers;
using VDEM.Mobile.Droid.Renderer;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ExportRenderer(typeof(BorderlessWithoutFocus), typeof(BorderlessWithoutFocusRenderer))]
namespace VDEM.Mobile.Droid.Renderer
{
    public class BorderlessWithoutFocusRenderer : EntryRenderer
    {
        public BorderlessWithoutFocusRenderer(Context context) : base(context)
        {
        }
        protected override void OnElementChanged(ElementChangedEventArgs<Entry> e)
        {
            base.OnElementChanged(e);
            if(Control != null)
            {
                //Control.Background = new ColorDrawable(Android.Graphics.Color.Transparent);
                Control.RequestFocus();
                EditText editText = Control as EditText;
                editText.Background = new ColorDrawable(Android.Graphics.Color.Transparent);
                //editText.InputType = Android.Text.InputTypes.Null;
                editText.ShowSoftInputOnFocus = false;
                editText.RequestFocus();
                //editText.FocusedByDefault = true;
                editText.InputType = Android.Text.InputTypes.TextVariationVisiblePassword;

                //editText.GetFocusable();

                //editText.FocusedByDefault = true;

                //editText.Focusable = true;

                //editText.FocusableInTouchMode = true;

                //editText.DefaultFocusHighlightEnabled = true;
            }
        }

        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            base.OnElementPropertyChanged(sender, e);
            Entry entry = sender as Entry;
            EditText editText = Control as EditText;
            if (this.Control != null && e.PropertyName == "Placeholder")
            {
                if (entry != null && entry.IsVisible)
                {
                    if (GlobalSettings.Instance.test == 1)
                    {
                        GlobalSettings.Instance.test = 2;
                        editText.RequestFocus();
                        editText.FocusedByDefault = true;
                        editText.DefaultFocusHighlightEnabled = true;
                        editText.GetFocusable();

                        editText.Focusable = true;
                        Control.RequestFocus();
                    }


                    //    //IBinder b;
                    //    //b = new Binder();
                    //    //InputMethodManager inputMethodManager = this.Control.Context.GetSystemService(Android.Content.Context.InputMethodService) as InputMethodManager;
                    //    //inputMethodManager.ShowSoftInput(this.Control, ShowFlags.Forced);
                    //    //inputMethodManager.HideSoftInputFromInputMethod(b, HideSoftInputFlags.None);
                    //    //inputMethodManager.ToggleSoftInput(ShowFlags.Forced, HideSoftInputFlags.ImplicitOnly);
                    //}
                }
            }
             
        }
    }
}