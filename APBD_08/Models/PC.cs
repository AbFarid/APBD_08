namespace APBD_08.Models;

// ReSharper disable InconsistentNaming
public class PC {
    public int Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }

    public ICollection<PCComponent> PCComponents { get; set; } = [];
}