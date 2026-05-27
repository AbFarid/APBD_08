namespace APBD_08.DTOs;

// ReSharper disable InconsistentNaming
public class PCWithComponentsDto {
    public int Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    public IEnumerable<PCComponentEntryDto> Components { get; set; } = null!;
}

public class PCComponentEntryDto {
    public int Amount { get; set; }
    public ComponentDto Component { get; set; } = null!;
}

public class ComponentDto {
    public string Code { get; set; } = String.Empty;
    public string Name { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public ManufacturerDto Manufacturer { get; set; } = null!;
    public ComponentTypeDto Type { get; set; } = null!;
}

public class ManufacturerDto {
    public int Id { get; set; }
    public string Abbreviation { get; set; } = String.Empty;
    public string FullName { get; set; } = String.Empty;
    public DateOnly FoundationDate { get; set; }
}

public class ComponentTypeDto {
    public int Id { get; set; }
    public string Abbreviation { get; set; } = String.Empty;
    public string Name { get; set; } = String.Empty;
}