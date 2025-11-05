using HseBank.Interfaces;

namespace HseBank.Models;

public class BankAccount : IVisitable
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Balance { get; set; }
    
    public void Accept(IVisitor visitor) => visitor.Visit(this);
    
}