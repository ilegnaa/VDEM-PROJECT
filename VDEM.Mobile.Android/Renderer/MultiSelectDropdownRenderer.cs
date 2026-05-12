using Android.App;
using Android.Content;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Linq;
using Xamarin.Forms.Platform.Android;
using VDEM.Mobile.CustomRenderers;
using VDEM.Mobile.Droid.Renderer;
using Xamarin.Forms;

[assembly: ExportRenderer(typeof(MultiSelectDropDown), typeof(MultiSelectDropdownRenderer))]
namespace VDEM.Mobile.Droid.Renderer
{
    public class MultiSelectDropdownRenderer : ViewRenderer<MultiSelectDropDown, TextView>
    {
        TextView displayTextView;

        public MultiSelectDropdownRenderer(Context context) : base(context)
        {
        }

        protected override void OnElementChanged(ElementChangedEventArgs<MultiSelectDropDown> e)
        {
            base.OnElementChanged(e);
            if (Control == null)
            {
                displayTextView = new TextView(Context)
                {
                    Text = "Select Items",
                    TextSize = 16,
                    Gravity = Android.Views.GravityFlags.CenterVertical
                };

                displayTextView.SetPadding(16, 16, 16, 16);
                displayTextView.SetTextColor(Android.Graphics.Color.Black);
                displayTextView.Click += ShowMultiSelectDialog;
                SetNativeControl(displayTextView);
            }

            if (e.NewElement != null)
            {
                UpdateFrameSizeBasedOnText();

                UpdateDisplayText();
            }
        }

        //private void ShowMultiSelectDialog(object sender, EventArgs e)
        //{
        //    var view = Element;
        //    if (view?.ItemsSource == null)
        //        return;

        //    var items = view.ItemsSource.ToArray();
        //    var selectedItems = view.SelectedItems ?? new List<string>();

        //    bool[] checkedItems = items.Select(selectedItems.Contains).ToArray();

        //    AlertDialog.Builder dialog = new AlertDialog.Builder(Context);
        //    dialog.SetTitle("Select Items");
        //    dialog.SetMultiChoiceItems(items, checkedItems, (sender, args) =>
        //    {
        //        if (args.IsChecked)
        //        {
        //            if (!selectedItems.Contains(items[args.Which]))
        //                selectedItems.Add(items[args.Which]);
        //        }
        //        else
        //        {
        //            selectedItems.Remove(items[args.Which]);
        //        }
        //    });

        //    dialog.SetPositiveButton("OK", (sender, args) =>
        //    {
        //        view.UpdateSelectedItems(selectedItems);
        //        UpdateDisplayText();
        //    });

        //    dialog.SetNegativeButton("Cancel", (sender, args) => { });

        //    dialog.Show();
        //}
        private void ShowMultiSelectDialog(object sender, EventArgs e)
        {
            var view = Element;
            if (view?.ItemsSource == null)
                return;

            // Add "Select All" option at the top of the list
            var items = new List<string> { "Select All" };
            items.AddRange(view.ItemsSource);

            var selectedItems = view.SelectedItems ?? new List<string>();

            // Determine which checkboxes should be pre-checked
            bool[] checkedItems = new bool[items.Count];
            checkedItems[0] = selectedItems.Count == items.Count - 1; // "Select All" is checked if all other items are selected
            for (int i = 1; i < items.Count; i++)
            {
                checkedItems[i] = selectedItems.Contains(items[i]);
            }

            AlertDialog.Builder dialog = new AlertDialog.Builder(Context);
            dialog.SetTitle("Select Items");

            AlertDialog alertDialog = null;

            dialog.SetMultiChoiceItems(items.ToArray(), checkedItems, (s, args) =>
            {
                if (args.Which == 0) // "Select All" checkbox
                {
                    if (args.IsChecked)
                    {
                        // Select all items
                        for (int i = 1; i < items.Count; i++)
                        {
                            alertDialog?.ListView?.SetItemChecked(i, true);
                        }
                        selectedItems.Clear();
                        selectedItems.AddRange(items.Skip(1)); // Exclude "Select All"
                    }
                    else
                    {
                        // Deselect all items
                        for (int i = 1; i < items.Count; i++)
                        {
                            alertDialog?.ListView?.SetItemChecked(i, false);
                        }
                        selectedItems.Clear();
                    }
                }
                else
                {
                    // Handle individual item selection
                    if (args.IsChecked)
                    {
                        if (!selectedItems.Contains(items[args.Which]))
                            selectedItems.Add(items[args.Which]);

                        // Check if all items are selected
                        if (selectedItems.Count == items.Count - 1)
                        {
                            alertDialog?.ListView?.SetItemChecked(0, true); // Check "Select All"
                        }
                    }
                    else
                    {
                        selectedItems.Remove(items[args.Which]);

                        // Uncheck "Select All" if any item is deselected
                        alertDialog?.ListView?.SetItemChecked(0, false);
                    }
                }
            });

            dialog.SetPositiveButton("OK", (s, args) =>
            {
                view.UpdateSelectedItems(selectedItems);
                UpdateDisplayText();
            });

            dialog.SetNegativeButton("Cancel", (s, args) => { });

            alertDialog = dialog.Create();
            alertDialog.Show();
        }

        private void UpdateDisplayText()
        {
            var view = Element;
            if (view?.SelectedItems == null || !view.SelectedItems.Any())
            {
                displayTextView.Text = "Select Items";
            }
            else
            {
                displayTextView.Text = string.Join(", ", view.SelectedItems);
            }
        }
        private void UpdateFrameSizeBasedOnText()
        {
            var view = Element;
            if (view == null)
                return;

            // Get the Frame that contains the TextView
            var frame = (Frame)view.Parent;

            // Ensure TextView and Frame are valid
            if (displayTextView == null || frame == null)
                return;

            // Get the updated text content for the display TextView
            string textContent = displayTextView.Text;

            if (string.IsNullOrWhiteSpace(textContent))
            {
                // Reset to default height if no content
                frame.HeightRequest = 35;
                return;
            }

            // Ensure the TextView's width is available
            if (displayTextView.Width <= 0)
            {
                // If the width is not ready yet, delay the calculation
                Device.BeginInvokeOnMainThread(() => UpdateFrameSizeBasedOnText());
                return;
            }

            // Calculate the number of lines
            var textWidthInPixels = displayTextView.Paint.MeasureText(textContent); // Total width of the text in pixels
            var textWidth = displayTextView.Width; // Available width in the TextView
            var lineHeight = displayTextView.LineHeight; // The height of each line

            if (textWidth <= 0 || lineHeight <= 0)
            {
                // If width or line height is not valid, skip calculation
                return;
            }

            // Calculate the number of lines required
            var lineCount = (int)Math.Ceiling(textWidthInPixels / textWidth);

            // Calculate the height of the Frame
            var baseHeight = 35; // Initial height of the Frame
            var totalHeight = baseHeight + lineCount * lineHeight;

            // Ensure the height doesn't exceed a maximum height
            var maxHeight = 200;
            totalHeight = Math.Min(totalHeight, maxHeight);

            // Set the calculated height to the Frame
            frame.HeightRequest = totalHeight;

            // Xamarin.Forms will automatically apply the layout changes
        }

    }
}
