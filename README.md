# SOLID in C#

[راهنمای فارسی](README.fa.md) · [Tests](Tests.cs)

Five small changes to backend code. Each example isolates one reason a service might be hard to change. Start with the requirement, read the tests, then try the suggested change.

Each sample is a standalone .NET 10 file-based app. Run these commands in the repository root with the .NET 10 SDK. Only the test suite requires NuGet packages.

```sh
dotnet run -p:PublishAot=false --file SingleResponsibility.cs
dotnet test Examples.Tests.csproj
```

### A refactoring checklist

| Symptom | First experiment |
| --- | --- |
| A wording change breaks a pricing test | Separate calculation and rendering (SRP) |
| Every new rule edits the same loop | Add a rule through composition (OCP) |
| An implementation throws for a valid input | Write one contract test for both implementations (LSP) |
| A read-only client must implement writes | Split the interface by caller (ISP) |
| A policy test needs a live queue | Introduce an output port owned by the policy (DIP) |

## Examples

[Single responsibility (SRP)](#singleresponsibility) · [Open/closed (OCP)](#openclosed) · [Liskov substitution (LSP)](#liskovsubstitution) · [Interface segregation (ISP)](#interfacesegregation) · [Dependency inversion (DIP)](#dependencyinversion)

### SingleResponsibility

**Single responsibility (SRP)** — Finance changes how a discount is rounded. Support changes how the receipt reads. Keep the rounding policy in Pricing and the wording in Receipt. Try changing the text while leaving the calculation tests intact.

[SingleResponsibility.cs](SingleResponsibility.cs) · `dotnet run -p:PublishAot=false --file SingleResponsibility.cs` → `Due: 90 cents`

### OpenClosed

**Open/closed (OCP)** — Add a screening rule without editing the approval loop. Rules compose with All, so a single rejection wins. Try adding a currency rule. The explicit empty-list guard prevents accidental approval.

[OpenClosed.cs](OpenClosed.cs) · `dotnet run -p:PublishAot=false --file OpenClosed.cs` → `Approved: False`

### LiskovSubstitution

**Liskov substitution (LSP)** — A caller expects zero for a missing item. Both a dictionary and a list must honor that contract. Replace GetValueOrDefault with an indexer and see which shared contract test breaks.

[LiskovSubstitution.cs](LiskovSubstitution.cs) · `dotnet run -p:PublishAot=false --file LiskovSubstitution.cs` → `Missing stock: 0`

### InterfaceSegregation

**Interface segregation (ISP)** — A dashboard reads tickets while the intake endpoint creates them. Give each caller a narrow interface. Replace the dashboard source with a snapshot that cannot write. This boundary works at compile time. Authorization still needs a separate check.

[InterfaceSegregation.cs](InterfaceSegregation.cs) · `dotnet run -p:PublishAot=false --file InterfaceSegregation.cs` → `Open: 1`

### DependencyInversion

**Dependency inversion (DIP)** — Renewal policy decides when to send a reminder. It owns a small output interface and knows nothing about transport. Swap the in-memory recorder for a queue adapter at the entry point. Keep the policy tests offline.

[DependencyInversion.cs](DependencyInversion.cs) · `dotnet run -p:PublishAot=false --file DependencyInversion.cs` → `Reminder: C42`

---

[Object-oriented C#](https://github.com/H-Amini/csharp-oop) · [Design patterns in C#](https://github.com/H-Amini/csharp-design-patterns)
