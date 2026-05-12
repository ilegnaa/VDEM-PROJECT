using Prism.Mvvm;
using Prism.Navigation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace VDEM.Mobile.ViewModels
{
    public class ViewModelBase : BindableBase, INavigationAware, IDestructible, IDisposable
    {
        protected INavigationService NavigationService { get; private set; }
        public ViewModelBase(INavigationService navigationService)
        {
            NavigationService = navigationService;
        }
        public void Destroy()
        {
            //Dispose();
            //MemoryLeakTest();
        }
        public void Dispose()
        {
            GC.SuppressFinalize(this);
            Device.BeginInvokeOnMainThread(() =>
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                //GC.Collect();
                //GC.WaitForPendingFinalizers();
                //GC.Collect();
                //GC.WaitForPendingFinalizers();
                //await Task.Delay(1000);
                //GC.Collect();
                //GC.WaitForPendingFinalizers();
                //GC.Collect();
                //GC.WaitForPendingFinalizers();
                //GC.Collect();
                //GC.WaitForPendingFinalizers();
            });
        }

        public virtual void OnNavigatedFrom(INavigationParameters parameters)
        {
        }

        public virtual void OnNavigatedTo(INavigationParameters parameters)
        {
        }
        void MemoryLeakTest()
        {
            var weakReference = new WeakReference(this);
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            if(weakReference.IsAlive)
            {
                //App.Database.AddLeak(this.GetType().ToString() + " TRUE " + GC.GetTotalMemory(true).ToString());
            }
            else
            {
                //App.Database.AddLeak(this.GetType().ToString() + "FALSE");
            }
        }
        ~ViewModelBase()
        {
            //Dispose();
            //MemoryLeakTest();
        }
    }
    
}
