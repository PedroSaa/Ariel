using DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarSeCorfor;
using DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarSeFordoc;
using DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarSeForpla;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeCorfor;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeFordoc;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeForpla;
using DocFlow.Application.Admin.CatalogosLegado.Commands.EliminarSeCorfor;
using DocFlow.Application.Admin.CatalogosLegado.DTOs;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetSeCorfor;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetSeFordoc;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetSeForpla;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetSeForplaPdf;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeCorfors;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeFordocs;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeForplas;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using FluentValidation;
using FluentValidation.TestHelper;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Admin.CatalogosLegado;

public class DocumentConfigurationCatalogsTests
{
    [Fact]
    public void CrearSeFordoc_Validator_Should_Require_Core_Fields()
    {
        var validator = new CrearSeFordocCommandValidator();

        var result = validator.TestValidate(new CrearSeFordocCommand(0, 0, 0, "", 1, DateTime.UtcNow, null, 0, 0, 0, null));

        result.ShouldHaveValidationErrorFor(x => x.TipoCod);
        result.ShouldHaveValidationErrorFor(x => x.TipoRec);
        result.ShouldHaveValidationErrorFor(x => x.TipoInt);
        result.ShouldHaveValidationErrorFor(x => x.TipoDesc);
    }

    [Fact]
    public async Task CrearSeFordoc_Handler_Should_Accept_Zero_TipoRec()
    {
        var repo = new Mock<ISeFordocRepository>();
        repo.Setup(r => r.ExistsAsync(It.IsAny<short>())).ReturnsAsync(false);

        var auditoria = new Mock<IAuditoriaRepository>();
        var currentUser = new Mock<ICurrentUser>();
        var handler = new CrearSeFordocCommandHandler(repo.Object, auditoria.Object, currentUser.Object, Mock.Of<ILogger<CrearSeFordocCommandHandler>>());

        var result = await handler.Handle(new CrearSeFordocCommand(1, 0, 2, "Formato", 1, DateTime.UtcNow, null, 0, 0, 0, null), CancellationToken.None);

        result.TipoRec.Should().Be(0);
        result.CorrFecha.Should().Be(DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Utc));
    }

    [Fact]
    public async Task ActualizarSeFordoc_Handler_Should_Accept_Zero_TipoRec()
    {
        var entity = new SeFordoc(1, 2, 3, "Inicial", 4, new DateTime(2026, 5, 20));
        var repo = new Mock<ISeFordocRepository>();
        repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);

        var auditoria = new Mock<IAuditoriaRepository>();
        var currentUser = new Mock<ICurrentUser>();
        var handler = new ActualizarSeFordocCommandHandler(repo.Object, auditoria.Object, currentUser.Object, Mock.Of<ILogger<ActualizarSeFordocCommandHandler>>());

        await handler.Handle(new ActualizarSeFordocCommand(1, 0, 2, "Formato", 1, DateTime.UtcNow, null, 0, 0, 0, null), CancellationToken.None);

        entity.TipoRec.Should().Be(0);
        entity.CorrFecha.Should().Be(DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Utc));
    }

    [Fact]
    public async Task CrearSeForpla_Handler_Should_Persist_And_Return_Dto()
    {
        var repo = new Mock<ISeForplaRepository>();
        repo.Setup(r => r.ExistsAsync("PLA-01")).ReturnsAsync(false);
        repo.Setup(r => r.CreateAsync(It.IsAny<SeForpla>())).Returns(Task.CompletedTask);

        var auditoria = new Mock<IAuditoriaRepository>();
        auditoria.Setup(r => r.AddAsync(It.IsAny<RegistroAuditoria>())).Returns(Task.CompletedTask);

        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(x => x.UserId).Returns(Guid.NewGuid());

        var handler = new CrearSeForplaCommandHandler(repo.Object, auditoria.Object, currentUser.Object, Mock.Of<ILogger<CrearSeForplaCommandHandler>>());
        var result = await handler.Handle(new CrearSeForplaCommand("PLA-01", "USR01", 2, "Plantilla", new byte[] { 1, 2 }, "Sistema", null, ".docx", 8.5, 11.0), CancellationToken.None);

        result.CodForm.Should().Be("PLA-01");
        repo.Verify(r => r.CreateAsync(It.IsAny<SeForpla>()), Times.Once);
        auditoria.Verify(r => r.AddAsync(It.IsAny<RegistroAuditoria>()), Times.Once);
    }

    [Fact]
    public async Task GetSeForplaPdf_Query_Should_Return_Converted_Pdf()
    {
        var repo = new Mock<ISeForplaRepository>();
        repo.Setup(r => r.GetByIdAsync("PLA-01"))
            .ReturnsAsync(new SeForpla("PLA-01", "USR01", 2, "Plantilla", new byte[] { 1, 2 }, "Sistema", null, ".docx", 8.5, 11.0));

        var converter = new Mock<IOnlyOfficeDocumentService>();
        converter.Setup(s => s.ConvertToPdfAsync(It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D, 0x31 });

        var handler = new GetSeForplaPdfQueryHandler(repo.Object, converter.Object);
        var result = await handler.Handle(new GetSeForplaPdfQuery("PLA-01"), CancellationToken.None);

        result.FileName.Should().Be("Plantilla.pdf");
        result.FileBytes.Should().StartWith(new byte[] { 0x25, 0x50, 0x44, 0x46 });
    }

    [Fact]
    public async Task GetSeCorfor_Query_Should_Return_Dto()
    {
        var repo = new Mock<ISeCorforRepository>();
        repo.Setup(r => r.GetByIdAsync("COR-01")).ReturnsAsync(new SeCorfor("COR-01", 3, "Correlativo", new DateTime(2026, 5, 20)));

        var handler = new GetSeCorforQueryHandler(repo.Object);
        var result = await handler.Handle(new GetSeCorforQuery("COR-01"), CancellationToken.None);

        result.CorrTip.Should().Be("COR-01");
        result.CorrDes.Should().Be("Correlativo");
    }

    [Fact]
    public async Task UpdateSeFordoc_Handler_Should_Update_And_Audit()
    {
        var entity = new SeFordoc(1, 2, 3, "Inicial", 4, new DateTime(2026, 5, 20), 5, 1, 0, 1, "FMT-1");
        var repo = new Mock<ISeFordocRepository>();
        repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
        repo.Setup(r => r.UpdateAsync(It.IsAny<SeFordoc>())).Returns(Task.CompletedTask);

        var auditoria = new Mock<IAuditoriaRepository>();
        auditoria.Setup(r => r.AddAsync(It.IsAny<RegistroAuditoria>())).Returns(Task.CompletedTask);

        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(x => x.UserId).Returns(Guid.NewGuid());

        var handler = new ActualizarSeFordocCommandHandler(repo.Object, auditoria.Object, currentUser.Object, Mock.Of<ILogger<ActualizarSeFordocCommandHandler>>());
        await handler.Handle(new ActualizarSeFordocCommand(1, 20, 21, "Actualizado", 22, new DateTime(2026, 6, 1), 23, 0, 1, 0, "FMT-2"), CancellationToken.None);

        entity.TipoRec.Should().Be(20);
        entity.TipoInt.Should().Be(21);
        auditoria.Verify(r => r.AddAsync(It.IsAny<RegistroAuditoria>()), Times.Once);
    }

    [Fact]
    public async Task DeleteSeCorfor_Handler_Should_Delete_And_Audit()
    {
        var entity = new SeCorfor("COR-01", 3, "Correlativo", new DateTime(2026, 5, 20));
        var repo = new Mock<ISeCorforRepository>();
        repo.Setup(r => r.GetByIdAsync("COR-01")).ReturnsAsync(entity);
        repo.Setup(r => r.DeleteAsync(It.IsAny<SeCorfor>())).Returns(Task.CompletedTask);

        var auditoria = new Mock<IAuditoriaRepository>();
        auditoria.Setup(r => r.AddAsync(It.IsAny<RegistroAuditoria>())).Returns(Task.CompletedTask);

        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(x => x.UserId).Returns(Guid.NewGuid());

        var handler = new EliminarSeCorforCommandHandler(repo.Object, auditoria.Object, currentUser.Object, Mock.Of<ILogger<EliminarSeCorforCommandHandler>>());
        await handler.Handle(new EliminarSeCorforCommand("COR-01"), CancellationToken.None);

        repo.Verify(r => r.DeleteAsync(It.IsAny<SeCorfor>()), Times.Once);
        auditoria.Verify(r => r.AddAsync(It.IsAny<RegistroAuditoria>()), Times.Once);
    }
}
