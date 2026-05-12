using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using VDEM.Mobile.Models;

namespace VDEM.Mobile.ViewModels
{
    public class ImageCountPopupViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
           PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        private List<FolderImageCountModel> _folderList = new List<FolderImageCountModel>();
        public List<FolderImageCountModel> FolderList
        {
            get => _folderList;
            set
            {
                _folderList = value;
                OnPropertyChanged(nameof(_folderList));
            }
        }
        public ImageCountPopupViewModel(List<FolderImageCountModel> folderList)
        {
            FolderList = folderList;
        }

    }
}