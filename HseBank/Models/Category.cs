using HseBank.Interfaces;
namespace HseBank.Models;

public class Category : IVisitable
{
    public int Id { get; set; }
    public TypeOperation Type { get; set; }
    public string Name { get; set; }
    
    public void Accept(IVisitor visitor) => visitor.Visit(this);
    
}