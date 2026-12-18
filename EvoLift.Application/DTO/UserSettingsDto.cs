using EvoLift.Application.Enums;

namespace EvoLift.Application.DTO;

public class UserSettingsDto
{
    public int Id { get; set; }
    public Languages Language { get; set; }
    public MeasurementSystems MeasurementSystem { get; set; }
    public Themes Theme { get; set; }
    public bool KeepActiveDisplay { get; set; }
}
