using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using FinanceFlow.Models.Transactions;
using FinanceFlow.Models.Transactions.Expense;
using FinanceFlow.Models.Transactions.Income;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace FinanceFlow.ViewModels;

public class TransactionsViewModel : INotifyPropertyChanged
{
    public List<TransactionType> TransactionTypes { get; } =
    [
        TransactionType.Income,
        TransactionType.Expense
    ];

    public ObservableCollection<object> Categories { get; } = [];

    private TransactionType _selectedType;

    public TransactionType SelectedType
    {
        get => _selectedType;
        set
        {
            if (_selectedType != value)
            {
                _selectedType = value;
                OnPropertyChanged();
                LoadCategories();
            }
        }
    }

    public ISeries[] IncomeSeries { get; set; }
    public ISeries[] ExpenseSeries { get; set; }

    public TransactionsViewModel()
    {

        IncomeSeries = new ISeries[]
        {
            new PieSeries<double>
            {
                Values = new double[] { 3500 },
                Name = "Salary",
                Fill = new SolidColorPaint(SKColor.Parse("#6C5CE7"))
            },
            new PieSeries<double>
            {
                Values = new double[] { 800 },
                Name = "Freelance",
                Fill = new SolidColorPaint(SKColor.Parse("#A29BFE"))
            }
        };

        ExpenseSeries = new ISeries[]
        {
            new PieSeries<double>
            {
                Values = new double[] { 1200 },
                Name = "Food",
                Fill = new SolidColorPaint(SKColor.Parse("#FF7675"))
            },
            new PieSeries<double>
            {
                Values = new double[] { 900 },
                Name = "Rent",
                Fill = new SolidColorPaint(SKColor.Parse("#00CEC9"))
            },
            new PieSeries<double>
            {
                Values = new double[] { 400 },
                Name = "Other",
                Fill = new SolidColorPaint(SKColor.Parse("#FFEAA7"))
            }
        };

        SelectedType = TransactionType.Income;
    }

    private void LoadCategories()
    {
        Categories.Clear();

        if (SelectedType == TransactionType.Income)
        {
            foreach (var category in Enum.GetValues<IncomeCategory>())
            {
                Categories.Add(category);
            }
        }
        else
        {
            foreach (var category in Enum.GetValues<ExpenseCategory>())
            {
                Categories.Add(category);
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}