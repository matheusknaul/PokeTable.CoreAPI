namespace Domain.Services;

public class RoomCreationPolicy
{
    private readonly IRoomRepository _repository;
    private readonly IClock _clock;

    public RoomCreationPolicy(IRoomRepository repository, IClock clock)
    {
        _repository = repository;
        _clock = clock;
    }

    public async Task ValidateCreationAsync(Guid userId, PlanUserType plan)
    {
        if (plan == PlanUserType.Premium)
            return;

        var start = _clock.TodayStart();
        var end = _clock.TodayEnd();

        var count = await _repository.CountByUserAndPeriodAsync(userId, start, end);

        if (count >= 2)
            throw new DomainException("Número de salas excedeu o limite do usuário.");
    }
}