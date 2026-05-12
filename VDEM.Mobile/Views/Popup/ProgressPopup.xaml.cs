using Rg.Plugins.Popup.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views.Popup
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ProgressPopup : PopupPage
    {
        public ProgressPopup()
        {
            InitializeComponent();
        }
        public string Message { get; set; }
        public ProgressPopup(string message)
        {
            InitializeComponent();
            ProgressMessage.Text = message;
            ProgressStatus.Text = "%";
            
            Message = message;
        }
    }
}