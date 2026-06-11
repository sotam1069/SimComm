namespace SimComm.Shared;

public enum MessageType
{
    EntityUpdate,
    EntityJoin,
    EntityDestroyed,
    SimStart,
    SimStop,
    Ping,
    Ack
}