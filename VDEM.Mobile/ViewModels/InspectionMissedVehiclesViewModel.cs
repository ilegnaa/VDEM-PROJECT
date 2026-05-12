using Acr.UserDialogs;
using Android.Media.Effect;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Linq;
using VDEM.Lib.Interface.VehicleTransaction;
using VDEM.Mobile.Models;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using Xamarin.Forms;
using ZXing.QrCode.Internal;
using static Android.Media.Audiofx.DynamicsProcessing;

namespace VDEM.Mobile.ViewModels
{
    public class InspectionMissedVehiclesViewModel : ViewModelBase
    {
        private ObservableCollection<InspectionMissedVehiclesModel> _vehiclePendingList;
        private string _selectedVinNo;

        public ObservableCollection<InspectionMissedVehiclesModel> VehiclePendingList
        {
            get => _vehiclePendingList;
            set => SetProperty(ref _vehiclePendingList, value);
        }

        public string SelectedVINNO
        {
            get => _selectedVinNo;
            set => SetProperty(ref _selectedVinNo, value);
        }
        private string _pageTitle;
        public string PageTitle
        {
            get => _pageTitle;
            set => SetProperty(ref _pageTitle, value);
        }
        private string _proceedBtnText;
        public string ProceedButtonText
        {
            get => _proceedBtnText;
            set => SetProperty(ref _proceedBtnText, value);
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        public bool IsListEmpty => VehiclePendingList == null || VehiclePendingList.Count == 0;

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public ICommand CancelCommand { get; set; }
        public ICommand SkipCommand { get; set; }
        public ICommand InspectCommand { get; set; }
        public ICommand ProceedCurrentVehicleCommand { get; set; }
        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }
        public InspectionMissedVehiclesViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            try
            {
                // Initialize commands
                CanExecute = true;
                _pageDialogService = pageDialogService;
                _vDEMServices = vDEMServices;
                InspectCommand = new DelegateCommand<InspectionMissedVehiclesModel>(OnInspect).ObservesCanExecute(() => CanExecute);
                SkipCommand = new DelegateCommand<InspectionMissedVehiclesModel>(OnSkip).ObservesCanExecute(() => CanExecute);
                CancelCommand = new DelegateCommand(OnCancel);
                ProceedCurrentVehicleCommand = new DelegateCommand(ProceedCurrentVehicleTapped);
                VehiclePendingList = new ObservableCollection<InspectionMissedVehiclesModel>();
                PageTitle = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;
                
                SelectedVINNO = GlobalSettings.Instance.ScannedVIN;
                ProceedButtonText = GlobalSettings.Instance.IsSubAssyLine ? "Proceed with current Sub Assy Part" : "Proceed with current Vehicle";
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("InspectionMissedViewModel Constructor: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        
        private void OnCancel()
        {
            try
            {
                if(CanExecute)
                NavigationService.NavigateAsync("VehicleScanPage");
            }
            catch(Exception ex)
            {
                App.WriteLog.Log("InspectionMissedViewModel On Cancel: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            
        }

        private async void OnSkip(InspectionMissedVehiclesModel model)
        {
            try
            {
                //List<double> pendingVehicles = new List<double>();
                //pendingVehicles.Add(model.PK_ID_VEHICLE);
                //await InsertInspectionMissVehicles(pendingVehicles);
                App.Database.Save_InspectionMissVehicles(model.PK_ID_VEHICLE,0,model.VINNO,"");
                VehiclePendingList.Remove(model);
                UpdateSerialNumbers();

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("InspectionMissedViewModel On Cancel: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }

        }

        private void OnInspect(InspectionMissedVehiclesModel model)
        {
            try
            {
                if(CanExecute)
                {
                    GlobalSettings.Instance.InspectedVIN = model.VINNO;
                    NavigationService.NavigateAsync("VehicleScanPage");
                }
                
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("InspectionMissedViewModel On OnInspect: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }

        }
        private async void ProceedCurrentVehicleTapped()
        {
            try
            {
                UserDialogs.Instance.ShowLoading();
                if (GlobalSettings.Instance.IsSingleDefectAddition)
                {
                    await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/VehicleInspectionSummaryPage/AddDefectPage");
                }
                else
                {
                    GlobalSettings.Instance.GlobalSpecList = new System.Collections.ObjectModel.ObservableCollection<Models.SpecMainModel>();
                    if (App.Database.Get_CriticalPartData()?.ENTRY_COUNT == 0)
                    {
                        
                        if (GlobalSettings.Instance.IsMarriageProcess && !GlobalSettings.Instance.IsMarriageProcessCompleted && App.Database.GetMarriageItems().Count > 0)
                        {
                            NavigationParameters np = new NavigationParameters();
                            np.Add("isMarriageProcessCompleted", GlobalSettings.Instance.IsMarriageProcessCompleted);
                            await NavigationService.NavigateAsync("SubAssemblyMarriagePage", np);
                        }
                        else if (GlobalSettings.Instance.IsMarriageProcess && GlobalSettings.Instance.IsMarriageProcessCompleted && GlobalSettings.Instance.SubAssyPartId != null && GlobalSettings.Instance.SubAssyPartId.Count > 0)
                        {
                            NavigationParameters np = new NavigationParameters();
                            np.Add("subAssyPartID", GlobalSettings.Instance.SubAssyPartId);
                            np.Add("isMarriageProcessCompleted", GlobalSettings.Instance.IsMarriageProcessCompleted);
                            await NavigationService.NavigateAsync("SubAssemblyMarriagePage", np);

                        }
                        else if (GlobalSettings.Instance.ApplicableId <= 0)
                        {

                            NavigationParameters np = new NavigationParameters();
                            np.Add("NoSchedule", "NoSchedule");
                            await NavigationService.NavigateAsync("CheckListPage", np);
                            return;
                        }
                        else
                        {
                            await NavigationService.NavigateAsync("../CheckListPage");

                        }
                    }
                    else
                    {
                        await NavigationService.NavigateAsync("../ReInspectionPage");
                    }

                }
                
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("InspectionMissedViewModel ProceedCurrentVehicleTapped: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }

        }
        private void UpdateSerialNumbers()
        {
            int serialNumber = 1;
            foreach (var vehicle in VehiclePendingList)
            {
                vehicle.SerialNumber = serialNumber.ToString();
                serialNumber++;
            }
        }
        public override async void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            try
            {
                UserDialogs.Instance.ShowLoading();

                if (parameters.ContainsKey("PendingVehicleList"))
                {
                    VehiclePendingList = new ObservableCollection<InspectionMissedVehiclesModel>();
                    var inspectionMissedVehicles = parameters["PendingVehicleList"] as List<PendingVehicleDetails>;
                    if (inspectionMissedVehicles != null && inspectionMissedVehicles.Count > 0)
                    {
                        int serialNumber = 1;
                        foreach (var item in inspectionMissedVehicles)
                        {
                            InspectionMissedVehiclesModel inspectionMissedVehiclesModel = new InspectionMissedVehiclesModel();
                            inspectionMissedVehiclesModel.AssyNO = item.ASSY_NO;
                            inspectionMissedVehiclesModel.BodyNO = item.BODY_NO;
                            inspectionMissedVehiclesModel.VINNO = item.VIN_NO;
                            inspectionMissedVehiclesModel.IsSubAssy = GlobalSettings.Instance.IsSubAssyLine;
                            inspectionMissedVehiclesModel.PK_ID_VEHICLE = item.PK_ID_VEHICLE;
                            inspectionMissedVehiclesModel.SerialNumber = Convert.ToString(serialNumber);
                            VehiclePendingList.Add(inspectionMissedVehiclesModel);
                            serialNumber++;
                        }
                        
                    }
                    else
                    {
                        VehiclePendingList = new ObservableCollection<InspectionMissedVehiclesModel>();
                    }

                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("InspectionMissedViewModel: " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
            }
        }
    }
}
