namespace APBD7.DTOs;

public record ManufacturerResponse(
    int Id,
    string Abbreviation,
    string FullName,
    string FoundationDate
    );