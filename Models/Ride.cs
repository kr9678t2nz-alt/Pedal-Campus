using SQLite;
namespace Pedal.Models;

public record Bike(string Code, string Type, string Station, int Rate)
{
    public string Title => $"{Code}  ·  {Type}";
    public string Photo => Type.ToLowerInvariant() + ".png";
    public string Details => $"{Station}   ·   {Rate} TL/h";
}

public class Ride
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public string Owner { get; set; } = "";
    public string BikeCode { get; set; } = "";
    public string Origin { get; set; } = "";
    public string? Destination { get; set; }
    public int Rate { get; set; }
    public long Start { get; set; }
    public long? End { get; set; }
    [Ignore] public string Title => $"{BikeCode}   ·   {DateTimeOffset.FromUnixTimeSeconds(Start).LocalDateTime:dd MMM HH:mm}";
    [Ignore] public string Route => $"{Origin} → {Destination ?? "In progress"}";
    public int Cost(long now) => Rate * Math.Max(1, (int)Math.Ceiling(((End ?? now) - Start) / 3600d));
    [Ignore] public string Total => $"{Cost(End ?? Start)} TL";
}

public class Parking
{
    [PrimaryKey] public string BikeCode { get; set; } = "";
    public string Station { get; set; } = "";
}

public class Student
{
    [PrimaryKey] public string Number { get; set; } = "";
    public int Balance { get; set; } = 100;
}
