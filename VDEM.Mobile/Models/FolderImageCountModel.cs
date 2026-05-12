using Prism.Mvvm;

public class FolderImageCountModel : BindableBase
{
    private string _folderName;
    public string FolderName
    {
        get { return _folderName; }
        set { SetProperty(ref _folderName, value); }
    }

    private int _imageCount;
    public int ImageCount
    {
        get { return _imageCount; }
        set { SetProperty(ref _imageCount, value); }
    }

}
