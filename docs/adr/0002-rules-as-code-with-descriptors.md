# ADR 0002: Rules as code with declarative descriptors

Status: Accepted

## Context

Rule sets in similar tools tend to either hard-code everything (fast, opaque)
or go fully data-driven with YAML definitions (transparent, but detection
logic gets crippled or an expression language grows inside the YAML).

## Decision

Detection logic is C# implementing a small `IRule` interface, usually through
the `RuleBase` helper class. Everything descriptive (id, title, decision area,
default severity, decision prompt) lives on an immutable `RuleDescriptor`
record. Rules are discovered by reflection, so adding a rule is adding a file.

## Consequences

Rules get the full power of Roslyn. Reports, catalogues and draft ADRs can be
generated from descriptors without executing detection logic. A contract test
enforces that no rule exists without stating the decision it forces, and that
the published rule catalogue matches the implemented rules, which is the
point of the whole tool.
