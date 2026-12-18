[راهنمای فارسی](README.fa.md)

# The five SOLID principles

SOLID offers five ways to reason about changing software. To find a useful principle, identify what changed and why another part of the system had to change with it.

## Principles

[Single Responsibility](#topic-singleresponsibility) · [Open/Closed](#topic-openclosed) · [Liskov Substitution](#topic-liskovsubstitution) · [Interface Segregation](#topic-interfacesegregation) · [Dependency Inversion](#topic-dependencyinversion)

<a name="topic-singleresponsibility"></a>

### Single Responsibility Principle (SRP)

A module should have one primary reason to change. Duties that respond to the same policy and stakeholder usually belong together, even when they involve several operations.

**Where does it help?** Finance sets tax rules while customer service chooses the wording of a receipt. Separating those responsibilities lets the support team revise a message without putting tax calculations at risk.

<a name="topic-openclosed"></a>

### Open/Closed Principle (OCP)

A stable part of a system should allow new behavior through extension while protecting established decisions from repeated edits. This works best when a recurring kind of change is already visible.

**Where does it help?** A shop that frequently adds carriers can accommodate another shipping option while keeping checkout and order placement stable. Designing for every imaginable variation before a pattern emerges can add needless complexity.

<a name="topic-liskovsubstitution"></a>

### Liskov Substitution Principle (LSP)

A subtype must preserve the expectations that callers can legitimately rely on from the general type. It cannot demand stricter inputs or offer weaker guarantees.

**Where does it help?** If a search service promises an empty list for a valid query with no matches, a replacement that raises an error for that query breaks the contract. This matters when switching providers or designing families of bank accounts.

<a name="topic-interfacesegregation"></a>

### Interface Segregation Principle (ISP)

Each client should depend only on the capabilities it actually uses. The client’s role and needs determine where to draw an interface boundary.

**Where does it help?** A support dashboard reads ticket counts while an agent also replies to and closes tickets. Separating those capabilities limits unnecessary dependencies. The system must still enforce each user’s permissions.

<a name="topic-dependencyinversion"></a>

### Dependency Inversion Principle (DIP)

Business policy and infrastructure should both depend on an abstraction expressed in terms of the business need. A particular database, queue or vendor should have little influence on the shape of that policy.

**Where does it help?** In a subscription service, the business decides when a reminder is due and a delivery provider handles transport. Changing SMS vendors should leave the renewal schedule intact. Dependency injection is one way to support this separation.

## Diagnosing the problem

When changing invoice wording affects calculations, look at responsibility boundaries (SRP). When every new tariff requires revisiting stable checkout rules, consider how to extend behavior (OCP).

When a replacement breaks a valid expectation, check the contract (LSP). When a consumer relies on capabilities it never uses, revisit interface boundaries (ISP). When a vendor change forces a rewrite of business policy, examine the direction of dependencies (DIP).

---

[Object-oriented programming](https://github.com/H-Amini/csharp-oop) · [Software design patterns](https://github.com/H-Amini/csharp-design-patterns)
