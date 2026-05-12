using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using log4net;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic;



namespace VDEM.WPF.Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly log4net.ILog m_log = Logger.GetLogger(typeof(MainWindow));
        public MainWindow()
        {
            InitializeComponent();

            Logger.Debug("MainWindow - Init Done");
            m_log.Info("MainWindow - Init Done");

            btn_R0_C0.Click += Btn_R0_C0_Click;

        }


        private void Btn_R0_C0_Click(object sender, RoutedEventArgs e)
        {
            //get_CompanyList_IP ip = new get_CompanyList_IP();
            //get_CompanyList_OP op = new get_CompanyList_OP();

            //Master_Main_BL bl = new Master_Main_BL();
            //int rc = bl.get_CompanyList(ref ip, ref op);
            //if (rc < 0)
            //{
            //    MessageBox.Show("Error = " + op.returnMessage);
            //    return;
            //}

            //MessageBox.Show("Company Count = " + op.ml_Company_Master.Count.ToString());
        }

    }
}
