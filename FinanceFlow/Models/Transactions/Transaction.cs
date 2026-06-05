namespace FinanceFlow.Models.Transactions;

public class Transaction
{
    public TransactionType Type { get; protected set; }
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime Date { get; set; }

}