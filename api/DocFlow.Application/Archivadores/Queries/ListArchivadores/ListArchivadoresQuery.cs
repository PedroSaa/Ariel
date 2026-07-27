using DocFlow.Application.Archivadores.DTOs;
using MediatR;

namespace DocFlow.Application.Archivadores.Queries.ListArchivadores;

public record ListArchivadoresQuery(
    int? Anio = null,
    int? Mes = null,
    string? Estado = null,
    string? Busqueda = null,
    int Pagina = 1,
    int TamanoPagina = 20
) : IRequest<PaginatedArchivadoresResponse>;
