namespace APBD_08.DTOs;

public class PCRequestDto {
    public string Name { get; set; } = String.Empty;
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
}