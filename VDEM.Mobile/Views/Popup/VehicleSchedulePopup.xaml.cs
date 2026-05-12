using Rg.Plugins.Popup.Pages;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views.Popup
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class VehicleSchedulePopup : PopupPage
    {
        public string VehicleSchedule { get; set; }
        public string Process { get; set; }

        public VehicleSchedulePopup(string vehicleSchedule, string process)
        {
            InitializeComponent();

            VehicleSchedule = vehicleSchedule;
            Process = process;

            BindingContext = this; 
        }
    }
}
