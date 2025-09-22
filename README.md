# MissingNumberSolution

A small example solution that demonstrates Clean Architecture, Separation of Concerns and the SOLID principles. 
The project finds a single missing number in a sequence (numbers from 0..n with exactly one missing) and is organized into layered projects:

- `MissingNumberSolution.Domain` — domain models, domain services, domain validators, domain exceptions.
- `MissingNumberSolution.Application` — application/use-case layer: interactors, request validators and helpers.
- `MissingNumberSolution.Infrastructure` — infrastructure implementations (parsing, logging), infrastructure exceptions.
- `MissingNumberSolution.Client` — composition root and console UI (`AppRunner`), DI registration.
- `MissingNumberSolution.Tests.*` — unit tests for each layer.

Below is a concise explanation of how the solution applies SOLID, 
Separation of Concerns and Clean Architecture, with concrete class/interface examples and guidance for extension and testing.

---

## High level flow / responsibility map

1. Console input is read by `AppRunner` (client layer).
2. `AppRunner` uses an `IDataParser<string>` (infrastructure) to parse raw input into strings.
3. Strings are converted to `int[]` and passed into an interactor `IFindMissingNumberInteractor<int[], int>` (application).
4. Interactor uses `RequestValidationHelper` / `RequestValidator` (application) to validate request shape.
5. The interactor calls an `INumberFinderService<int[], int>` (domain abstraction) to compute the missing number.
6. Domain service `SimpleNumberFinderService` uses `BusinessValidationHelper` / `BusinessRuleValidator` (domain)      
7. for business rule validation (duplicates, negatives, exactly one missing, more than one missing, 0 is not considered as missing, 
   for e.g. if input is 1,2,3,the output will consider numbers are in sequence).
8. `ILoggerService` (infrastructure) is used to log the result or errors.

This split ensures each class has a focused responsibility and dependencies point from outer layers to inner layers via abstractions.

---

## Clean Architecture mapping

- Entities / Domain rules: inside `MissingNumberSolution.Domain`.
  - `BusinessRuleValidator` — domain validation rules using FluentValidation.
  - `SimpleNumberFinderService` — domain algorithm/service that computes the missing number.
  - `BusinessValidationHelper` — wraps domain validator and throws `BusinessValidationException` on failure.

- Use-cases / Application layer: inside `MissingNumberSolution.Application`.
  - `IFindMissingNumberInteractor<TRequest, TResponse>` and `FindMissingNumberInteractor<TRequest, TResponse>` — orchestrate the use-case and validation before calling domain services.
  - `RequestValidator` and `RequestValidationHelper` — validate incoming request shape and throw `RequestValidationException`.

- Interfaces / Abstractions: defined in Application/Domain and consumed by outer layers.
  - `INumberFinderService<TRequest, TResponse>`
  - `IDataParser<T>`
  - `ILoggerService`

- Infrastructure: implementations that satisfy interfaces, located in `MissingNumberSolution.Infrastructure`.
  - `InputDataParser<T>` — parsing raw input into `T[]`.
  - `LoggerService` — a simple console logger.
  - Exceptions such as `DataParsingException` live here or in their owning layer.

- Client / Composition root: `MissingNumberSolution.Client`.
  - `ServiceCollectionExtensions` — registers implementations with DI.
  - `AppRunner` — handles console I/O and coordinates parsing, interacting, and logging.

Dependency rule: Inner layers (Domain, Application) do not depend on Infrastructure or Client. Outer layers depend on inner layers via interfaces/abstractions.

---

## Separation of Concerns

- Parsing (text → tokens) is handled only by `InputDataParser<T>` in Infrastructure.
- Validation is split:
  - Request shape validation (nulls/length) lives in `RequestValidator` (Application).
  - Business rules (duplicates, negative, exactly one missing) live in `BusinessRuleValidator` (Domain).
- Use-case orchestration is handled by `FindMissingNumberInteractor`.
- Domain algorithm (finding missing number) is in `SimpleNumberFinderService`.
- Logging is delegated to `LoggerService` (Infrastructure).
- Composition and wiring of dependencies are done in `ServiceCollectionExtensions` (Client).

Each class has a focused reason to change (Single Responsibility).

---

## SOLID Principles — concrete examples

- Single Responsibility Principle (SRP)
  - `InputDataParser<T>` only parses strings into `T[]`.
  - `RequestValidator` only ensures request shape (length, null).
  - `BusinessRuleValidator` only verifies domain-specific rules.
  - `SimpleNumberFinderService` only contains the algorithm to find the missing number (and delegates business validation).
  - `AppRunner` only handles orchestration and console I/O.

- Open/Closed Principle (OCP)
  - Validation rules are built with FluentValidation. New rules can be added to `BusinessRuleValidator` or `RequestValidator` without modifying other consumers.
  - `INumberFinderService<TRequest, TResponse>` interface allows new implementations (e.g., an alternative algorithm) to be added without changing consumers like the interactor or client.

- Liskov Substitution Principle (LSP)
  - Implementations respect their interface contracts:
    - `LoggerService` implements `ILoggerService` and can be substituted by any logger that adheres to the same signature.
    - `SimpleNumberFinderService` implements `INumberFinderService<int[], int>` and can be swapped for another finder.

- Interface Segregation Principle (ISP)
  - Interfaces are small and focused:
    - `IDataParser<T>` exposes only `ParseDataAsync`.
    - `ILoggerService` exposes only `LogInformation`.
  - Consumers depend only on the methods they need.

- Dependency Inversion Principle (DIP)
  - High-level modules (interactor, AppRunner) depend on abstractions (`INumberFinderService`, `IDataParser`, `ILoggerService`) rather than concrete classes.
  - Concrete implementations are injected by the composition root (`ServiceCollectionExtensions`) using DI.

---

## Exceptions and error flow

- `RequestValidationException` (Application) — thrown when request shape (null/size) fails.
- `BusinessValidationException` (Domain) — thrown when domain business rules fail (duplicates, negatives, multiple missing).
- `DataParsingException` (Infrastructure) — thrown by the parser when input is null or cannot be parsed.

`AppRunner` catches these exceptions and uses `ILoggerService` to log friendly messages, keeping user-facing concerns separate from validation logic.

---

## Where to extend or change behavior

- To add a new parsing format:
  - Implement `IDataParser<string>` (e.g., `CsvInputDataParser`) in `Infrastructure` and register in `ServiceCollectionExtensions`.

- To add alternate missing-number algorithms:
  - Implement `INumberFinderService<int[], int>` (e.g., `XorNumberFinderService`) in `Domain` and swap registration in `ServiceCollectionExtensions`.

- To add more request or business validation rules:
  - Modify or extend `RequestValidator` (Application) or `BusinessRuleValidator` (Domain). Tests can be added under `MissingNumberSolution.Tests.Application` or `MissingNumberSolution.Tests.Domain`.

- To replace logging:
  - Add a new implementation of `ILoggerService` in `Infrastructure` and register it instead of `LoggerService`.

---

## Testing and verification

- Unit tests live under `MissingNumberSolution.Tests.*` for each project. Use the built-in Visual Studio test runner or CLI:
  - Visual Studio: open __Test Explorer__ and run tests.
  - Command line: `dotnet test` from the solution folder.

- Follow testing guidance:
  - Test application interactors in isolation by mocking `INumberFinderService`.
  - Test domain validators and `SimpleNumberFinderService` with real data to validate business rules and algorithm.
  - Test infrastructure components (e.g., `InputDataParser<T>`) directly.

---