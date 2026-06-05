using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System.Configuration;
using System.Data;
using System.Windows;

namespace FinanceFlow
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            LiveCharts.Configure(config =>
                config.AddSkiaSharp()
            );
        }
    }

}
