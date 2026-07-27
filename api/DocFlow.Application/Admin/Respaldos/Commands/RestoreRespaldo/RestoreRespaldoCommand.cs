using System.Threading.Channels;
using DocFlow.Application.Admin.Respaldos.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Admin.Respaldos.Commands.RestoreRespaldo;

public record RestoreRespaldoCommand(Guid RespaldoId) : IRequest<RestoreLogDto>;

public record RestoreRequest(Guid RespaldoId, Guid RestoreLogId);

public class RestoreRespaldoCommandHandler : IRequestHandler<RestoreRespaldoCommand, RestoreLogDto>
{
    private readonly IRestoreLogRepository _repo;
    private readonly IRespaldoRepository _respaldoRepo;
    private readonly ChannelWriter<RestoreRequest> _channelWriter;

    public RestoreRespaldoCommandHandler(
        IRestoreLogRepository repo,
        IRespaldoRepository respaldoRepo,
        ChannelWriter<RestoreRequest> channelWriter)
    {
        _repo = repo;
        _respaldoRepo = respaldoRepo;
        _channelWriter = channelWriter;
    }

    public async Task<RestoreLogDto> Handle(RestoreRespaldoCommand command, CancellationToken ct)
    {
        var respaldo = await _respaldoRepo.GetByIdAsync(command.RespaldoId);
        if (respaldo is null)
            throw new KeyNotFoundException($"Respaldo {command.RespaldoId} no encontrado.");

        if (respaldo.Estado != EstadoRespaldo.Completado)
            throw new InvalidOperationException(
                "El respaldo debe estar en estado Completado para restaurarse.");

        var restoreLog = RestoreLog.Crear(command.RespaldoId);

        await _repo.AddAsync(restoreLog);

        await _channelWriter.WriteAsync(
            new RestoreRequest(command.RespaldoId, restoreLog.Id), ct);

        return new RestoreLogDto(
            restoreLog.Id,
            restoreLog.RespaldoId,
            restoreLog.FechaInicio,
            restoreLog.FechaFin,
            restoreLog.Estado,
            restoreLog.MensajeError);
    }
}
