namespace HseBank.Interfaces;

public interface IVisitable
{
    void Accept(IVisitor visitor);
}