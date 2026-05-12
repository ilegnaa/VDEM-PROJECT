using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using Xamarin.Forms;
using VDEM.Lib.Interface.Authentication;
using Prism.Commands;

namespace VDEM.Mobile.ViewModels
{
    public class PasswordChangeViewModel : ViewModelBase
    {
        #region Properties
        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }

        private string _oldPassword;
        public string OldPassword
        {
            get { return _oldPassword; }
            set { SetProperty(ref _oldPassword,value); }
        }

        private string _newPassword;
        public string NewPassword
        {
            get { return _newPassword; }
            set { SetProperty(ref _newPassword, value); }
        }

        private string _cnewPassword;
        public string CNewPassword
        {
            get { return _cnewPassword; }
            set { SetProperty(ref _cnewPassword, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        #endregion

        #region Commands
        public ICommand SaveCommand { get; }
        #endregion

        public PasswordChangeViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            CanExecute = true;
            SaveCommand = new DelegateCommand(OnSave).ObservesCanExecute(() => CanExecute);
        }

        #region Methods
        async void OnSave()
        {
            try 
            {
                if(CanExecute)
                {
                    CanExecute = false;
                    bool isEqual = string.Equals(NewPassword, CNewPassword);
                    if (!isEqual)
                    {
                        await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.PassNotMatch, StringResource.OkText);
                    }
                    else
                    {
                        var userDetails = new ChangeUserPasswordIP { oldPassword = OldPassword, newPassword = NewPassword, userId = GlobalSettings.Instance.GlobalUserID, source = "Mobile", deviceId = GlobalSettings.Instance.Device_ID };
                        var response = await _vDEMServices.PostPassChange(userDetails);
                        if (response != null)
                        {
                            if (response.returnValue >= 0)
                            {
                                await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.PassUpdate, StringResource.OkText);
                                await NavigationService.NavigateAsync("LoginPage");
                            }
                            else
                            {
                                await _pageDialogService.DisplayAlertAsync(string.Empty, response.returnMessage, StringResource.OkText);
                            }
                        }
                    }
                }
                
            }
            catch(Exception ex)
            {
                App.WriteLog.Log("Password Change: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
            }
        }
        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            if(parameters.ContainsKey("OldPwd"))
            {
                OldPassword = parameters["OldPwd"] as string;
            }
        }
        #endregion
    }
}
