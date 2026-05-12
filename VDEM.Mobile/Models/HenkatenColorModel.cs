using System.ComponentModel;

namespace VDEM.Mobile.Models
{
    public class HenkatenColorModel : INotifyPropertyChanged
    {
        public string ColorName { get; set; }
        public decimal ColorId { get; set; }
        public decimal SuffixId { get; set; }
        public string Suffix { get; set; }
        public string ManualCode { get; set; }

        public decimal PK_ID_MANUAL_SFX_MAP { get; set; }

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

        private bool _isEnabled = true;
        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                if (_isEnabled != value)
                {
                    _isEnabled = value;
                    OnPropertyChanged(nameof(IsEnabled));
                }
            }
        }

        private bool _isVisible = true;
        public bool IsVisible
        {
            get => _isVisible;
            set
            {
                if (_isVisible != value)
                {
                    _isVisible = value;
                    OnPropertyChanged(nameof(IsVisible));
                }
            }
        }

        public string DisplayText =>
     (!string.IsNullOrWhiteSpace(Suffix) ? Suffix.Replace("#", "").Trim() : "") +
     (!string.IsNullOrWhiteSpace(ManualCode) && ManualCode.Trim() != "#"
         ? ManualCode.Replace("#", "").Trim()
         : "") +
     (
         (!string.IsNullOrWhiteSpace(Suffix) && Suffix.Replace("#", "").Trim() != "") ||
         (!string.IsNullOrWhiteSpace(ManualCode) && ManualCode.Trim() != "#")
             ? " - "
             : ""
     ) +
     (string.IsNullOrWhiteSpace(ColorName) ? "" : ColorName.Replace("#", "").Trim());




        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
