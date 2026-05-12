using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace VDEM.Mobile.Interfaces
{
    public interface IAppUpdater
    { 
        Task<bool> InstallAPKAsync(string fileName);
        string GetPackageVersion();
    }
}
