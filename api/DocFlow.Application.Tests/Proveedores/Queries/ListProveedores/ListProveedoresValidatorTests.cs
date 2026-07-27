using DocFlow.Application.Proveedores.Queries.ListProveedores;
using FluentAssertions;
using FluentValidation.TestHelper;
using Xunit;

namespace DocFlow.Application.Tests.Proveedores.Queries.ListProveedores;

public class ListProveedoresValidatorTests
{
    private readonly ListProveedoresValidator _validator = new();

    [Fact]
    public void Should_Pass_With_Valid_Defaults()
    {
        var query = new ListProveedoresQuery();

        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Pass_With_Valid_Boundaries()
    {
        var min = new ListProveedoresQuery(Page: 1, PageSize: 1);
        _validator.TestValidate(min).ShouldNotHaveAnyValidationErrors();

        var max = new ListProveedoresQuery(Page: 1, PageSize: 100);
        _validator.TestValidate(max).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_Page_LessThan_1()
    {
        var query = new ListProveedoresQuery(Page: 0);

        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.Page);
    }

    [Fact]
    public void Should_Fail_When_PageSize_LessThan_1()
    {
        var query = new ListProveedoresQuery(PageSize: 0);

        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }

    [Fact]
    public void Should_Fail_When_PageSize_Exceeds_100()
    {
        var query = new ListProveedoresQuery(PageSize: 101);

        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }

    [Fact]
    public void Should_Pass_With_Search_Text()
    {
        var query = new ListProveedoresQuery(Search: "Acme");

        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Pass_With_IncluirInactivos_True()
    {
        var query = new ListProveedoresQuery(IncluirInactivos: true);

        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
