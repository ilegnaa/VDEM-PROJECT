using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Models;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views.Hamburger
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class HamburgerMenuPage : MasterDetailPage
    {
        public HamburgerMenuPage()
        {
            InitializeComponent();
        }
    }
}