using System;
using System.Linq;
using DocFlow.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class TareaTests
{
    [Fact]
    public void RegistrarRespuesta_ShouldAllowAdvance()
    {
        var tarea = Tarea.Crear(Guid.NewGuid(), "Revisar informe", Guid.NewGuid(), Guid.NewGuid());

        tarea.RegistrarRespuesta(tarea.AsignadoAId!.Value, "Dejo avance sin cerrar", completar: false);

        tarea.Completada.Should().BeFalse();
        tarea.Respuestas.Should().HaveCount(1);
        tarea.Respuesta.Should().Be("Dejo avance sin cerrar");
    }

    [Fact]
    public void RegistrarRespuesta_ShouldThrow_WhenUserIsNotResponsible()
    {
        var tarea = Tarea.Crear(Guid.NewGuid(), "Revisar informe", Guid.NewGuid(), Guid.NewGuid());

        var act = () => tarea.RegistrarRespuesta(Guid.NewGuid(), "Intento responder", completar: false);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Solo el usuario responsable puede registrar avances en la tarea.");
    }

    [Fact]
    public void Completar_ShouldWork()
    {
        var tarea = Tarea.Crear(Guid.NewGuid(), "Revisar informe", Guid.NewGuid(), Guid.NewGuid());

        tarea.Completar();

        tarea.Completada.Should().BeTrue();
        tarea.FechaCumplimiento.Should().NotBeNull();
    }
}
