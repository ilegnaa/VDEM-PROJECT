using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Xamarin.Forms;
using VDEM.Mobile.Models;
using Prism.Navigation;
using Prism.Services;
using System;
using VDEM.Mobile.Services;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using VDEM.Mobile.Resources.AppResources;

namespace VDEM.Mobile.ViewModels
{
    public class ProcessSelectionViewModel : ViewModelBase
    {
        private ObservableCollection<InspectionProcessModel> _lists;
        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }

        public DateTime _date = DateTime.Now;
        public DateTime Date => _date;

        private string _shiftName;
        public string ShiftName
        {
            get { return _shiftName; }
            set { SetProperty(ref _shiftName, value); }
        }

        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { SetProperty(ref _userID, value); }
        }

        private string _processCode;
        public string ProcessCode
        {
            get { return _processCode; }
            set { SetProperty(ref _processCode, value); }
        }

        private string _selectedProcessCode;
        public string SelectedProcessCode
        {
            get => _selectedProcessCode;
            set => SetProperty(ref _selectedProcessCode, value);
        }

        // private List<TB_M_PROCESS_MASTER> _processList;
        private List<string> _processStringList;


        public List<string> ProcessStringList
        {
            get => _processStringList;
            set => SetProperty(ref _processStringList, value);
        }

        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }

        public ObservableCollection<InspectionProcessModel> Lists
        {
            get => _lists;
            set => SetProperty(ref _lists, value);
        }

        public ICommand CancelCommand { get; }
        public ICommand ProcessSelectedCommand { get; }

        public ProcessSelectionViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices)
            : base(navigationService)
        {
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;

            // Initialize properties
            UserID = GlobalSettings.Instance.GlobalUserID;
            ShiftName = "Shift " + GlobalSettings.Instance.GlobalShiftName;
            CanExecute = true;
            ProcessCode = GlobalSettings.Instance.GlobalProcessCode + " " + GlobalSettings.Instance.GlobalProcessName;

            // Initialize commands
            CancelCommand = new DelegateCommand(OnCancel).ObservesCanExecute(() => CanExecute);
            ProcessSelectedCommand = new DelegateCommand<InspectionProcessModel>(OnProcessSelected)
     .ObservesCanExecute(() => CanExecute);


            // Load process list from the database
            LoadProcessListAsync();
        }
        private async Task LoadProcessListAsync()
        {
            try
            {
                // Fetch the process list from the database as TB_M_PROCESS_MASTER
                
                var processMasterList = App.Database.GetProcessList();
                if (GlobalSettings.Instance.IsVehicleInspection)
                { 
                    processMasterList = processMasterList.Where(x => x.PROCESS_CATEGORY.ToLower() == "inspection process").ToList();
                }

                // Convert TB_M_PROCESS_MASTER to InspectionProcessModel
                var processList = processMasterList
                    .Select(item => new InspectionProcessModel
                    {
                        Process = item.PROCESS_NAME,
                        LineId = item.PK_ID_LINE,
                        ProcessId = item.PK_ID,
                        ProcessCode = item.PROCESS_CODE,
                        ProcessName = item.PROCESS_NAME
                    })
                    .ToList();

                // Check if the process list needs to be filtered based on line scanning
                if (GlobalSettings.Instance.IsLineScanned)
                {
                    decimal selectedLineId = GlobalSettings.Instance.SelectedLineId;
                    processList = processList
                        .Where(p => p.LineId == selectedLineId) // Use the correct property name for filtering
                        .ToList();

                }

                // Check if the group is scanned and filter by all lines in the group
                if (GlobalSettings.Instance.IsGroupScanned)
                {
                    decimal selectedGroupId = GlobalSettings.Instance.SelectedGroupId; // Assuming this is available
                    List<decimal> lineIdForGroup = App.Database.GetLineIdForGroup(selectedGroupId); // Fetch the single lineId based on groupId

                    processList = processList
                        .Where(p => lineIdForGroup.Contains(p.ProcessId)) // Filter to include processes belonging to the fetched line id
                        .ToList();
                }


                // Check if only scanned processes should be displayed
                if (GlobalSettings.Instance.IsProcessScanned)
                {
                    decimal selectedProcessId = GlobalSettings.Instance.SelectedProcessId;
                    processList = processList
                        .Where(p => p.ProcessId == selectedProcessId) // Filter to include only scanned processes
                        .ToList();
                }

                // Update Lists
                Lists = new ObservableCollection<InspectionProcessModel>(processList);
            }
            catch (Exception ex)
            {
                // Handle exception (e.g., show a dialog or log the error)
                await _pageDialogService.DisplayAlertAsync("Error", "Failed to load processes.", "OK");
            }

        }


        private void OnProcessSelected(InspectionProcessModel selectedProcess)
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    GlobalSettings.Instance.GlobalProcessCode = selectedProcess.ProcessCode;
                    GlobalSettings.Instance.GlobalProcessName = selectedProcess.ProcessName;
                    if (GlobalSettings.Instance.IsVehicleInspection)
                    {
                        NavigationService.NavigateAsync("VehicleInspectionSummaryPage");
                    }
                    else
                    {
                        NavigationService.NavigateAsync("VehicleScanPage");
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle the exception
            }
            finally
            {
                CanExecute = true;
            }
        }

        private void OnCancel()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;

                    if (GlobalSettings.Instance.IsVehicleInspection)
                    {
                        NavigationService.NavigateAsync("FunctionSelectionPage");
                    }
                    else if(GlobalSettings.Instance.IsPendingInspectionMain)
                    {
                        NavigationService.NavigateAsync("PendingSummaryPage");
                    }
                    else
                    {
                        NavigationService.NavigateAsync("DefectSummaryPage");
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle the exception
            }
            finally
            {
                CanExecute = true;
            }
        }
    }
}
