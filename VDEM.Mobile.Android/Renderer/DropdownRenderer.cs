using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using VDEM.Mobile.CustomRenderers;
using VDEM.Mobile.Droid.Renderer;
using Xamarin.Forms;
using Android.Graphics;
using Xamarin.Forms.Platform.Android;

[assembly: ExportRenderer(typeof(DropDown), typeof(DropdownRenderer))]
namespace VDEM.Mobile.Droid.Renderer
{
    public class DropdownRenderer : ViewRenderer<DropDown, Spinner>
    {
        Spinner spinner;
        public DropdownRenderer(Context context) : base(context)
        {
        }
        protected override void OnElementChanged(ElementChangedEventArgs<DropDown> e)
        {
            base.OnElementChanged(e);
            try
            {
                if (Control == null)
                {
                    spinner = new Spinner(Context);
                    SetNativeControl(spinner);
                }
                if (e.OldElement != null)
                {
                    Control.ItemSelected -= OnItemSelected;
                }
                if (e.NewElement != null)
                {
                    var view = e.NewElement;

                    ArrayAdapter adapter = new ArrayAdapter(Context, Android.Resource.Layout.SimpleListItem1, view.ItemsSource);
                    Control.Adapter = adapter;

                    if (view.SelectedIndex != -1)
                    {
                        Control.SetSelection(view.SelectedIndex);
                    }

                    Control.ItemSelected += OnItemSelected;

                    if (Control.SelectedView is TextView tv)
                        tv.SetTextColor(Android.Graphics.Color.Black);
                }
            }
            catch(Exception ex)
            {
                App.WriteLog.Log("DropdownRenderer OnElementChanged: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        private void OnItemSelected(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            try
            {
                var view = Element;
                if (view != null)
                {
                    view.SelectedIndex = e.Position;
                    view.OnItemSelected(e.Position);
                }
                if (Control.SelectedView is TextView tv)
                    tv.SetTextColor(Android.Graphics.Color.Black);
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("DropdownRenderer OnItemSelected: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            try
            {
                base.OnElementPropertyChanged(sender, e);
                var view = Element;
                if (e.PropertyName == DropDown.ItemsSourceProperty.PropertyName)
                {
                    if(view.ItemsSource != null)
                    {
                        ArrayAdapter adapter = new ArrayAdapter(Context, Android.Resource.Layout.SimpleListItem1, view.ItemsSource);
                        Control.Adapter = adapter;
                    }
                }
                if (e.PropertyName == DropDown.SelectedIndexProperty.PropertyName)
                {
                    Control.SetSelection(view.SelectedIndex);
                    if (Control.SelectedView is TextView tv)
                        tv.SetTextColor(Android.Graphics.Color.Black);
                }
            }
            catch(Exception ex)
            {
                App.WriteLog.Log("DropdownRenderer OnElementPropertyChanged: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
    }
}