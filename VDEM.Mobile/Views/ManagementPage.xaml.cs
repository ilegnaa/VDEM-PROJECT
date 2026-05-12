using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Services;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ManagementPage : ContentPage
    {
        public ManagementPage()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex) { }

        }
    }
}