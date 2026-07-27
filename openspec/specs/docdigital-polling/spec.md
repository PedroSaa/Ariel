# docdigital-polling Specification

## Purpose

IHostedService BackgroundService polling DocDigital inbox every 15 minutes, auto-registering new documents. Resilient to transient failures via retry with backoff and circuit breaker on persistent auth failures.

## Requirements

| REQ | Concept | Behavior | Scenarios |
|-----|---------|----------|-----------|
| DP-01 | Scheduled inbox polling | BackgroundService polls DocDigital inbox at configurable interval (default 15min, via `DocDigital:PollingIntervalMinutes`). Detects unregistered documents by DocDigitalId, registers them. MUST be idempotent — duplicate poll produces no duplicates. | 1. New inbox items → auto-register 2. All items already registered → no-op 3. Interval config changed → effective next cycle |
| DP-02 | Resilient circuit breaker | On auth failure: retry up to 3× with exponential backoff (1s, 2s, 4s). On 3+ consecutive auth failures: open circuit, stop polling, log critical. Circuit auto-resets after 5min cooldown. Non-auth errors: log warning, continue next cycle. | 1. Retry succeeds on 2nd attempt → normal polling resumes 2. 3 consecutive auth failures → circuit opens 3. Cooldown elapsed → probe on next cycle 4. Probe succeeds → circuit closes |
