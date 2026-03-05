namespace Domain.Aggregates;

public class AggregateRoot
{
    public Guid Id { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}