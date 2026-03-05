using Domain.ValueObjects;
using Domain.Interfaces;

namespace Domain.Aggregates;

public class Room : AggregateRoot
{
    public RoomInfo Info { get; private set; }

    public Room(RoomInfo info)
    {
        Info = info;
    }
}