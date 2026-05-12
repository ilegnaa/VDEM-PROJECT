using Prism.Navigation;
using Prism.Services;
using System;
using System.Collections.Generic;
using System.Windows.Input;
using VDEM.Mobile.Resources.AppResources;
using VDEM.Mobile.Services;
using Xamarin.Forms;
using VDEM.Lib.Interface.Authentication;
using VDEM.Lib.Interface.MasterData;
using System.Threading.Tasks;
using VDEM.Mobile.Interfaces;
using Acr.UserDialogs;
using System.Net.Http;
using System.IO;
using VDEM.Mobile.Views.Popup;
using Rg.Plugins.Popup.Services;
using System.Net;
using Prism.Commands;
using System.Diagnostics;
using Android.App;

namespace VDEM.Mobile.ViewModels
{
    public class LoginPageViewModel : ViewModelBase
    {
        public IPageDialogService _pageDialogService { get; set; }
        public IVDEMServices _vDEMServices { get; set; }
        public ICommand ShowInfoCommand { get; }

        #region Properties

        private string _userName;
        public string UserName
        {
            get { return _userName; }
            set { SetProperty(ref _userName, value); }
        }
        private string _password;
        public string Password
        {
            get { return _password; }
            set { SetProperty(ref _password, value); }
        }

        private string _version;
        public string Version
        {
            get { return _version; }
            set { SetProperty(ref _version, value); }
        }

        private bool _isBusy;
        public bool IsBusy
        {
            get { return _isBusy; }
            set { SetProperty(ref _isBusy, value); }
        }
        private string _loaderText;
        public string LoaderText
        {
            get { return _loaderText; }
            set { SetProperty(ref _loaderText, value); }
        }
        private string _DeviceId;
        public string DeviceId
        {
            get { return _DeviceId; }
            set { SetProperty(ref _DeviceId, value); }
        }
        private bool _progressBarVisibility;
        public bool ProgressBarVisibility
        {
            get { return _progressBarVisibility; }
            set { SetProperty(ref _progressBarVisibility, value); }
        }

        private double _progress;
        public double Progress
        {
            get => _progress;
            set => SetProperty(ref _progress, value);
        }
        private string _progressStatus;
        public string ProgressStatus
        {
            get { return _progressStatus; }
            set { SetProperty(ref _progressStatus, value); }
        }
        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }
        #endregion

        #region Commands
        /// <summary>
        /// On click of Login
        /// </summary>
        public ICommand LoginCommand { get; }
        #endregion        

        /// <summary>
        /// Initializes a new instance of the <see cref="LoginPageViewModel"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        /// <param name="pageDialogService">The page dialog service.</param>
        /// <param name="vDEMServices">The v dem services.</param>
        public LoginPageViewModel(INavigationService navigationService, IPageDialogService pageDialogService, IVDEMServices vDEMServices) : base(navigationService)
        {
            Version = "Version: " + DependencyService.Get<IAppUpdater>().GetPackageVersion();
            DeviceId = "Device Id: " + GlobalSettings.Instance.Device_ID;
            _pageDialogService = pageDialogService;
            _vDEMServices = vDEMServices;
            CanExecute = true;
            LoginCommand = new DelegateCommand(OnLogin).ObservesCanExecute(() => CanExecute);
            ShowInfoCommand = new DelegateCommand(OnShowInfo).ObservesCanExecute(() => CanExecute);
            Progress = 0;
            ProgressStatus = "0%";
        }

        #region Methods
        /// <summary>
        /// Login Action
        /// </summary>
        async void OnLogin()
        {
            try
            {
                if (CanExecute)
                {
                    CanExecute = false;
                    bool isMappingMasterDataSuccess = false;
                    GlobalSettings.Instance.syncCount = 0;
                    //IsBusy = true;
                    //LoaderText = "Signing in..";
                    UserDialogs.Instance.ShowLoading("Signing in..");
                    int PkIdDivision = App.Database.Get_PkIdDivision();
                    if (!string.IsNullOrEmpty(UserName) && Password == "Pass1234" || Password == "pass1234")
                    {
                        
                        UserAuthenticationIP userDetails = new UserAuthenticationIP {userId = UserName, userPassword = Password, deviceId = GlobalSettings.Instance.Device_ID, source = "Mobile", pk_id_division = PkIdDivision };
                        var response = await _vDEMServices.PostLogin(userDetails);
                        if (response != null)
                        {
                            if (response.returnValue >= 0)
                            {
                                GlobalSettings.Instance.GlobalUserID = response.userID;
                                var np = new NavigationParameters();
                                np.Add("OldPwd", Password);
                                await NavigationService.NavigateAsync("PasswordChangePage", np);
                            }
                            else
                            {
                                await _pageDialogService.DisplayAlertAsync(string.Empty, response.returnMessage, StringResource.OkText);
                            }
                        }
                        else
                        {
                            await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.NetworkIssue, StringResource.OkText);
                        }
                    }
                    else if (!string.IsNullOrEmpty(UserName) && !string.IsNullOrEmpty(Password))
                    {
                        var userDetails = new UserAuthenticationIP { userId = UserName, userPassword = Password, deviceId = GlobalSettings.Instance.Device_ID, source = "Mobile", pk_id_division= PkIdDivision };
                        var response = await _vDEMServices.PostLogin(userDetails);

                        if (response != null)
                        {
                            if (response.returnValue >= 0)
                            {
                                if(true)
                                {
                                    if (response.plantCode != App.Database.Get_PlantCode())
                                    {
                                        await _pageDialogService.DisplayAlertAsync(StringResource.WrongPlantMsg, StringResource.DeviceNotMappedMsg + response.plantCode, StringResource.OkText);
                                        return;
                                    }
                                    else if (response.userDivId != App.Database.Get_ShopId())
                                    {
                                        await _pageDialogService.DisplayAlertAsync("Wrong Shop", StringResource.DeviceNotMappedMsg + " " + response.shop_Name, StringResource.OkText);
                                        return;
                                    }
                                    else if (response.mobilePermission == 0)
                                    {
                                        await _pageDialogService.DisplayAlertAsync("Unauthorized User", "No Mobile Access", StringResource.OkText);
                                        return;
                                    }
                                }
                                if (response.mobilePermission == 0)
                                {
                                    await _pageDialogService.DisplayAlertAsync("UNAUTHORIZED", "You don't have permission to access VDEM application.", StringResource.OkText);
                                }
                                else
                                {
                                    var currentVersion = Convert.ToDecimal(DependencyService.Get<IAppUpdater>().GetPackageVersion());
                                    var newVersion = Convert.ToDecimal(response.apkVersionNo);
                                    if (newVersion > currentVersion) // version check => currentVersion < newVersion
                                    {
                                        UserDialogs.Instance.HideLoading();
                                        var startDownload = await _pageDialogService.DisplayAlertAsync("UPDATE AVAILABLE", "Please ensure network connectivity before downloading.\n\nDownload now?", "YES", "NO");
                                        if (startDownload)
                                        {
                                            DependencyService.Get<IAccessFileService>().DeleteExistingAPKFile(true);
                                            App.WriteLog.Log("", "App Auto Update", GlobalSettings.Instance.GlobalUserID + ":" + "Starting Download");
                                            DependencyService.Get<IToastMessage>().Show("DOWNLOADING UPDATES\n\n\n" + "PLEASE WAIT !");
                                            UserDialogs.Instance.ShowLoading("Downloading Updates...");
                                            var isDownloadSuccess = await Task.Run(async () => await DownloadAPKAsync(GlobalSettings.Instance.apkURL + response.apkFileName, response.apkFileName, response.apkfileSize));
                                            UserDialogs.Instance.HideLoading();
                                            //var isDownloadSuccess = await DownloadAPKAsync(GlobalSettings.Instance.apkURL + response.apkFileName, response.apkFileName, response.apkfileSize);
                                            if (isDownloadSuccess)
                                            {
                                                DependencyService.Get<IAccessFileService>().DeleteExistingAPKFile(false);
                                                App.WriteLog.Log("", "App Auto Update", GlobalSettings.Instance.GlobalUserID + ":" + "Download Completed");
                                                DependencyService.Get<IToastMessage>().Show("Installing...");
                                                var isInstallSuccess = await DependencyService.Get<IAppUpdater>().InstallAPKAsync(response.apkFileName);
                                                App.WriteLog.Log("", "App Auto Update", GlobalSettings.Instance.GlobalUserID + ":" + "Installation Status" + isInstallSuccess.ToString());
                                                return;
                                            }
                                            else
                                            {
                                                await _pageDialogService.DisplayAlertAsync("Download failed", "", "OK");
                                                return;
                                                // if download not completed properly, also  check the size of the files, provided by the server and local storage 
                                            }
                                        }
                                        else
                                        {
                                            DependencyService.Get<ICloseApplication>().CloseApp();
                                            return;
                                        }

                                    }
                                    if (response.plantCode == App.Database.Get_PlantCode() && response.userDivId == App.Database.Get_ShopId() && !string.IsNullOrWhiteSpace(response.functionalAccess) && response.functionalAccess != "No Mobile Access")
                                    {
                                        GlobalSettings.Instance.GlobalUserID = response.userID;
                                        GlobalSettings.Instance.GlobalShiftID = response.shiftID.ToString();
                                        GlobalSettings.Instance.GlobalShiftName = "- " + response.shiftName;
                                        GlobalSettings.Instance.AccessToken = response.token;
                                        GlobalSettings.Instance.GlobalPlantCode = response.plantCode;
                                        GlobalSettings.Instance.UserRoleID = response.userRoleID;
                                        GlobalSettings.Instance.RoleName = response.roleName;
                                        GlobalSettings.Instance.UserDivId = response.userDivId;
                                        GlobalSettings.Instance.UserShopId = response.shop_Id;
                                        GlobalSettings.Instance.DeptName = response.shop_Name;
                                        GlobalSettings.Instance.FunctionalAccess = response.functionalAccess;
                                        GlobalSettings.Instance.SyncDataExpiryDays = response.Sync_Data_Expiry_Days;
                                        GlobalSettings.Instance.GlobalShopName = response.shop_Name;
                                        App.WriteLog.Log("Server Time: " + response.ServerDateTime + "", "", "");
                                        GlobalSettings.Instance.ServerDateTime = response.ServerDateTime;
                                        App.WriteLog.Log("Local Time: " + GlobalSettings.Instance.ServerDateTime + "", "", "");
                                        UserDialogs.Instance.HideLoading();
                                        UserDialogs.Instance.ShowLoading("Fetching Data..");
                                        var isMasterDataSuccess = await Task.Run(async () => await GetMasterData());
                                        if (isMasterDataSuccess)
                                        {
                                            isMappingMasterDataSuccess = await Task.Run(async () => await GetMappingMasterData());
                                            await Task.Run(async () =>
                                            {
                                                await GetSourceImages();
                                            });
                                        }
                                        
                                        UserDialogs.Instance.HideLoading();

                                        

                                        if (isMasterDataSuccess && isMappingMasterDataSuccess)
                                            await NavigationService.NavigateAsync("VDEM.Mobile:///HamburgerMenuPage/NavigationPage/LoginPage/ProcessScanPage");
                                    }
                                    else
                                    {
                                        if (response.plantCode != App.Database.Get_PlantCode())
                                        {
                                            await _pageDialogService.DisplayAlertAsync(StringResource.WrongPlantMsg, StringResource.DeviceNotMappedMsg + response.plantCode, StringResource.OkText);
                                        }
                                        else if(response.userDivId != App.Database.Get_ShopId())
                                        {
                                            await _pageDialogService.DisplayAlertAsync("Wrong Shop", StringResource.DeviceNotMappedMsg +" "+  response.shop_Name, StringResource.OkText);
                                        }
                                        else
                                        {
                                            await _pageDialogService.DisplayAlertAsync("Unauthorized User", "No Mobile Access", StringResource.OkText);
                                        }

                                    }
                                }
                            }
                            else
                            {
                                await _pageDialogService.DisplayAlertAsync(string.Empty, response.returnMessage, StringResource.OkText);
                            }
                        }
                        else
                        {
                            await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.NetworkIssue, StringResource.OkText);
                        }
                    }
                    else
                    {
                        await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.EmptyLoginFields, StringResource.OkText);
                    }
                }

            }
            catch (Exception ex)
            {
                await _pageDialogService.DisplayAlertAsync("Exception", ex.Message, StringResource.OkText);
                App.WriteLog.Log(ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                CanExecute = true;
                UserDialogs.Instance.HideLoading();
            }
        }
        /// <summary>
        /// Gets the master data.
        /// </summary>
        /// <returns></returns>
        private async Task<bool> GetMasterData()
        {
            var stopwatch = Stopwatch.StartNew();
            string query = string.Empty;
            string currentQuery = string.Empty;
            decimal currentPkId = 0;

            try
            {
                var dataCounts = App.Database.GetAllDataCounts();

                int masterDCount = dataCounts.MasterDataCount;

                var req = new GetMasterDataIP
                {
                    source = "Mobile",
                    masterDataCount = masterDCount,
                    plantCode = GlobalSettings.Instance.GlobalPlantCode,
                    deviceId = GlobalSettings.Instance.Device_ID,
                    userId = GlobalSettings.Instance.GlobalUserID,
                    pk_id_Division = App.Database.Get_DivisionID(),
                    isMasterRecordSync = true,



                };

                var resp = await _vDEMServices.PostMasterData(req);
                if (resp != null)
                {
                    if (resp.returnValue >= 0)
                    {
                        var queryList = new List<MasterDataDetails>(resp.masterData);
                        foreach (var cmd in queryList)
                        {
                            if (cmd.schedulePkId == 0 || cmd.schedulePkId == null)
                            {
                                query = "UPDATE TB_M_MASTER_DATA_SYNC_COUNT SET MASTER_DATA_COUNT = " + cmd.pkId;
                                currentPkId = cmd.pkId;
                                currentQuery = cmd.queryString;
                            }

                            App.Database.ExecuteQueries(cmd.queryString, query);
                        }
                    }
                    else
                    {
                        await ShowAlert(resp.returnMessage);
                        App.WriteLog.Log(resp.returnMessage, resp.ToString(), GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
                        IsBusy = false;
                        return false;
                    }
                }
                else
                {
                    await ShowAlert(StringResource.NetworkIssue);
                    IsBusy = false;
                    return false;
                }

                return true;  
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("MasterData: " + ex.Message + " " + currentPkId.ToString() + " " + currentQuery, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
                await ShowAlert(StringResource.FailedToSyncMsg, ex.Message);
                IsBusy = false;
                return false;
            }
            finally
            {
                App.Database.DeleteExpiredCheckItemsAndSpecChecklistMapping();
                App.WriteLog.Log("GetMasterData duration: " + stopwatch.ElapsedMilliseconds + "ms", "Performance", "");
            }
        }
        private async Task<bool> GetMappingMasterData()
        {
            var stopwatch = Stopwatch.StartNew();
            string query = string.Empty;
            string currentQuery = string.Empty;
            decimal currentPkId = 0;

            try
            {
                var dataCounts = App.Database.GetSchedulesForSync(GlobalSettings.Instance.ServerDateTime);

               

                var req = new GetMasterDataIP
                {
                    source = "Mobile",
                    scheduleList = dataCounts,
                   



                };

                var resp = await _vDEMServices.PostMasterData(req);
                if (resp != null)
                {
                    if (resp.returnValue >= 0)
                    {
                        var queryList = new List<MasterDataDetails>(resp.masterData);
                        if (queryList.Count > 50)
                        {
                            App.Database.DropIndexes();
                        }
                        foreach (var cmd in queryList)
                        {
                            if (cmd.schedulePkId > 0)
                            {
                                query = "UPDATE TB_M_SCHEDULE SET MOBILE_SYNCH_STATUS = 'Y', MAPPED_DATA_COUNT = " + cmd.pkId + " WHERE PK_ID = " + cmd.schedulePkId;
                                currentPkId = cmd.pkId;
                                currentQuery = cmd.queryString;
                            }

                            App.Database.ExecuteQueries(cmd.queryString, query);
                        }
                        if (queryList.Count > 50)
                        {
                            App.Database.CreateIndexes();
                        }
                    }
                    else
                    {
                        await ShowAlert(resp.returnMessage);
                        App.WriteLog.Log(resp.returnMessage, resp.ToString(), GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
                        IsBusy = false;
                        return false;
                    }
                }
                else
                {
                    await ShowAlert(StringResource.NetworkIssue);
                    IsBusy = false;
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("MasterData: " + ex.Message + " " + currentPkId.ToString() + " " + currentQuery, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
                await ShowAlert(StringResource.FailedToSyncMsg, ex.Message);
                IsBusy = false;
                return false;
            }
            finally
            {
                App.Database.DeleteExpiredCheckItemsAndSpecChecklistMapping();
                App.WriteLog.Log("GetMasterData duration: " + stopwatch.ElapsedMilliseconds + "ms", "Performance", "");
            }
        }

        private async Task ShowAlert(string title, string message = "")
        {
            try
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await _pageDialogService.DisplayAlertAsync(title, message, StringResource.OkText);
                });

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Exception in Show Alert in Login", ex.Source, ex.Message);


            }

        }
        /// <summary>
        /// Gets the source images.
        /// </summary>
        /// <returns></returns>
        async Task<bool> GetSourceImages()
        {
            string query = string.Empty;
            decimal currentPkId = 0;
            try
            {
                int imageCount = App.Database.Get_ImageCount();
                var req = new GetSourceImagesIP { source = "Mobile", imageCount = imageCount, deviceId = GlobalSettings.Instance.Device_ID, plantCode = GlobalSettings.Instance.GlobalPlantCode, userId = GlobalSettings.Instance.GlobalUserID, pk_id_Division = App.Database.Get_DivisionID() };
                var resp = await _vDEMServices.PostSourceImage(req);
                if (resp != null)
                {
                    if (resp.returnValue >= 0)
                    {
                        var imageList = new List<ImageDetails>(resp.imageLists);
                        foreach (var img in imageList)
                        {
                            string base64Image = img.imageContent;
                            string filePath = img.filePath;

                            filePath = filePath.Substring(1);           /// to remove the extra backslash from front
                            filePath = filePath.Replace("\\", "/");        /// to create a directory

                            int startValue = ExtractName(filePath);
                            string fileName = filePath.Substring(startValue + 1);    /// to extract the image name
                            filePath = filePath.Substring(0, startValue);            /// the actual filepath without the jpg extension

                            byte[] Base64Image = Convert.FromBase64String(base64Image);
                            DependencyService.Get<IAccessFileService>().CreateFile(filePath, Base64Image, fileName);

                            query = "UPDATE TB_M_MASTER_DATA_SYNC_COUNT SET IMAGE_COUNT = " + img.pkId;
                            currentPkId = img.pkId;
                            App.Database.ExecuteQueries(query);
                        }
                        return true;
                    }
                    else
                    {
                        await _pageDialogService.DisplayAlertAsync(string.Empty, resp.returnMessage, StringResource.OkText);
                        return false;
                    }
                }
                else
                {
                    await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.NetworkIssue, StringResource.OkText);
                    return false;
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("ImageMasterData: " + ex.Message + currentPkId + query, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
                await _pageDialogService.DisplayAlertAsync(string.Empty, StringResource.FailedImageSyncMsg + ex.Message, StringResource.OkText);
                UserDialogs.Instance.HideLoading();
                return false;
            }
        }

        /// <summary>
        /// Extracts the name.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <returns></returns>
        private int ExtractName(string filePath)
        {
            int pos = 0, len = filePath.Length, startValue = 0;
            try
            {
                while (pos < len)
                {
                    pos = filePath.IndexOf("/", startValue + 1);
                    if (pos == -1) { break; }
                    startValue = pos;
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log(ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);

            }
            return startValue;
        }

        /// <summary>
        /// Downloads the APK to the local path.
        /// </summary>
        /// <param name="apkurl">URL to download from.</param>
        /// <returns></returns>
        public async Task<bool> DownloadAPKAsync(string apkurl, string apkName, long apkServerSize)
        {
            
            try
            {
                //var httpClientHandler = new HttpClientHandler()
                //{
                //    UseDefaultCredentials = false
                //};

                //HttpClient webClient = new HttpClient(httpClientHandler);
                //byte[] response = await webClient.GetByteArrayAsync(apkurl);

                //if(response.Length != apkServerSize) { return false; }

                //string apkPath = Path.Combine(DependencyService.Get<IAccessFileService>().LocalPath(), apkName);

                //File.WriteAllBytes(apkPath, response);

                //return true;


                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apkurl);

                HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync();
                Stream receiveStream = response.GetResponseStream();

                string apkPath = Path.Combine(DependencyService.Get<IAccessFileService>().LocalPath(), apkName);


                using (Stream file = File.OpenWrite(apkPath))
                {
                    byte[] buffer = new byte[8 * 1024];
                    int len;
                    while ((len = receiveStream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        file.Write(buffer, 0, len);
                    }
                }
                 
                return true;
            }
            catch (Exception ex)
            {
                await ShowAlert("Download Error\n" + ex.Message);
                //DependencyService.Get<IToastMessage>().Show("Download Error\n" + ex.Message);
                return false;
                throw ex;
            }
            //finally
            //{
            //    UserDialogs.Instance.HideLoading();
            //    //ProgressBarVisibility = false;
            //}
        }
        ///<summary>
        ///Delete Expired Schedules Method.
        ///</summary>
        ///<param name="ServerDate">ServerDate will get from global setting</param>
        ///<returns></returns>

        public async void OnShowInfo()
        {
            try
            {
                if (CanExecute)
                {
                    var counter = DependencyService.Get<IAccessFileService>();
                    var data = counter.GetImageCountPerFolder();
                    var folderList = new List<FolderImageCountModel>();

                    foreach (var item in data)
                    {
                        folderList.Add(new FolderImageCountModel
                        {
                            FolderName = item.Key,
                            ImageCount = item.Value
                        });
                    }
                    var popup = new ImageCountPopup(folderList);
                    await PopupNavigation.Instance.PushAsync(popup);
                }
            }
            catch (Exception ex)
            {

            }
        }

        #endregion
    }
}
