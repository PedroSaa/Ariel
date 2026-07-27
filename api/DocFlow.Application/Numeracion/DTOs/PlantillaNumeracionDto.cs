namespace DocFlow.Application.Numeracion.DTOs;

public record PlantillaNumeracionDto(
    int Id,
    string Descripcion,
    string? Patron,
    bool Activo);
