namespace APBD_08.Models;

public class ComponentManufacturer {
    public int Id { get; set; }
    public string Abbreviation { get; set; } = String.Empty;
    public string FullName { get; set; } = String.Empty;
    public DateOnly FoundationDate { get; set; }
}
