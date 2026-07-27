# Test Infrastructure Specification

## Purpose

Establish test harness for both backend (.NET 9) and frontend (React 19) enabling TDD and quality gates for all subsequent phases.

## Requirements

### Requirement: Backend Test Projects (REQ-06-01)

The system MUST provide 4 xUnit test projects — DocFlow.Domain.Tests, DocFlow.Application.Tests, DocFlow.Infrastructure.Tests, DocFlow.Api.Tests — each referencing its corresponding production project. Each project SHALL use Moq for mocking and FluentAssertions for assertions.

#### Scenario: Smoke test per project

- GIVEN the .NET solution with 4 test projects added
- WHEN `dotnet test` is executed
- THEN all 4 test projects compile and each has at least 1 passing smoke test
- AND the total test run completes without errors

#### Scenario: Test project references correct layer

- GIVEN DocFlow.Domain.Tests project
- WHEN examining its project references
- THEN it references ONLY DocFlow.Domain
- AND DocFlow.Application.Tests references ONLY DocFlow.Application
- AND DocFlow.Infrastructure.Tests references ONLY DocFlow.Infrastructure
- AND DocFlow.Api.Tests references at least DocFlow.Api

### Requirement: Frontend Test Configuration (REQ-07-01)

The system MUST provide Vitest configuration with @testing-library/react, @testing-library/user-event, and MSW for API mocking. A custom render utility SHALL wrap components with required providers.

#### Scenario: Vitest smoke test renders a component

- GIVEN vitest.config.ts, src/test/setup.ts, and src/test/test-utils.tsx are configured
- WHEN a smoke test renders a Button component using `render()` from test-utils
- THEN the test passes and Button text is visible in the DOM

#### Scenario: MSW intercepts API calls

- GIVEN MSW handlers configured in src/test/setup.ts
- WHEN a test makes an HTTP request during component rendering
- THEN MSW intercepts the request and returns mocked data
- AND no real network calls are made

### Requirement: Test Commands Pass (REQ-06-02, REQ-07-02)

Running `dotnet test` and `pnpm test` MUST produce zero failures and zero errors.

#### Scenario: Clean test run

- GIVEN all test infrastructure files are committed
- WHEN `dotnet test` and `pnpm test` are executed
- THEN both return exit code 0
- AND no warnings about missing test adapters or discoverers