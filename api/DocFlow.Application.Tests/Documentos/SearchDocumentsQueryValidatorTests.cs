using DocFlow.Application.Documentos.Queries.SearchDocumentos;
using FluentAssertions;
using FluentValidation.TestHelper;
using Xunit;

namespace DocFlow.Application.Tests.Documentos;

public class SearchDocumentsQueryValidatorTests
{
    private readonly SearchDocumentsQueryValidator _validator = new();

    [Fact]
    public void Should_Pass_With_Valid_Defaults()
    {
        var query = new SearchDocumentsQuery(null, null, null, null, null, null, null, null, null, null, null, null);

        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Pass_With_All_Filters()
    {
        var query = new SearchDocumentsQuery(
            "Municipalidad", "Juan", "Pendiente", Guid.NewGuid(),
            new DateOnly(2026, 1, 1), new DateOnly(2026, 5, 1),
            "OFI", "informe", "123", 42,
            "fecha", "desc");

        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_Pagina_LessThan_1()
    {
        var query = new SearchDocumentsQuery(null, null, null, null, null, null, null, null, null, null, null, null, Pagina: 0);

        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.Pagina);
    }

    [Fact]
    public void Should_Fail_When_TamanoPagina_OutOfRange()
    {
        var query = new SearchDocumentsQuery(null, null, null, null, null, null, null, null, null, null, null, null, TamanoPagina: 300);

        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.TamanoPagina);
    }

    [Fact]
    public void Should_Pass_When_TamanoPagina_At_Boundaries()
    {
        var min = new SearchDocumentsQuery(null, null, null, null, null, null, null, null, null, null, null, null, TamanoPagina: 1);
        _validator.TestValidate(min).ShouldNotHaveValidationErrorFor(x => x.TamanoPagina);

        var max = new SearchDocumentsQuery(null, null, null, null, null, null, null, null, null, null, null, null, TamanoPagina: 200);
        _validator.TestValidate(max).ShouldNotHaveValidationErrorFor(x => x.TamanoPagina);
    }

    [Fact]
    public void Should_Fail_When_FechaDesde_After_FechaHasta()
    {
        var query = new SearchDocumentsQuery(
            null, null, null, null,
            new DateOnly(2026, 5, 1), new DateOnly(2026, 1, 1),
            null, null, null, null, null, null);

        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.FechaDesde);
    }

    [Fact]
    public void Should_Pass_When_FechaDesde_Equals_FechaHasta()
    {
        var query = new SearchDocumentsQuery(
            null, null, null, null,
            new DateOnly(2026, 5, 1), new DateOnly(2026, 5, 1),
            null, null, null, null, null, null);

        var result = _validator.TestValidate(query);
        result.ShouldNotHaveValidationErrorFor(x => x.FechaDesde);
    }

    [Fact]
    public void Should_Fail_When_SortColumn_Invalid()
    {
        var query = new SearchDocumentsQuery(null, null, null, null, null, null, null, null, null, null, "invalida", "asc");

        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.SortColumn);
    }

    [Fact]
    public void Should_Fail_When_SortDirection_Invalid()
    {
        var query = new SearchDocumentsQuery(null, null, null, null, null, null, null, null, null, null, "fecha", "invalid");

        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.SortDirection);
    }

    [Fact]
    public void Should_Pass_With_Valid_Sort()
    {
        var asc = new SearchDocumentsQuery(null, null, null, null, null, null, null, null, null, null, "fecha", "asc");
        _validator.TestValidate(asc).ShouldNotHaveAnyValidationErrors();

        var desc = new SearchDocumentsQuery(null, null, null, null, null, null, null, null, null, null, "correlativo", "desc");
        _validator.TestValidate(desc).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Pass_When_Only_FechaDesde()
    {
        var query = new SearchDocumentsQuery(null, null, null, null, new DateOnly(2026, 1, 1), null, null, null, null, null, null, null);

        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
