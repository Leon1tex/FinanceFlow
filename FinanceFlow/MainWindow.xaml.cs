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

namespace FinanceFlow
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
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

        }

    }
}