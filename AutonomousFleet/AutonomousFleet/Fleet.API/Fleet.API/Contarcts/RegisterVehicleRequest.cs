namespace Fleet.API.Contarcts;

public class RegisterVehicleRequest
{
    public string AssignedOrder { get; init; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string BatteryMetrics { get; set; } = string.Empty;
    public string CoordinateTelemetry { get; set; } = string.Empty;
}