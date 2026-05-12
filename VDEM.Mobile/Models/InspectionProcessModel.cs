using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using VDEM.Mobile.ViewModels;
using static Android.Renderscripts.Sampler;

namespace VDEM.Mobile.Models
{
    public class InspectionProcessModel : INotifyPropertyChanged
    {
        public decimal LineId { get; set; }
        public string Process { get; set; }
        public decimal ProcessId { get; set; }
        public string ProcessCode { get; set; }
        public string ProcessName { get; set; }
        public int Henkaten_Status { get; set; }
        private string _colorCode;
        public string ColorCode
        {
            get => _colorCode;
            set
            {
                if (_colorCode != value)
                {
                    _colorCode = value;
                    OnPropertyChanged(nameof(ColorCode));
                }
            }
        }
        private string _BordercolorCode;
        public string BordercolorCode
        {
            get => _BordercolorCode;
            set
            {
                if (_BordercolorCode != value)
                {
                    _BordercolorCode = value;
                    OnPropertyChanged(nameof(BordercolorCode));
                }
            }
        }
        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }

        // Event to notify property changes
        public event PropertyChangedEventHandler PropertyChanged;

        // Method to raise the PropertyChanged event
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

