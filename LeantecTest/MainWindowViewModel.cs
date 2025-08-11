using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeantecTest
{
    public class MainWindowViewModel : BaseViewModel
    {
        MainWindow mainWindow;
        BackgroundWorker DataCheck;
        internal void Loaded(MainWindow mWindow)
        {
            mainWindow = mWindow;

            DataCheck = new BackgroundWorker();
            DataCheck.DoWork += DataCheck_DoWork;
            DataCheck.RunWorkerCompleted += DataCheck_RunWorkerCompleted;
        }

        private void DataCheck_RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e)
        {
            DataCheck.RunWorkerAsync();
        }

        private void DataCheck_DoWork(object? sender, DoWorkEventArgs e)
        {
            throw new NotImplementedException();
        }

        public int Override { get; set; }
        public string OperationStatus { get; set; }
        public string ConnectionStatus { get; set; }
        public string ConnectButtonContext { get; set; }
        public string ActiveTask { get; set; }
        public string Modules { get; set; }
        public string ProgramPosition { get; set; }


    }
}
