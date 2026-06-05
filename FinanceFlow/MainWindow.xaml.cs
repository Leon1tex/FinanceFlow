using SkiaSharp;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using FinanceFlow.Views;

namespace FinanceFlow
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private object _dashboardCache;
        public MainWindow()
        {
            InitializeComponent();

            FinanceChart.XAxes = new List<Axis>
            {
                new Axis
                {
                    LabelsPaint = new SolidColorPaint(SKColors.White),

                    TextSize = 14
                }
            };

            FinanceChart.YAxes = new List<Axis>
            {
                new Axis
                {
                    LabelsPaint = new SolidColorPaint(SKColors.White),
                    TextSize = 14,

                    SeparatorsPaint = new SolidColorPaint(SKColors.Gray.WithAlpha(50))
                    { StrokeThickness = 1 },
                }
            };

            _dashboardCache = ActiveScreen.Content;
        }

        private void BtnMain_Click(object sender, RoutedEventArgs e)
        {
            ActiveScreen.Content = _dashboardCache;
        }

        private void BtnTransactions_Click(object sender, RoutedEventArgs e)
        {
            ActiveScreen.Content = new TransactionsView();
        }

        private void BtnAnalytics_Click(object sender, RoutedEventArgs e)
        {        
        }

        private void BtnHistory_Click(object sender, RoutedEventArgs e)
        {
        }
        
        private void BtnSettings_Click(object sender, RoutedEventArgs e)
        {
        }
       
        private void BtnAboutUs_Click(object sender, RoutedEventArgs e)
        {
        }

    }
}