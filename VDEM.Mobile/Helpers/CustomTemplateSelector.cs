using System;
using VDEM.Mobile.Models;
using Xamarin.Forms;

namespace VDEM.Mobile.Helpers
{
    public class CustomTemplateSelector : DataTemplateSelector
    {
        public DataTemplate ImageTemplate { get; set; }
        public DataTemplate TextTemplate { get; set; }

        protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
        {
            if (item is CheckItemModel checkItem)
            {
                return checkItem.IsImage ? ImageTemplate : TextTemplate;
            }
            else if (item is CriticalCheckitemModel CheckItem)
            {
                // Add logic for CriticalCheckItemModel, if needed
                return CheckItem.IsImage ? ImageTemplate : TextTemplate;
            }
            else
            {
                return TextTemplate;
            }
            
        }
    }
}
