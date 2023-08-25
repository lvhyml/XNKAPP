using ControlzEx.Standard;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using XNKApp.Utils;
using XNKApp.Views;

namespace XNKApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        //App()
        //{
        //    InitializeComponent();
        //}

        //[STAThread]
        //static void Main()
        //{
        //    try
        //    {
        //        SingleInstanceManager manager = new SingleInstanceManager();
        //        manager.Run(new[] { "XNK" });
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Lỗi APP36: " + ex.ToString());
        //    }
        //}
    }

    //public class SingleInstanceManager : WindowsFormsApplicationBase
    //{
    //    SingleInstanceApplication app;

    //    public SingleInstanceManager()
    //    {
    //        this.IsSingleInstance = true;
    //    }

    //    protected override bool OnUnhandledException(Microsoft.VisualBasic.ApplicationServices.UnhandledExceptionEventArgs e)
    //    {
    //        return base.OnUnhandledException(e);
    //    }

    //    protected override bool OnStartup(Microsoft.VisualBasic.ApplicationServices.StartupEventArgs e)
    //    {
    //        try
    //        {
    //            app = new SingleInstanceApplication();
    //            app.Run();
    //            return false;
    //        }
    //        catch (Exception ex)
    //        {
    //            Console.WriteLine("Lỗi APP67: " + ex.ToString());
    //            MessageBox.Show("Lỗi APP67: " + ex.ToString());
    //            return false;
    //        }

    //    }

    //    protected override void OnStartupNextInstance(StartupNextInstanceEventArgs eventArgs)
    //    {
    //        // Subsequent launches
    //        base.OnStartupNextInstance(eventArgs);
    //        app.Activate();
    //    }

    //    internal void Run(LoginWindow loginWindow)
    //    {
    //        throw new NotImplementedException();
    //    }
    //}

    //public class SingleInstanceApplication : Application
    //{
    //    //private MainWindow window;

    //    LoginWindow login;
    //    protected override void OnStartup(System.Windows.StartupEventArgs e)
    //    {
    //        base.OnStartup(e);
    //        this.LoadStaticResources();
    //        // Create and show the application's main window
    //        login = new LoginWindow();
    //        login.Show();
    //    }

    //    public void Activate()
    //    {
    //        try
    //        {
    //            //Reactivate application's main window
    //            login.loginViewModel.mainview.Show();
    //            login.loginViewModel.mainview.Activate();
    //            //Resize MainViewWindow giống với màn hình đã ẩn
    //            if (login.loginViewModel.mainview.WindowState == System.Windows.WindowState.Maximized)
    //            {
    //                login.loginViewModel.mainview.WindowState = System.Windows.WindowState.Maximized;
    //                login.loginViewModel.mainview.TitleBar.btnRestore.Visibility = Visibility.Visible;
    //                login.loginViewModel.mainview.TitleBar.btnMaximize.Visibility = Visibility.Collapsed;
    //            }
    //            else
    //            {
    //                login.loginViewModel.mainview.WindowState = System.Windows.WindowState.Normal;
    //                login.loginViewModel.mainview.TitleBar.btnRestore.Visibility = Visibility.Collapsed;
    //                login.loginViewModel.mainview.TitleBar.btnMaximize.Visibility = Visibility.Visible;
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            Log.LogError("App->Activate", ex.Message);
    //        }

    //    }

    //    private void LoadStaticResources()
    //    {
    //        try
    //        {
    //            var x = SystemParameters.PrimaryScreenWidth;
    //            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("pack://application:,,,/MahApps.Metro;component/Styles/Controls.xaml", UriKind.RelativeOrAbsolute) });
    //            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("pack://application:,,,/MahApps.Metro;component/Styles/Fonts.xaml", UriKind.RelativeOrAbsolute) });
    //            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("pack://application:,,,/MahApps.Metro;component/Styles/Colors.xaml", UriKind.RelativeOrAbsolute) });
    //            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("pack://application:,,,/MahApps.Metro;component/Styles/Accents/Blue.xaml", UriKind.RelativeOrAbsolute) });
    //            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("pack://application:,,,/MahApps.Metro;component/Styles/Accents/BaseLight.xaml", UriKind.RelativeOrAbsolute) });
    //            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("/MainResource.xaml", UriKind.RelativeOrAbsolute) });
    //            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("/Language/LangData.xaml", UriKind.RelativeOrAbsolute) });
    //            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("/Styles/ButtonStyle.xaml", UriKind.RelativeOrAbsolute) });
    //            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("/Styles/ColorResource.xaml", UriKind.RelativeOrAbsolute) });
    //            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("/Styles/ComboboxStyle.xaml", UriKind.RelativeOrAbsolute) });
    //            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("/Styles/ContextMenuStyle.xaml", UriKind.RelativeOrAbsolute) });

    //        }
    //        catch (Exception ex)
    //        {
    //            Debug.WriteLine(ex.ToString());
    //        }
    //    }
    //}
}
