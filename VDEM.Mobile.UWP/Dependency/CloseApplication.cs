using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Mobile.Interfaces;
using VDEM.Mobile.UWP.Dependency;

[assembly: Xamarin.Forms.Dependency(typeof(CloseApplication))]
namespace VDEM.Mobile.UWP.Dependency
{
    public class CloseApplication : ICloseApplication
    {
        public void CloseApp()
        {
            System.Diagnostics.Process.GetCurrentProcess().CloseMainWindow();
        }
    }
}
