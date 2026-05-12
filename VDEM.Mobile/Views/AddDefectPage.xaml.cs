using Prism.Navigation;
using Prism.Services;
using SkiaSharp;
using SkiaSharp.Views.Forms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TouchTracking;
using VDEM.Mobile.CustomRenderers;
using VDEM.Mobile.ViewModels;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AddDefectPage : ContentPage
    {
        #region Properties
        Dictionary<long, SKPath> inProgressPaths = new Dictionary<long, SKPath>();
        List<SKPath> completedPaths = new List<SKPath>();
        private SKBitmap _capturedImage;
        public SKBitmap CapturedImage
        {
            get { return _capturedImage; }
            set { _capturedImage = value; }
        }
        private SKImage snapImage;
        public SKImage SnapImage
        {
            get { return snapImage; }
            set { snapImage = value; }
        }
        public Stream CapturedStream { get; set; }
        SKPaint paint = new SKPaint
        {
            Style = SKPaintStyle.Stroke,
            Color = SKColors.Red,
            StrokeWidth = 10,
            StrokeCap = SKStrokeCap.Round,
            StrokeJoin = SKStrokeJoin.Round
        };
        private bool _isFirst;
        public bool IsFirst
        {
            get { return _isFirst; }
            set { _isFirst = value; }
        }
        private bool _isFirstClick;
        public bool IsFirstClick
        {
            get { return _isFirstClick; }
            set { _isFirstClick = value; }
        }
        private bool _isBusy;
        public bool IsBusy
        {
            get { return _isBusy; }
            set { _isBusy = value; }
        }
        public INavigationService _navigationService { get; set; }
        #endregion        
        /// <summary>
        /// Initializes a new instance of the <see cref="AddDefectPage"/> class.
        /// </summary>
        /// <param name="navigationService">The navigation service.</param>
        public AddDefectPage(INavigationService navigationService)
        {
            try
            {
                InitializeComponent();
                _navigationService = navigationService;
                canvasView.IsVisible = false;
                OkButton.IsEnabled = false;
                IsFirst = true;
                IsBusy = false;
                //clickAgainButton.IsEnabled = false;
                clickAgainButton.Text = "Click";
                //canvasView.Rotation = 90;
                //camStack.IsVisible = true;

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Add Defect: Constructor " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }


        }
        #region Methods        
        /// <summary>
        /// Handles the Clicked event of the ClickAgainButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private async void ClickAgainButton_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (clickAgainButton.Text == "Click")
                {
                    ImageButton_Clicked();
                    clickAgainButton.Text = "Click Again";
                    camView.FlashMode = Xamarin.CommunityToolkit.UI.Views.CameraFlashMode.Off;
                    await Task.Delay(1200);
                    IsFirstClick = true;
                    camView.Shutter();

                }
                else
                {
                    FileImageSource imgSource = (FileImageSource)FlashButton.Source;
                    if (imgSource.File.Equals("Flash_On.png"))
                    {
                        camView.FlashMode = Xamarin.CommunityToolkit.UI.Views.CameraFlashMode.Torch;
                    }
                    clickAgainButton.Text = "Click";
                    canvasView.IsVisible = false;
                    camStack.IsVisible = true;
                    OkButton.IsEnabled = false;
                    completedPaths.Clear();
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Add Defect: ClickAgainButton_Clicked " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }


        }
        /// <summary>
        /// Handles the PaintSurface event of the SKCanvasView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SkiaSharp.Views.Forms.SKPaintSurfaceEventArgs"/> instance containing the event data.</param>
        private void SKCanvasView_PaintSurface(object sender, SkiaSharp.Views.Forms.SKPaintSurfaceEventArgs e)
        {
            try
            {
                SKImageInfo info = e.Info;
                using (SKCanvas canvas = e.Surface.Canvas)
                {
                    canvas.Clear();
                    SKBitmap resized = CapturedImage;
                    if (CapturedImage != null && IsFirst)
                    {
                        //canvas.DrawBitmap(CapturedImage, 0, 0);
                        IsFirst = false;
                        resized = CapturedImage.Resize(info, SKFilterQuality.None);
                        CapturedImage = resized;

                    }
                    canvas.DrawBitmap(resized, 0, 0);
                    foreach (SKPath path in completedPaths)
                    {
                        canvas.DrawPath(path, paint);

                    }

                    foreach (SKPath path in inProgressPaths.Values)
                    {
                        canvas.DrawPath(path, paint);

                    }
                    if (SnapImage is object) SnapImage.Dispose();
                    SnapImage = e.Surface.Snapshot();
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Add Defect: SKCanvasView_PaintSurface " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }

        }
        /// <summary>
        /// Handles the TouchAction event of the TouchEffect control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="args">The <see cref="TouchTracking.TouchActionEventArgs"/> instance containing the event data.</param>
        private void TouchEffect_TouchAction(object sender, TouchTracking.TouchActionEventArgs args)
        {
            try
            {
                switch (args.Type)
                {
                    case TouchActionType.Pressed:
                        if (!inProgressPaths.ContainsKey(args.Id))
                        {
                            SKPath path = new SKPath();
                            path.MoveTo(ConvertToPixel(args.Location));
                            inProgressPaths.Add(args.Id, path);
                            canvasView.InvalidateSurface();
                        }
                        break;

                    case TouchActionType.Moved:
                        if (inProgressPaths.ContainsKey(args.Id))
                        {
                            SKPath path = inProgressPaths[args.Id];
                            path.LineTo(ConvertToPixel(args.Location));
                            canvasView.InvalidateSurface();
                        }
                        break;

                    case TouchActionType.Released:
                        if (inProgressPaths.ContainsKey(args.Id))
                        {
                            completedPaths.Add(inProgressPaths[args.Id]);
                            inProgressPaths.Remove(args.Id);
                            canvasView.InvalidateSurface();
                        }
                        break;

                    case TouchActionType.Cancelled:
                        if (inProgressPaths.ContainsKey(args.Id))
                        {
                            inProgressPaths.Remove(args.Id);
                            canvasView.InvalidateSurface();
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Add Defect: TouchEffect_TouchAction " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        /// <summary>
        /// Converts to pixel.
        /// </summary>
        /// <param name="pt">The pt.</param>
        /// <returns></returns>
        SKPoint ConvertToPixel(TouchTracking.TouchTrackingPoint pt)
        {
            return new SKPoint((float)(canvasView.CanvasSize.Width * pt.X / canvasView.Width),
                               (float)(canvasView.CanvasSize.Height * pt.Y / canvasView.Height));
        }
        /// <summary>
        /// Saves the canvas.
        /// </summary>
        public async Task SaveCanvas()
        {
            try
            {
                var data = SKBitmap.FromImage(SnapImage);
                var st = SnapImage.Encode(SKEncodedImageFormat.Jpeg, 100);
                byte[] resizedImage = await DependencyService.Get<IImageResizer>().ResizeImage(st.ToArray(), 180, 180);
                GlobalSettings.Instance.CapturedByteStream = resizedImage;
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Add Defect: SaveCanvas " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }
        /// <summary>
        /// Handles the Clicked event of the Button control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private async void Button_Clicked(object sender, EventArgs e)
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                await SaveCanvas();
                if(GlobalSettings.Instance.FunctionalAccess == "Henkaten Management" || GlobalSettings.Instance.IsHenkatenManagement)
                {
                    GlobalSettings.Instance.IsHenkatenManagement = true;
                    var np = new NavigationParameters();
                    np.Add("SelectionCriteria", "");
                    await _navigationService.NavigateAsync("HenkatenSelectionCriteriaPage", np);
                }
                else
                {
                    await _navigationService.NavigateAsync("CaptureDefectPage");
                }
                
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Add Defect: Button_Clicked " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
            finally
            {
                IsBusy = false;
            }
        }
        /// <summary>
        /// Handles the MediaCaptured event of the camView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="Xamarin.CommunityToolkit.UI.Views.MediaCapturedEventArgs"/> instance containing the event data.</param>
        private void camView_MediaCaptured(object sender, Xamarin.CommunityToolkit.UI.Views.MediaCapturedEventArgs e)
        {
            try
            {
                //byte[] rotatedImage = DependencyService.Get<IImageResizer>().RotateImage(e.ImageData);
                if (!IsFirstClick)
                {
                    CapturedImage = BitmapExtensions.Rotate90(SKBitmap.Decode(e.ImageData));
                    canvasView.IsVisible = true;
                }
                else
                {
                    IsFirstClick = false;
                }

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Add Defect: camView_MediaCaptured " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }

        }
        static class BitmapExtensions
        {
            public static SKBitmap Rotate90(SKBitmap original)
            {
                SKBitmap rotated = new SKBitmap(original.Height, original.Width);

                using (var surface = new SKCanvas(rotated))
                {
                    surface.Translate(rotated.Width, 0);
                    surface.RotateDegrees(90);
                    surface.DrawBitmap(original, 0, 0);
                }

                return rotated;

            }

        }
        /// <summary>
        /// Handles the Clicked event of the ImageButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void ImageButton_Clicked()
        {
            try
            {
                camView.Shutter();
                camStack.IsVisible = false;
                OkButton.IsEnabled = true;
                IsFirst = true;
                //clickAgainButton.IsEnabled = true;

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Add Defect: ImageButton_Clicked " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }

        }
        protected override bool OnBackButtonPressed()
        {

            GlobalSettings.Instance.IsSingleDefectAddition = false;
            //GlobalSettings.Instance.IsHenkatenManagement = false;
            return base.OnBackButtonPressed();
        }
        #endregion

        private void canvasView_Touch(object sender, SKTouchEventArgs e)
        {
            try
            {
                switch (e.ActionType)
                {
                    case SKTouchAction.Pressed:
                        // start of a stroke
                        var p = new SKPath();
                        p.MoveTo(e.Location);
                        inProgressPaths[e.Id] = p;
                        break;
                    case SKTouchAction.Moved:
                        // the stroke, while pressed
                        if (e.InContact && inProgressPaths.TryGetValue(e.Id, out var moving))
                            moving.LineTo(e.Location);
                        break;
                    case SKTouchAction.Released:
                        // end of a stroke
                        if (inProgressPaths.TryGetValue(e.Id, out var releasing))
                            completedPaths.Add(releasing);
                        inProgressPaths.Remove(e.Id);
                        break;
                    case SKTouchAction.Cancelled:
                        // we don't want that stroke
                        inProgressPaths.Remove(e.Id);
                        break;
                }

                // update the UI
                if (e.InContact)
                    ((SKCanvasView)sender).InvalidateSurface();

                // we have handled these events
                e.Handled = true;

            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Add Defect: canvasView_Touch " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }

        }

        private void FlashButton_Clicked(object sender, EventArgs e)
        {
            try
            {
                FileImageSource imgSource = (FileImageSource)FlashButton.Source;
                if (imgSource.File.Equals("Flash_off.png"))
                {
                    FlashButton.Source = "Flash_On.png";
                    camView.FlashMode = Xamarin.CommunityToolkit.UI.Views.CameraFlashMode.Torch;
                }
                else
                {
                    FlashButton.Source = "Flash_off.png";
                    camView.FlashMode = Xamarin.CommunityToolkit.UI.Views.CameraFlashMode.Off;
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log("Add Defect: FlashButton_Clicked " + ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

    }

}