using System.ComponentModel;

public class HenkatenSuffixModel : INotifyPropertyChanged
{
    public decimal SuffixId { get; set; }
    public string SuffixName { get; set; }
    public string ManualCode { get; set; }

    private decimal _pkIdManualSfxMap;
    public decimal PK_ID_MANUAL_SFX_MAP
    {
        get => _pkIdManualSfxMap;
        set
        {
            if (_pkIdManualSfxMap != value)
            {
                _pkIdManualSfxMap = value;
                OnPropertyChanged(nameof(PK_ID_MANUAL_SFX_MAP));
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

    public string DisplayText =>
     !string.IsNullOrWhiteSpace(ManualCode) && ManualCode.Trim() != "#"
         ? $"{SuffixName.Replace("#", "").Trim()}{ManualCode.Replace("#", "").Trim()}"
         : SuffixName.Replace("#", "").Trim();



    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
