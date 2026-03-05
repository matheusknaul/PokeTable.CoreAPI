namespace Domain.Interfaces;

public interface IRoomRepository
{
    int CountByUserAndPeriod(Guid userId, DateTime start, DateTime end);
}