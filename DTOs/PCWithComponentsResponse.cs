namespace APBD7.DTOs;

public record PCWithComponentsResponse(
    int Id,
    string Name,
    float Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock,
    IEnumerable<PCComponentResponse> Components
    );