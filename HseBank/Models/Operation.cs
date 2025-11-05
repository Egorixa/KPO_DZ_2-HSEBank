using HseBank.Interfaces;

namespace HseBank.Models;

public class Operation : IVisitable
{
    public int Id { get; set; }
    public TypeOperation Type { get; set; }
    public int BankAccountId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    
    public void Accept(IVisitor visitor) => visitor.Visit(this);
}