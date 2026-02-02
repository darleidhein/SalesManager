namespace SalesManager.Domain.DomainEvents;

/// <summary>
/// Interface base para eventos de domínio
/// </summary>
public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}
