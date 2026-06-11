namespace SimComm.Shared;

public class Packet
{
    public MessageType Type { get; set; }
    public EntityState Entity { get; set; }
    public string Payload { get; set; }
}