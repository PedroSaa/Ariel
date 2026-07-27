using System.Security.Claims;
using DocFlow.Api.Filters;
using DocFlow.Application.Common.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;
using Xunit;
using Microsoft.Extensions.DependencyInjection;

namespace DocFlow.Api.Tests.Filters;

public class RequireMfaAttributeTests
{
    private static (RequireMfaAttribute attribute, AuthorizationFilterContext context) CreateContext(
        ClaimsPrincipal? user = null,
        bool requireAdminMfa = true,
        bool requireOtherMfa = true)
    {
        var attribute = new RequireMfaAttribute();

        var services = new ServiceCollection();
        var policyMock = new Mock<ISecurityPolicyService>(MockBehavior.Strict);
        policyMock.Setup(p => p.IsMfaRequiredForAdministrators()).Returns(requireAdminMfa);
        policyMock.Setup(p => p.IsMfaRequiredForOtherUsers()).Returns(requireOtherMfa);
        services.AddSingleton(policyMock.Object);

        var httpContext = new DefaultHttpContext
        {
            User = user ?? new ClaimsPrincipal(new ClaimsIdentity())
        };
        httpContext.RequestServices = services.BuildServiceProvider();

        var actionContext = new ActionContext(
            httpContext,
            new RouteData(),
            new ActionDescriptor());

        var context = new AuthorizationFilterContext(actionContext, new List<IFilterMetadata>());

        return (attribute, context);
    }

    [Fact]
    public void OnAuthorization_WhenMfaCompletedClaimMissing_Returns403WithMFARequired()
    {
        // Arrange — user authenticated but no mfa_completed claim
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "user-id"),
            new Claim(ClaimTypes.Role, "Administrador")
        }, "test");

        var (attribute, context) = CreateContext(new ClaimsPrincipal(identity));

        // Act
        attribute.OnAuthorization(context);

        // Assert
        var result = context.Result.Should().BeOfType<ObjectResult>().Subject;
        result.StatusCode.Should().Be(403);
        result.Value.Should().BeEquivalentTo(new { error = "Debe completar la autenticación en dos pasos." });
    }

    [Fact]
    public void OnAuthorization_WhenMfaCompletedClaimIsFalse_Returns403WithMFARequired()
    {
        // Arrange — user has mfa_completed: false
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "user-id"),
            new Claim(ClaimTypes.Role, "Administrador"),
            new Claim("mfa_completed", "false")
        }, "test");

        var (attribute, context) = CreateContext(new ClaimsPrincipal(identity));

        // Act
        attribute.OnAuthorization(context);

        // Assert
        var result = context.Result.Should().BeOfType<ObjectResult>().Subject;
        result.StatusCode.Should().Be(403);
        result.Value.Should().BeEquivalentTo(new { error = "Debe completar la autenticación en dos pasos." });
    }

    [Fact]
    public void OnAuthorization_WhenMfaCompletedClaimIsTrue_DoesNotSetResult()
    {
        // Arrange — user has mfa_completed: true
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "user-id"),
            new Claim(ClaimTypes.Role, "Administrador"),
            new Claim("mfa_completed", "true")
        }, "test");

        var (attribute, context) = CreateContext(new ClaimsPrincipal(identity));

        // Act
        attribute.OnAuthorization(context);

        // Assert — no result means the pipeline continues
        context.Result.Should().BeNull();
    }

    [Fact]
    public void OnAuthorization_WhenAdminPolicyDisabled_AllowsAdminWithoutMfa()
    {
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "user-id"),
            new Claim(ClaimTypes.Role, "Administrador")
        }, "test");

        var (attribute, context) = CreateContext(new ClaimsPrincipal(identity), requireAdminMfa: false);

        attribute.OnAuthorization(context);

        context.Result.Should().BeNull();
    }

    [Fact]
    public void OnAuthorization_WhenAdminPolicyEnabled_AndMfaMissing_Returns403()
    {
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "user-id"),
            new Claim(ClaimTypes.Role, "Administrador")
        }, "test");

        var (attribute, context) = CreateContext(new ClaimsPrincipal(identity), requireAdminMfa: true);

        attribute.OnAuthorization(context);

        context.Result.Should().BeOfType<ObjectResult>();
    }

    [Fact]
    public void OnAuthorization_WhenUserNotAuthenticated_Returns403WithMFARequired()
    {
        // Arrange — no identity at all
        var (attribute, context) = CreateContext();

        // Act
        attribute.OnAuthorization(context);

        // Assert
        var result = context.Result.Should().BeOfType<ObjectResult>().Subject;
        result.StatusCode.Should().Be(403);
        result.Value.Should().BeEquivalentTo(new { error = "Debe completar la autenticación en dos pasos." });
    }
}
