using System.Configuration;
using System.Data;
using System.Windows;
using orai2.ViewModel;

namespace orai2
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private MenuViewModel _vievModel;
        private MainWindow _mainWindow;

        public App()
        {
            Startup += App_Startup;
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            _vievModel = new MenuViewModel(false, true, true);
            _vievModel.ExitEvent += CloseApp;
            _mainWindow = new MainWindow();
            _mainWindow.DataContext = _vievModel;
            _mainWindow.Show();
        }

        private void CloseApp(object? sender, EventArgs e)
        {
            _mainWindow.Close();
        }
    }

}
