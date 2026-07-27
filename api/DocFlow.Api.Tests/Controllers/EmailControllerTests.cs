using System.Security.Claims;
using DocFlow.Api.Controllers;
using DocFlow.Application.Email.Commands.CreateEmailCuenta;
using DocFlow.Application.Email.Commands.PollEmailCuenta;
using DocFlow.Application.Email.Commands.ProcessEmailMensaje;
using DocFlow.Application.Email.Commands.TestEmailCuentaConnection;
using DocFlow.Application.Email.Commands.ToggleEmailCuenta;
using DocFlow.Application.Email.Commands.UpdateEmailCuenta;
using DocFlow.Application.Email.DTOs;
using DocFlow.Application.Email.Queries.GetBandejaEmail;
using DocFlow.Application.Email.Queries.GetEmailCuenta;
using DocFlow.Application.Email.Queries.ListEmailCuentas;
using DocFlow.Application.Email.Queries.ListEmailMensajes;
using DocFlow.Application.Email.Queries.ListEmailPollingLogs;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class EmailControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly EmailController _controller;

    private static readonly Guid SampleUserId = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890");
    private static readonly Guid SampleCuentaId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid SampleMensajeId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public EmailControllerTests()
    {
        _controller = new EmailController(_mediatorMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, SampleUserId.ToString())
                    }))
                }
            }
        };
    }

    // ── GET /api/email/cuentas ──

    [Fact]
    public async Task ListCuentas_Should_Return_200_With_Accounts()
    {
        var cuentas = new List<EmailCuentaListItemDto>
        {
            new(SampleCuentaId, "Correo Principal", ProtocoloEmail.Imap, "imap.example.com",
                "usuario", EstadoEmailCuenta.Activa)
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<ListEmailCuentasQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(cuentas);

        var result = await _controller.GetCuentas(ct: CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(cuentas);
    }

    // ── GET /api/email/cuentas/{id} ──

    [Fact]
    public async Task GetCuenta_Should_Return_200_With_Account()
    {
        var dto = new EmailCuentaDto(SampleCuentaId, "Correo Principal", ProtocoloEmail.Imap,
            "imap.example.com", 993, true, "usuario", EstadoEmailCuenta.Activa,
            DateTime.UtcNow, DateTime.UtcNow);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetEmailCuentaQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.GetCuenta(SampleCuentaId, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task GetCuenta_Should_Return_404_When_NotFound()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetEmailCuentaQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Cuenta de email no encontrada."));

        var result = await _controller.GetCuenta(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── POST /api/email/cuentas ──

    [Fact]
    public async Task CreateCuenta_Should_Return_201()
    {
        var dto = new EmailCuentaDto(SampleCuentaId, "Correo Principal", ProtocoloEmail.Imap,
            "imap.example.com", 993, true, "usuario", EstadoEmailCuenta.Activa,
            DateTime.UtcNow, DateTime.UtcNow);

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateEmailCuentaCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.CreateCuenta(
            new CreateEmailCuentaRequest("Correo Principal", ProtocoloEmail.Imap,
                "imap.example.com", 993, true, "usuario", "password"),
            CancellationToken.None);

        var created = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.ActionName.Should().Be(nameof(EmailController.GetCuenta));
        created.RouteValues.Should().ContainKey("id").WhoseValue.Should().Be(dto.Id);
        created.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task CreateCuenta_Should_Return_400_When_ValidationFails()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateEmailCuentaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new FluentValidation.ValidationException("El nombre es obligatorio."));

        var result = await _controller.CreateCuenta(
            new CreateEmailCuentaRequest("", ProtocoloEmail.Imap, "", 0, false, "", ""),
            CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    // ── PUT /api/email/cuentas/{id} ──

    [Fact]
    public async Task UpdateCuenta_Should_Return_200()
    {
        var dto = new EmailCuentaDto(SampleCuentaId, "Correo Actualizado", ProtocoloEmail.Imap,
            "imap.example.com", 993, true, "usuario", EstadoEmailCuenta.Activa,
            DateTime.UtcNow, DateTime.UtcNow);

        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateEmailCuentaCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.UpdateCuenta(
            SampleCuentaId,
            new UpdateEmailCuentaRequest("Correo Actualizado", ProtocoloEmail.Imap,
                "imap.example.com", 993, true, "usuario"),
            CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task UpdateCuenta_Should_Return_400_When_ValidationFails()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateEmailCuentaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new FluentValidation.ValidationException("El host es obligatorio."));

        var result = await _controller.UpdateCuenta(
            SampleCuentaId,
            new UpdateEmailCuentaRequest("", ProtocoloEmail.Imap, "", 0, false, ""),
            CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task UpdateCuenta_Should_Return_404_When_NotFound()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateEmailCuentaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Cuenta de email no encontrada."));

        var result = await _controller.UpdateCuenta(
            Guid.NewGuid(),
            new UpdateEmailCuentaRequest("Correo", ProtocoloEmail.Imap,
                "imap.example.com", 993, true, "usuario"),
            CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── POST /api/email/cuentas/{id}/toggle ──

    [Fact]
    public async Task ToggleCuenta_Should_Return_200()
    {
        var dto = new EmailCuentaDto(SampleCuentaId, "Correo Principal", ProtocoloEmail.Imap,
            "imap.example.com", 993, true, "usuario", EstadoEmailCuenta.Inactiva,
            DateTime.UtcNow, DateTime.UtcNow);

        _mediatorMock.Setup(m => m.Send(It.IsAny<ToggleEmailCuentaCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.ToggleCuenta(
            SampleCuentaId,
            new ToggleEmailCuentaRequest(Activar: false),
            CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task ToggleCuenta_Should_Return_404_When_NotFound()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<ToggleEmailCuentaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Cuenta de email no encontrada."));

        var result = await _controller.ToggleCuenta(
            Guid.NewGuid(),
            new ToggleEmailCuentaRequest(Activar: true),
            CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── POST /api/email/cuentas/{id}/test ──

    [Fact]
    public async Task TestCuentaConnection_Should_Return_200()
    {
        var connectionResult = new EmailConnectionResult(Success: true);

        _mediatorMock.Setup(m => m.Send(
                It.IsAny<TestEmailCuentaConnectionCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(connectionResult);

        var result = await _controller.TestCuentaConnection(SampleCuentaId, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(connectionResult);
    }

    // ── GET /api/email/cuentas/{id}/bandeja ──

    [Fact]
    public async Task GetBandeja_Should_Return_200_With_Inbox()
    {
        var items = new List<EmailInboxItemDto>
        {
            new("msg-001", "remitente@example.com", "Asunto importante",
                "Cuerpo del mensaje...", DateTime.UtcNow, HasAttachments: false)
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetBandejaEmailQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(items);

        var result = await _controller.GetBandeja(SampleCuentaId, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(items);
    }

    [Fact]
    public async Task GetBandeja_Should_Return_400_When_Inactive()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetBandejaEmailQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException(
                "La cuenta de email no está activa o no puede importar mensajes."));

        var result = await _controller.GetBandeja(SampleCuentaId, CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    // ── POST /api/email/cuentas/{id}/poll ──

    [Fact]
    public async Task PollCuenta_Should_Return_200()
    {
        var pollingLog = new EmailPollingLogDto(
            Guid.NewGuid(), SampleCuentaId,
            DateTime.UtcNow, DateTime.UtcNow,
            Recibidos: 3, Procesados: 5, Errores: 0,
            ErrorMensaje: null);

        _mediatorMock.Setup(m => m.Send(It.IsAny<PollEmailCuentaCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(pollingLog);

        var result = await _controller.PollCuenta(SampleCuentaId, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(pollingLog);
    }

    [Fact]
    public async Task PollCuenta_Should_Return_404_When_NotFound()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<PollEmailCuentaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Cuenta de email no encontrada."));

        var result = await _controller.PollCuenta(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── GET /api/email/mensajes ──

    [Fact]
    public async Task ListMensajes_Should_Return_200_With_Paginated_Results()
    {
        var mensajes = new List<EmailMensajeDto>
        {
            new(SampleMensajeId, SampleCuentaId, "<msg@example.com>",
                "remitente@example.com", "Asunto", "Cuerpo...",
                DateTime.UtcNow, TieneAdjuntos: false,
                EstadoEmailMensaje.Pendiente, FormatoClasificado: null,
                DepartamentoDestinoId: null, DocumentoId: null,
                ErrorMensaje: null, DateTime.UtcNow)
        };
        var response = new PaginatedEmailResponse<EmailMensajeDto>(mensajes, 1, 1, 1);

        _mediatorMock.Setup(m => m.Send(It.IsAny<ListEmailMensajesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.ListMensajes(ct: CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(response);
    }

    // ── POST /api/email/mensajes/{id}/process ──

    [Fact]
    public async Task ProcessMensaje_Should_Return_200()
    {
        var dto = new EmailMensajeDto(SampleMensajeId, SampleCuentaId, "<msg@example.com>",
            "remitente@example.com", "Asunto", "Cuerpo...",
            DateTime.UtcNow, TieneAdjuntos: false,
            EstadoEmailMensaje.Procesado, FormatoClasificado: TipoFormato.OFI,
            DepartamentoDestinoId: null, DocumentoId: Guid.NewGuid(),
            ErrorMensaje: null, DateTime.UtcNow);

        _mediatorMock.Setup(m => m.Send(It.IsAny<ProcessEmailMensajeCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.ProcessMensaje(SampleMensajeId, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task ProcessMensaje_Should_Return_404_When_NotFound()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<ProcessEmailMensajeCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Mensaje email no encontrado."));

        var result = await _controller.ProcessMensaje(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── GET /api/email/polling-logs ──

    [Fact]
    public async Task ListPollingLogs_Should_Return_200()
    {
        var logs = new List<EmailPollingLogDto>
        {
            new(Guid.NewGuid(), SampleCuentaId,
                DateTime.UtcNow, DateTime.UtcNow,
                Recibidos: 3, Procesados: 5, Errores: 0,
                ErrorMensaje: null)
        };
        var response = new PaginatedEmailResponse<EmailPollingLogDto>(logs, 1, 1, 1);

        _mediatorMock.Setup(m => m.Send(It.IsAny<ListEmailPollingLogsQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.ListPollingLogs(ct: CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(response);
    }
}
