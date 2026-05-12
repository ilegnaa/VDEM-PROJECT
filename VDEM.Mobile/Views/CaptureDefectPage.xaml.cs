using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.CustomRenderers;
using VDEM.Mobile.Views.Popup;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CaptureDefectPage : ContentPage
    {
        public CaptureDefectPage()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex) { }

            
        }

        
    }
}