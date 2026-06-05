using System.Windows.Controls;
using FinanceFlow.ViewModels;

namespace FinanceFlow.Views
{
    public partial class TransactionsView : UserControl
    {
        public TransactionsView()
        {
            InitializeComponent();

            this.DataContext = new TransactionsViewModel();
        }
    }
}