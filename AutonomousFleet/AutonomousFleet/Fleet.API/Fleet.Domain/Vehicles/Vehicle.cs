namespace Fleet.Domain.Vehicles;

public class Vehicle
{
    public string VehicleId { get; init; } = string.Empty;
    public string AssignedOrder { get; init; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string BatteryMetrics { get; set; } = string.Empty;
    public string CoordinateTelemetry { get; set; } = string.Empty;
    
    public static Vehicle Created(
        string order,
        string status,
        string batteryMetrics,
        string coordinateTelemetry)
    {
        return new Vehicle()
        {
            VehicleId = Guid.NewGuid().ToString(),
            AssignedOrder = order,
            Status = status,
            BatteryMetrics = batteryMetrics,
            CoordinateTelemetry = coordinateTelemetry
        };
    }
    public void UpdateStatus(string newStatus)
    {
        Status = newStatus;
    }
}