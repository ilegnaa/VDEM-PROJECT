using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace VDEM.Mobile.Models
{
    public class VehicleSuffixModel : INotifyPropertyChanged
    {
        public List<int> ENGINE_TYPE_ID { get; set; }

        public List<int> BRAND_TYPE_ID { get; set; }
        public List<int> TRANSMISSION_TYPE_ID { get; set; }

        public List<int> DRIVE_TYPE_ID { get; set; }
        public List<int> HANDLE_TYPE_ID { get; set; }
        public List<int> FUEL_TYPE_ID { get; set; }
        public List<int> GRADE_TYPE_ID { get; set; }
        public List<int> DESTINATION_TYPE_ID { get; set; }

        public List<int> EMISSION_TYPE_ID { get; set; }


        // Implementing the INotifyPropertyChanged interface
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
