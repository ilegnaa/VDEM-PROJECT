using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Services;
using VDEM.Mobile.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class VehicleCriteriaPage : ContentPage
	{
		private VehicleCriteriaViewModel _vehicleListVM;
        public IPageDialogService _pageDialogService { get; set; }
        public INavigationService navigationService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }
		public VehicleCriteriaPage()
		{ }
        public VehicleCriteriaPage (INavigationService navigation, IPageDialogService pageDialog, IVDEMServices vdemservice)
		{
			try 
			{
                InitializeComponent();
                navigationService = navigation;
				_pageDialogService = pageDialog;
				_vDEMServices = vdemservice;
                BindingContext = _vehicleListVM = new VehicleCriteriaViewModel(navigation, pageDialog, vdemservice);
            }
			catch (Exception ex) 
			{
			
			}	
		}
		
	}
}