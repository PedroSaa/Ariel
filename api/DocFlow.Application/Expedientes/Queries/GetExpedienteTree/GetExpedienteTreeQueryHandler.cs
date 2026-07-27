using DocFlow.Application.Expedientes.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Expedientes.Queries.GetExpedienteTree;

public class GetExpedienteTreeQueryHandler : IRequestHandler<GetExpedienteTreeQuery, IReadOnlyList<TreeNodeDto>>
{
    private readonly IExpedienteRepository _repo;

    public GetExpedienteTreeQueryHandler(IExpedienteRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<TreeNodeDto>> Handle(GetExpedienteTreeQuery q, CancellationToken ct)
    {
        // Verificar que el expediente existe
        var expediente = await _repo.GetByIdAsync(q.ExpedienteId, ct)
            ?? throw new KeyNotFoundException($"Expediente {q.ExpedienteId} no encontrado.");

        // Obtener hitos (nodos del árbol)
        var hitos = await _repo.GetTreeAsync(q.ExpedienteId, ct);

        // Obtener documentos vinculados al expediente
        var documentos = await _repo.GetDocumentosAsync(q.ExpedienteId, ct);

        // Construir nodos del árbol
        var nodos = new List<TreeNodeDto>();

        // Nodos de hitos
        foreach (var hito in hitos.OrderBy(h => h.Orden))
        {
            nodos.Add(new TreeNodeDto(
                hito.Id,
                "Hito",
                hito.Titulo,
                hito.Orden,
                hito.Completado,
                hito.ParentHitoId,
                [] // Los hijos se llenan en el árbol
            ));
        }

        // Nodos de documentos
        foreach (var doc in documentos)
        {
            nodos.Add(new TreeNodeDto(
                doc.Id,
                "Documento",
                $"{doc.Numero} — {doc.Materia}",
                null,
                null,
                null,
                []));
        }

        // Construir árbol jerárquico: hitos raíz (sin ParentId) + sus hijos + documentos
        return BuildTree(nodos);
    }

    private static IReadOnlyList<TreeNodeDto> BuildTree(List<TreeNodeDto> nodos)
    {
        var lookup = nodos.ToDictionary(n => n.Id);
        var raices = new List<TreeNodeDto>();

        foreach (var nodo in nodos)
        {
            if (nodo.ParentId.HasValue && lookup.TryGetValue(nodo.ParentId.Value, out var padre))
            {
                padre.Hijos.GetType()
                    .GetMethod("Add")?
                    .Invoke(padre.Hijos, new[] { nodo });
            }
            else
            {
                raices.Add(nodo);
            }
        }

        return raices;
    }
}
