using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace VDEM.Mobile.CustomRenderers
{
    public class DropDown : View
    {
        public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(
        propertyName: nameof(ItemsSource),
        returnType: typeof(List<string>),
        declaringType: typeof(List<string>),
        defaultValue: null);

        public List<string> ItemsSource
        {
            get { return (List<string>)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }
        public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create(
        propertyName: nameof(SelectedIndex),
        returnType: typeof(int),
        declaringType: typeof(int),
        defaultValue: -1);

        public int SelectedIndex
        {
            get { return (int)GetValue(SelectedIndexProperty); }
            set { SetValue(SelectedIndexProperty, value); }
        }
        //public static readonly BindableProperty SelectedItemProperty = BindableProperty.Create(
        //   propertyName: nameof(SelectedItem),
        //   returnType: typeof(string),
        //   declaringType: typeof(string),
        //   defaultValue: null);
        //public string SelectedItem
        //{
        //    get { return (string)GetValue(SelectedItemProperty); }
        //    set { SetValue(SelectedItemProperty, value); }
        //}
        public event EventHandler<ItemSelectedEventArgs> ItemSelected;
        public void OnItemSelected(int pos)
        {
            ItemSelected?.Invoke(this, new ItemSelectedEventArgs() { SelectedIndex = pos });
        }
    }
    public class ItemSelectedEventArgs : EventArgs
    {
        public int SelectedIndex { get; set; }
    }

    public class MultiSelectDropDown : View
    {
        public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(
            propertyName: nameof(ItemsSource),
            returnType: typeof(List<string>),
            declaringType: typeof(MultiSelectDropDown),
            defaultValue: null);

        public static readonly BindableProperty ShowAllOptionProperty =
        BindableProperty.Create(nameof(ShowAllOption), typeof(bool), typeof(MultiSelectDropDown), true);

        public List<string> ItemsSource
        {
            get => (List<string>)GetValue(ItemsSourceProperty);
            set => SetValue(ItemsSourceProperty, value);
        }

        public static readonly BindableProperty SelectedItemsProperty = BindableProperty.Create(
            propertyName: nameof(SelectedItems),
            returnType: typeof(List<string>),
            declaringType: typeof(MultiSelectDropDown),
            defaultValue: new List<string>(),
            defaultBindingMode: BindingMode.TwoWay);

        public List<string> SelectedItems
        {
            get => (List<string>)GetValue(SelectedItemsProperty);
            set => SetValue(SelectedItemsProperty, value);
        }
        public bool ShowAllOption
        {
            get => (bool)GetValue(ShowAllOptionProperty);
            set => SetValue(ShowAllOptionProperty, value);
        }

        public void UpdateSelectedItems(List<string> selectedItems)
        {
            SelectedItems = selectedItems;
            ItemsUpdated?.Invoke(this, new ItemsUpdatedEventArgs { SelectedItems = selectedItems });
        }

        public event EventHandler<ItemsUpdatedEventArgs> ItemsUpdated;
    }

    public class ItemsUpdatedEventArgs : EventArgs
    {
        public List<string> SelectedItems { get; set; }
    }
}
