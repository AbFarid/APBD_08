namespace APBD_08.Models;

// ReSharper disable InconsistentNaming
public class Component {
    public string Code { get; set; } = String.Empty;
    public string Name { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public int ComponentManufacturerId { get; set; }
    public int ComponentTypeId { get; set; }
    
    public ICollection<PCComponent> PCComponents { get; set; } = [];
    public ComponentManufacturer Manufacturer { get; set; } = null!;
    public ComponentType Type { get; set; } = null!;
}
