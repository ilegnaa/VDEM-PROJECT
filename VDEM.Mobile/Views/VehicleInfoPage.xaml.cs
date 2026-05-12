using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class VehicleInfoPage : ContentPage
    {
        public VehicleInfoPage()
        {
            InitializeComponent();
        }
        protected override bool OnBackButtonPressed()
        {
            GlobalSettings.Instance.isVehicleInfo = false;
            return base.OnBackButtonPressed();
        }
    }
}