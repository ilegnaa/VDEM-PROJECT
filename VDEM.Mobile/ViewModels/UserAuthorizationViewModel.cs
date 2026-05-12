
using Prism.Commands;
using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using VDEM.Mobile.Services;
using VDEM.Mobile.Services.Base;

namespace VDEM.Mobile.ViewModels
{
    public class UserAuthorizationViewModel : ViewModelBase
    {
        readonly IRequestProvider _requestProvider = new RequestProvider();


        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }



        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        private string _pageTitle;
        public string PageTitle
        {
            get { return _pageTitle; }
            set { _pageTitle = value; }
        }
        private string _errorMsg;
        public string ErrorMsg
        {
            get { return _errorMsg; }
            set { SetProperty(ref _errorMsg, value); }
        }


        public ICommand CancelCommand { get; }
        public ICommand Exit { get; }

        public UserAuthorizationViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            /*   Details = new ObservableCollection<TrimLineModel>();
               _ = GetData();*/
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            CanExecute = true;
            PageTitle = "";
            CancelCommand = new DelegateCommand(() => OnCancel()).ObservesCanExecute(() => CanExecute);
            Exit = new DelegateCommand(Button_Clicked).ObservesCanExecute(() => CanExecute);
            if (GlobalSettings.Instance.IsDeptValidationFailed)
            {
                ErrorMsg = GlobalSettings.Instance.IsLineScanned == true ? "line" : (GlobalSettings.Instance.IsGroupScanned == true ? "group" : "process");
            }
            else if (GlobalSettings.Instance.IsProcessCategoryValidationFailed)
            {
                if (GlobalSettings.Instance.FunctionalAccess == "InLine Repair" || GlobalSettings.Instance.FunctionalAccess == "Inline Repair+Henkaten")
                {
                    ErrorMsg = "Quality Gate Process / Quality Inspection Process";
                }
                else
                {
                    ErrorMsg = "Mfg. Process";
                }

            }


        }
        private void OnCancel()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    NavigationService.NavigateAsync("../ProcessScanPage");
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                CanExecute = true;
            }
        }
        private void Button_Clicked()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    NavigationService.NavigateAsync("../ProcessScanPage");
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                CanExecute = true;
            }
        }

    }
}
