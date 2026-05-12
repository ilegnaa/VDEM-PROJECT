using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using static Android.App.Assist.AssistStructure;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MultiSelectPopupPage : ContentView
    {
        private VehicleCriteriaViewModel _viewModel;
        public MultiSelectPopupPage(VehicleCriteriaViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }
    }
}