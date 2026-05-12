using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using SkiaSharp;
using SkiaSharp.Views.Forms;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using VDEM.Mobile.Database;
using VDEM.Mobile.Models;
using VDEM.Mobile.CustomRenderers;


namespace VDEM.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SurfacePage : PopupPage
    {
        #region Properties
        public Action<bool, byte[]> CallBack { get; set; }
        private SKImage snapImage;
        public SKImage SnapImage
        {
            get { return snapImage; }
            set { snapImage = value; }
        }
        private List<SKPoint> clickedPoint = new List<SKPoint>();
        public List<SKPoint> ClickedPoint
        {
            get { return clickedPoint; }
            set { clickedPoint = value; }
        }
        SKPaint paint = new SKPaint
        {
            Style = SKPaintStyle.Stroke,
            Color = SKColors.DarkRed,
            StrokeWidth = 50,
            StrokeCap = SKStrokeCap.Round,
            StrokeJoin = SKStrokeJoin.Round,

        };
        SKImage pic { get; set; }

        private List<string> list;
        private List<Tuple<decimal, string>> DefectList { get; set; }
        private List<Zone> ZoneList { get; set; }
        private SKPoint currentLocation;
        public SKPoint CurrentLocation
        {
            get { return currentLocation; }
            set { currentLocation = value; }
        }
        public List<Tuple<decimal, decimal>> MarkedDefects { get; set; }
        public List<Tuple<decimal, string>> AbnormalConditions { get; set; }
        public CheckItemModel CurrentCheckItem { get; set; }
        public Image TestImg { get; set; }
        #endregion
        public SurfacePage(CheckItemModel checkItem, Action<bool, byte[]> callback)
        {
            InitializeComponent();
            CallBack = callback;
            CurrentCheckItem = checkItem;
            list = new List<string>();
            DefectList = new List<Tuple<decimal, string>>();
            AbnormalConditions = new List<Tuple<decimal, string>>();
            var abnormalConditions = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>(App.Database.GetAbnormalConditions(checkItem.CheckItemId).ToList());
            abnormalConditions.ForEach(x => { var s = App.Database.GetAbnormalCon_Names(x.PK_ID_ABNORMAL_CONDITION).ToUpper(); if (s is object) { AbnormalConditions.Add(new Tuple<decimal, string>(x.PK_ID_ABNORMAL_CONDITION, s)); } });
            AbnormalConditions.ForEach(x => list.Add(x.Item2));
            MarkedDefects = new List<Tuple<decimal, decimal>>();
            ZoneList = new List<Zone>(checkItem.ZonesList.OrderBy(x => x.ROW_SEQUENCE));
            undoIcon.IsVisible = false;
            //checkItemImg.Source = checkItem.CheckItemImage;

        }
        #region Methods
        private void SKCanvasView_PaintSurface(object sender, SkiaSharp.Views.Forms.SKPaintSurfaceEventArgs e)
        {
            try
            {
                SKImageInfo info = e.Info;
                using (SKCanvas canvas = e.Surface.Canvas)
                {
                    canvas.Clear();
                    var image = SKImage.FromEncodedData(CurrentCheckItem.ImageasByte);
                    var point = new SKPoint(0, 0);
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
                    foreach (var p in ClickedPoint)
                    {
                        canvas.DrawPoint(p, paint);
                    }
                    undoIcon.IsVisible = ClickedPoint.Count > 0;
                    if (SnapImage is object) SnapImage.Dispose();
                    SnapImage = e.Surface.Snapshot();
                }
            }
            catch (Exception ex)
            {
                App.WriteLog.Log(ex.Message, ex.Source, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode);
            }
        }

        private void SKCanvasView_Touch(object sender, SkiaSharp.Views.Forms.SKTouchEventArgs e)
        {
            switch (e.ActionType)
            {
                case SKTouchAction.Pressed:

                    CurrentLocation = e.Location;
                    Picker p = new Picker();
                    p.Unfocused += P_Unfocused;
                    p.SelectedIndexChanged += P_SelectedIndexChanged;
                    p.ItemsSource = list;
                    p.IsVisible = false;
                    stackLayout.Children.Add(p);
                    p.Focus();

                    break;
            }

            e.Handled = true;
        }

        private void P_Unfocused(object sender, FocusEventArgs e)
        {
            Picker p = sender as Picker;
            if (p.SelectedItem != null)
            {
                FindLocation(CurrentLocation.X, CurrentLocation.Y, p.SelectedItem as string);
                ClickedPoint.Add(CurrentLocation);
                canvasView.InvalidateSurface();
            }
            stackLayout.Children.Remove(p);
        }

        private void P_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Picker p = sender as Picker;
            //DefectList.Add(p.SelectedItem as string);

        }
        private void FindLocation(float canvasX, float canvasY, string AbnormalCondition)
        {
            var canX = canvasX / 3;
            var canY = canvasY / 3;
            var ab_Id = AbnormalConditions.Where(x => x.Item2.ToUpper().Equals(AbnormalCondition as string)).Select(x => x.Item1).FirstOrDefault();
            if ((canX >= 0) && canY <= 100) //First row
            {
                //if (canX <= 100)
                //    Console.WriteLine("Defect in row 1*1");
                //else if (canX <= 200)
                //    Console.WriteLine("Defect in row 1*2");
                //else
                //    Console.WriteLine("Defect in row 1*3");
                if (ZoneList.Count == 3)
                {
                    var ob = new Tuple<decimal, decimal>(ZoneList[0].ZoneId, ab_Id);
                    MarkedDefects.Add(ob);
                    Console.WriteLine("Defect in " + ZoneList[0].ZoneId);
                }

            }
            else if (canX >= 0 && canY <= 200) //Second row
            {
                //if (canX <= 100)
                //    Console.WriteLine("Defect in row 2*1");
                //else if (canX <= 200)
                //    Console.WriteLine("Defect in row 2*2");
                //else
                //    Console.WriteLine("Defect in row 2*3");
                if (ZoneList.Count == 3)
                {
                    var ob = new Tuple<decimal, decimal>(ZoneList[1].ZoneId, ab_Id);
                    MarkedDefects.Add(ob);
                    Console.WriteLine("Defect in " + ZoneList[1].ZoneId);
                }
            }
            else if (canX >= 0 && canY <= 300) // Third row
            {
                //if (canX <= 100)
                //    Console.WriteLine("Defect in row 3*1");
                //else if (canX <= 200)
                //    Console.WriteLine("Defect in row 3*2");
                //else
                //    Console.WriteLine("Defect in row 3*3");
                if (ZoneList.Count == 3)
                {
                    var ob = new Tuple<decimal, decimal>(ZoneList[2].ZoneId, ab_Id);
                    MarkedDefects.Add(ob);
                    Console.WriteLine("Defect in " + ZoneList[2].ZoneId);
                }

            }
        }

        private void undoIcon_Clicked(object sender, EventArgs e)
        {
            if (ClickedPoint.Count > 0)
            {
                ClickedPoint.RemoveAt(ClickedPoint.Count - 1);
                canvasView.InvalidateSurface();
                MarkedDefects.Remove(MarkedDefects[MarkedDefects.Count - 1]);
            }

        }

        private async void closeIcon_Clicked(object sender, EventArgs e)
        {
            await PopupNavigation.Instance.PopAsync();
        }

        private async void tickIcon_Clicked(object sender, EventArgs e)
        {
            //Save defects and image
            //Updated Image - SnapImage
            try
            {
                var data = SKBitmap.FromImage(SnapImage);
                var st = SnapImage.Encode(SKEncodedImageFormat.Jpeg, 100);
                byte[] resizedImage = await DependencyService.Get<IImageResizer>().ResizeImage(st.ToArray(), 180, 180);

                foreach (var d in MarkedDefects)
                {
                    var areaDefect = new General_AssemblyModel
                    {
                        areaId = CurrentCheckItem.areaId,
                        Ab_con_Id = d.Item2,
                        DefectPriority = Convert.ToInt32(CurrentCheckItem.PriorityId),
                        //Zone_Id = d.Key
                        //Defect_Image = resizedImage
                    };
                    // App.Database.SaveAreaInspec(areaDefect);
                }
                await PopupNavigation.Instance.PopAsync();
                //TestImg = new Image();
                //TestImg.Source = ImageSource.FromStream(() => new MemoryStream(resizedImage.ToArray()));
                //FileImageSource objFileImageSource = (FileImageSource)TestImg.Source;
                CallBack.Invoke(true, resizedImage);

            }
            catch (Exception ex)
            {

            }
        }
        #endregion
    }
}