using Domain.Enums;

namespace Domain.ValueObjects;

public class RoomInfo
{
    public Guid OwnerId { get; private set; }
    public PlanUserType OwnerPlan { get; private set; }
    public int MaxUsers { get; private set; }
    public RoomType RoomType { get; private set; }
}