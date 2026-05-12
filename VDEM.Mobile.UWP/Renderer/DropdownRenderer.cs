using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.CustomRenderers;
using VDEM.Mobile.UWP.Renderer;
using Xamarin.Forms;
using Xamarin.Forms.Platform.UWP;

[assembly: ExportRenderer(typeof(DropDown), typeof(DropdownRenderer))]
namespace VDEM.Mobile.UWP.Renderer
{
    public class DropdownRenderer : ViewRenderer<DropDown, Xamarin.Forms.Platform.UWP.FormsComboBox>
    {
        FormsComboBox comboBox;
        protected override void OnElementChanged(ElementChangedEventArgs<DropDown> e)
        {
            base.OnElementChanged(e);
            try
            {
                if (Control == null)
                {
                    comboBox = new FormsComboBox();
                    comboBox.Header = string.Empty;
                    comboBox.HeaderTemplate = null;
                    SetNativeControl(comboBox);
                }
                if (Control != null)
                {
                    //Control.BorderThickness = new Windows.UI.Xaml.Thickness(0);
                    Control.Margin = new Windows.UI.Xaml.Thickness(0);
                    //Control.Padding = new Windows.UI.Xaml.Thickness(0);
                    Control.SelectionChanged += Control_SelectionChanged;
                    if (e.OldElement != null)
                    {
                        Control.SelectionChanged -= Control_SelectionChanged;
                    }
                    if (e.NewElement != null)
                    {
                        var view = e.NewElement;


                        if (view.SelectedIndex != -1)
                        {
                            Control.SelectedIndex = view.SelectedIndex;
                        }

                        Control.SelectionChanged += Control_SelectionChanged;
                        Control.ItemsSource = view.ItemsSource;
                    }
                }
               
            }
            catch (Exception ex)
            {

            }
        }

        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            var view = Element;
            if (e.PropertyName == DropDown.ItemsSourceProperty.PropertyName)
            {
                Control.ItemsSource = view.ItemsSource;
            }
            if (e.PropertyName == DropDown.SelectedIndexProperty.PropertyName)
            {
                Control.SelectedIndex = view.SelectedIndex;
            }
            base.OnElementPropertyChanged(sender, e);
        }
        private void Control_SelectionChanged(object sender, Windows.UI.Xaml.Controls.SelectionChangedEventArgs e)
        {
            var view = Element;
            if (view != null)
            {
                view.SelectedIndex = e.AddedItems.Count;
                view.OnItemSelected(0);
            }
        }

    }
}
