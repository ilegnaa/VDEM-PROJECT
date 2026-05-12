using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using SkiaSharp;
using SkiaSharp.Views.Forms;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Shapes;
using VDEM.Mobile.Models;
using VDEM.Mobile.Database;
using VDEM.Mobile.Views.Popup;
using static VDEM.Mobile.CustomRenderers.CustomImage;
using VDEM.Mobile.CustomRenderers;
using Prism.Navigation;
using Xamarin.Forms.Internals;
using static Android.Telecom.Call;
using VDEM.Lib.Database;

namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CriticalCheckItemSurface : PopupPage
    {
        public Action<bool, CriticalCheckitemModel, List<General_AssemblyModel>> CallBack { get; set; }
        List<Ellipse> Ellipses = new List<Ellipse>();
        private List<string> list;
        private List<Zone1> ZoneList { get; set; }
        public List<Tuple<decimal, decimal>> MarkedDefects { get; set; }
        public List<Tuple<decimal, string>> AbnormalConditions { get; set; }

        public CriticalCheckitemModel CurrentCheckItem { get; set; }
        private List<CheckItemDefectModel1> DefectList { get; set; }
        private Ellipse currentLocation = new Ellipse();
        public Ellipse CurrentLocation
        {
            get { return currentLocation; }
            set { currentLocation = value; }
        }
        private decimal _problemSourceId;
        public decimal problemSourceId
        {
            get { return _problemSourceId; }
            set { _problemSourceId = value; }
        }
        private List<SKPoint> clickedPoint = new List<SKPoint>();
        public List<SKPoint> ClickedPoint
        {
            get { return clickedPoint; }
            set { clickedPoint = value; }
        }
        private SKImage snapImage;
        public SKImage SnapImage
        {
            get { return snapImage; }
            set { snapImage = value; }
        }

        private byte[] originalSnapImage;
        public byte[] OriginalSnapImage
        {
            get { return originalSnapImage; }
            set { originalSnapImage = value; }
        }
        SKPaint paint = new SKPaint
        {
            Style = SKPaintStyle.Stroke,
            Color = SKColors.Red,
            StrokeWidth = 15,
            StrokeCap = SKStrokeCap.Square,
            StrokeJoin = SKStrokeJoin.Miter,

        };
        public List<General_AssemblyModel> AreaDefectList { get; set; }

        public List<General_AssemblyModel> FullAbnormalConditions { get; set; } = new List<General_AssemblyModel>();

        public CriticalCheckItemSurface(CriticalCheckitemModel checkItem, Action<bool, CriticalCheckitemModel, List<General_AssemblyModel>> callback)
        {
            InitializeComponent();
            CallBack = callback;
            CurrentCheckItem = checkItem;
            list = new List<string>();
            myImage.Source = CurrentCheckItem.CheckItemOriginalImage;
            ZoneList = new List<Zone1>(checkItem.ZonesList.OrderBy(x => x.ZoneSeq));
            OriginalSnapImage = CurrentCheckItem.ImageasByte;
            AbnormalConditions = new List<Tuple<decimal, string>>();
            problemSourceId = checkItem.PK_ID_PROBLEM_SOURCE;
           
        
            
                var criticalCheckItems = App.Database.GetAbnormalCondition(checkItem.PK_ID_CHECKITEM, problemSourceId);
                    var criticalCheckItemIds = criticalCheckItems.Select(item => item.PK_ID_ABNORMAL_CONDITION);
                    var abnormalConditions = App.Database.GetAbnormalConditionTolerance(checkItem.PK_ID_CHECKITEM,criticalCheckItemIds);

            
          
            abnormalConditions.ForEach(x =>
            {
                var s = App.Database.GetAbnormalCon_Names(x.PK_ID_ABNORMAL_CONDITION).ToUpper();
                if (s is object)
                {
                    AbnormalConditions.Add(new Tuple<decimal, string>(x.PK_ID, s));
                    FullAbnormalConditions.Add(new General_AssemblyModel
                    {
                        Ab_Con_Name = s,
                        Ab_con_Id = x.PK_ID,
                    });
                }

                //var a = new General_AssemblyModel() { Ab_Con_Name = s};
                //FullAbnormalConditions.Add(new General_AssemblyModel(a));
            });
            AbnormalConditions.ForEach(x => list.Add(x.Item2));
            if (checkItem.DefectDetails != null)
            {
                DefectList = new List<CheckItemDefectModel1>();
                foreach (var i in checkItem.DefectDetails)
                {
                    CreateEllipse(i.DefectPosition, i.AbnormalCondition);
                    //abslayout.Children.Add(i.DefectPosition);
                }
            }
            else
                DefectList = new List<CheckItemDefectModel1>();

            MarkedDefects = new List<Tuple<decimal, decimal>>();
            var tapGesture = new TapGestureRecognizer();
            //tapGesture.Tapped += OnImageTapped;
            myImage.GestureRecognizers.Add(tapGesture);
            for (int i = 0; i < ZoneList.Count; i++)
            {
                //var boxView = new BoxView { Margin = 0, BackgroundColor = Color.Black };
                var frame = new Frame { HeightRequest = ZoneList[i].ZoneRatio, Margin = 0, Padding = 2, BackgroundColor = Color.Transparent, BorderColor = Color.Black, VerticalOptions = LayoutOptions.Start };
                frame.SetValue(Grid.RowProperty, i);
                var label = new Label { Margin = 4, Text = ZoneList[i].ZoneName, Opacity = 70, FontSize = 12, TextColor = Color.Black, HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Start };
                label.SetValue(Grid.RowProperty, i);
                //frame.RaiseChild(label);
                GridLines.RowDefinitions.Add(new RowDefinition { Height = ZoneList[i].ZoneRatio });
                //GridLines.SetValue(Grid.RowDefinitionsProperty, ZoneList[i].ZoneRatio);
                GridLines.Children.Add(frame);
                GridLines.Children.Add(label);
            }
            checkItemNameLabel.Text = checkItem.CHECKITEM_NAME;
        }



        private async void TapGesture_Tapped(object sender, EventArgs e)
        {
            var ell = sender as Ellipse;

            foreach (var i in DefectList)
            {
                if (i.DefectPosition.Id.Equals(ell.Id))
                {
                    var page = new AbnormalConditionPopup(FullAbnormalConditions, (x, y) =>
                    {
                        if (x)
                        {
                            CurrentLocation = i.DefectPosition;
                            abslayout.Children.Remove(i.DefectPosition);
                            DefectList.Remove(i);
                            var selectedItem = y as string;

                            if (!y.Equals(string.Empty)) CreateEllipse(i.DefectPosition, selectedItem);
                            else
                            {

                            }

                        }
                    }, i.AbnormalCondition);
                    await PopupNavigation.Instance.PushAsync(page);

                }
            }

        }

        async void CreateEllipse(Ellipse ellipse, string abnormalCondition)
        {
            Ellipse newPoint = new Ellipse();
            newPoint.WidthRequest = 18;
            newPoint.HeightRequest = 18;
            newPoint.BackgroundColor = Color.Red;
            newPoint.HorizontalOptions = LayoutOptions.Start;
            newPoint.VerticalOptions = LayoutOptions.Start;
            newPoint.TranslationX = (ellipse.TranslationX);
            newPoint.TranslationY = (ellipse.TranslationY);
            //Ellipses.Add(newPoint);

            var dragGesture = new PanGestureRecognizer();
            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += TapGesture_Tapped;
            dragGesture.PanUpdated += OnPointDragged;
            newPoint.GestureRecognizers.Add(dragGesture);
            newPoint.GestureRecognizers.Add(tapGesture);

            abslayout.Children.Add(newPoint);
            DefectList.Add(new CheckItemDefectModel1
            {
                DefectId = DefectList.Count == 0 ? 1 : DefectList.Count + 1,
                AbnormalCondition = abnormalCondition,
                Ab_Cond_Id = FullAbnormalConditions.Where(x => x.Ab_Con_Name.ToUpper().Equals(abnormalCondition.ToUpper())).Select(x => x.Ab_con_Id).FirstOrDefault(),
                DefectPosition = newPoint,
                DefectZone = FindLocation(newPoint.TranslationX, newPoint.TranslationY),
                DefectImage = await SKCanvasView_PaintSurface(newPoint)
            });

        }

        void OnPointDragged(object sender, PanUpdatedEventArgs e)
        {
            var point = (Ellipse)sender;

            switch (e.StatusType)
            {
                case GestureStatus.Started:
                    // Set the translation of the point to zero
                    foreach (var i in DefectList)
                    {
                        if (i.DefectPosition.Equals(point))
                        {
                            i.DefectPosition.TranslationX = 0;
                            i.DefectPosition.TranslationY = 0;
                        }
                    }
                    break;
                case GestureStatus.Running:

                    // Update the position of the point based on the delta of the gesture
                    foreach (var i in DefectList)
                    {
                        if (i.DefectPosition.Equals(point))
                        {
                            i.DefectPosition.TranslationX += e.TotalX;
                            i.DefectPosition.TranslationY += e.TotalY;
                            i.DefectZone = FindLocation(i.DefectPosition.TranslationX, i.DefectPosition.TranslationY);
                            abslayout.RaiseChild(i.DefectPosition);
                        }
                    }
                    break;


            }
        }
        async void myImage_TapEvent(object sender, PointEventArgs e)
        {
            //To get Abnormal Condition
            //Picker p = new Picker();
            var point = new SKPoint();
            point.X = e.X;
            point.Y = e.Y;
            //CurrentLocation = point;
            //p.Unfocused += P_Unfocused;
            //p.SelectedIndexChanged += P_SelectedIndexChanged;
            //p.ItemsSource = list;
            //p.IsVisible = false;
            //stackLayout.Children.Add(p);
            //p.Focus();
            var density = Xamarin.Essentials.DeviceDisplay.MainDisplayInfo.Density;
            var newEllipse = new Ellipse();
            double adjustedX = e.X / density;
            double adjustedY = e.Y / density;
            newEllipse.TranslationX = adjustedX - 9;
            newEllipse.TranslationY = adjustedY - 9;

            var page = new AbnormalConditionPopup(FullAbnormalConditions, (x, y) => {
                if (x)
                {
                    var selectedItem = y as string;
                    CreateEllipse(newEllipse, selectedItem);
                }
            });
            await PopupNavigation.Instance.PushAsync(page);

        }
        private void P_Unfocused(object sender, FocusEventArgs e)
        {
            Picker p = sender as Picker;
            if (p.SelectedItem != null)
            {
                //AddDefect(p.SelectedItem as string);
            }
            stackLayout.Children.Remove(p);
        }
        private Zone1 FindLocation(double canvasX, double canvasY)
        {
            if (ZoneList.Count <= 0)
                return null;
            var canX = canvasX + 10;
            var canY = canvasY + 10;
            var ZoneHeight = 0;

            for (int i = 0; i < ZoneList.Count; i++)
            {
                ZoneHeight += ZoneList[i].ZoneRatio;
                if ((canX >= 0) && (canY <= ZoneHeight))
                {
                    return ZoneList[i];
                }
            }
            return null;
        }

        private void P_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public async void AddDefect(string abnormalCondition, Ellipse ell)
        {
            Ellipse newPoint = new Ellipse();
            newPoint.WidthRequest = 20;
            newPoint.HeightRequest = 20;
            newPoint.BackgroundColor = Color.Black;
            newPoint.HorizontalOptions = LayoutOptions.Start;
            newPoint.VerticalOptions = LayoutOptions.Start;
            newPoint.TranslationX = (ell.TranslationX);
            newPoint.TranslationY = (ell.TranslationY);
            //Ellipses.Add(newPoint);

            var dragGesture = new PanGestureRecognizer();
            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += TapGesture_Tapped;
            dragGesture.PanUpdated += OnPointDragged;
            newPoint.GestureRecognizers.Add(dragGesture);
            newPoint.GestureRecognizers.Add(tapGesture);

            abslayout.Children.Add(newPoint);
            DefectList.Add(new CheckItemDefectModel1
            {
                AbnormalCondition = abnormalCondition,
                DefectPosition = newPoint,
                DefectZone = FindLocation(newPoint.TranslationX, newPoint.TranslationY),
                DefectImage = await SKCanvasView_PaintSurface(newPoint)
            });

        }

        private async void closeIcon_Clicked(object sender, EventArgs e)
        {
            await PopupNavigation.Instance.PopAsync();
        }

        private async void tickIcon_Clicked(object sender, EventArgs e)
        {
            //Save defects and image
            //Updated Image - SnapImage
            var list = DefectList;
            try
            {
                //var data = SKBitmap.FromImage(SnapImage);
                //var st = SnapImage.Encode(SKEncodedImageFormat.Jpeg, 100);
                byte[] resizedImage = DependencyService.Get<IImageResizer>().MakeViewShot(abslayout);
                //CurrentCheckItem.ImageasByte = resizedImage;
                CurrentCheckItem.CheckItemImage = ImageSource.FromStream(() => new MemoryStream(resizedImage.ToArray()));
                CurrentCheckItem.DefectDetails = new List<CheckItemDefectModel1>(DefectList);
                CurrentCheckItem.MarkedImageasByte = resizedImage;
                AreaDefectList = new List<General_AssemblyModel>();
                foreach (var d in DefectList)
                {
                    var areaDefect = new General_AssemblyModel
                    {
                        areaId = CurrentCheckItem.PK_ID_AREA,
                        Ab_con_Id = AbnormalConditions.Where(x => x.Item2.ToUpper().Equals(d.AbnormalCondition as string)).Select(x => x.Item1).FirstOrDefault(),
                        DefectPriority = Convert.ToInt32(CurrentCheckItem.PRIORITY_ID),
                        ZoneID = d.DefectZone?.ZoneId ?? 0,
                        CheckItemWholeDefect = resizedImage
                        //Zone_Id = d.DefectZone.ZoneId
                        //Defect_Image = resizedImage
                    };
                    AreaDefectList.Add(areaDefect);
                    // App.Database.SaveAreaInspec(areaDefect);
                }
                //NavigationParameters np = new NavigationParameters();
                //np.Add("AreaDefectList", AreaDefectList);
                await PopupNavigation.Instance.PopAsync();
                //TestImg = new Image();
                //TestImg.Source = ImageSource.FromStream(() => new MemoryStream(resizedImage.ToArray()));
                //FileImageSource objFileImageSource = (FileImageSource)TestImg.Source;
                CallBack.Invoke(true, CurrentCheckItem, AreaDefectList);

            }
            catch (Exception ex)
            {

            }
        }

        private void undoIcon_Clicked(object sender, EventArgs e)
        {
            if (ClickedPoint.Count > 0)
            {
                ClickedPoint.RemoveAt(ClickedPoint.Count - 1);
                //canvasView.InvalidateSurface();
                MarkedDefects.Remove(MarkedDefects[MarkedDefects.Count - 1]);
            }

        }

        private async Task<byte[]> SKCanvasView_PaintSurface(Ellipse newPoint)
        {
            try
            {
                var info = new SKImageInfo(304, 304);
                var surface = SKSurface.Create(info);
                using (SKCanvas canvas = surface.Canvas)
                {
                    canvas.Clear();
                    var image = SKImage.FromEncodedData(OriginalSnapImage);
                    var point = new SKPoint((float)(newPoint.TranslationX + 10), (float)(newPoint.TranslationY + 10));
                    var bitmap = SKBitmap.FromImage(image);
                    //if (CapturedImage != null && IsFirst)
                    //{
                    //    //
                    //    IsFirst = false;
                    var resized = bitmap.Resize(info, SKFilterQuality.None);
                    //    CapturedImage = resized;

                    //}
                    canvas.DrawBitmap(resized, 0, 0);
                    //canvas.DrawImage(image, point, paint);

                    canvas.DrawPoint(point, paint);
                    using (var snapImage = surface.Snapshot())
                    {
                        var snapData = snapImage.Encode(SKEncodedImageFormat.Jpeg, 100);
                        //byte[] resizedImage = await DependencyService.Get<IImageResizer>().ResizeImage(snapData.ToArray(), 300, 300);
                        //myImage.Source = ImageSource.FromStream(() => new MemoryStream(snapData.ToArray()));
                        return snapData.ToArray();
                    }

                    //using (var data = snapImage.Encode(SKEncodedImageFormat.Png, 80))
                    //using (var stream = File.OpenWrite(System.IO.Path.Combine(FolderPath, "1.png")))
                    //{
                    //    // save the data to a stream
                    //    data.SaveTo(stream);
                    //}

                    //var data = SKBitmap.FromImage(SnapImage);

                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log(ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
                return null;
            }
        }
    }

}