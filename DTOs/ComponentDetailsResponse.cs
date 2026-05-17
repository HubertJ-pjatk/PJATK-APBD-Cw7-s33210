namespace APBD7.DTOs;

public record ComponentDetailsResponse(
    string Code,
    string Name,
    string Description,
    ManufacturerResponse Manufacturer,
    TypeResponse Type
    );