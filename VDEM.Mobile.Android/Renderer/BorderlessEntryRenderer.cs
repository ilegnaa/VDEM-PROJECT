using Android.Content;
using Android.Graphics.Drawables;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;
using VDEM.Mobile.CustomRenderers;
using VDEM.Mobile.Droid.Renderer;
using AColor = Android.Graphics.Color;

[assembly: ExportRenderer(typeof(BorderlessEntry), typeof(BorderlessEntryRenderer))]
namespace VDEM.Mobile.Droid.Renderer
{
    public class BorderlessEntryRenderer : EntryRenderer
    {
        AColor _originalTextColor;
        bool _hasStoredColor = false;

        public BorderlessEntryRenderer(Context context) : base(context)
        {
        }

        protected override void OnElementChanged(ElementChangedEventArgs<Entry> e)
        {
            base.OnElementChanged(e);

            if (Control == null)
                return;

            // Remove underline / border
            Control.Background = new ColorDrawable(AColor.Transparent);

            // ✅ Respect TextColor from XAML if specified
            if (Element?.TextColor != Xamarin.Forms.Color.Default)
            {
                var xfColor = Element.TextColor;
                _originalTextColor = AColor.Rgb(
                    (int)(xfColor.R * 255),
                    (int)(xfColor.G * 255),
                    (int)(xfColor.B * 255));
                _hasStoredColor = true;
                Control.SetTextColor(_originalTextColor);
            }
            else
            {
                // Store current system color if no custom TextColor
                if (!_hasStoredColor)
                {
                    _originalTextColor = new AColor(Control.CurrentTextColor);
                    _hasStoredColor = true;
                }
            }

            ApplyTextColor();
        }

        protected override void OnElementPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            base.OnElementPropertyChanged(sender, e);

            if (e.PropertyName == VisualElement.IsEnabledProperty.PropertyName ||
                e.PropertyName == Entry.TextColorProperty.PropertyName)
            {
                ApplyTextColor();
            }
        }

        private void ApplyTextColor()
        {
            if (Control == null)
                return;

            if (Element?.IsEnabled == false)
            {
                // ✅ Disabled → Force black
                Control.SetTextColor(AColor.Black);
                Control.Alpha = 1f;
            }
            else
            {
                // ✅ Enabled → Use original or XAML TextColor
                if (Element?.TextColor != Xamarin.Forms.Color.Default)
                {
                    var xfColor = Element.TextColor;
                    var color = AColor.Rgb(
                        (int)(xfColor.R * 255),
                        (int)(xfColor.G * 255),
                        (int)(xfColor.B * 255));
                    Control.SetTextColor(color);
                }
                else if (_hasStoredColor)
                {
                    Control.SetTextColor(_originalTextColor);
                }

                Control.Alpha = 1f; // make sure not faded
            }
        }
    }
}
