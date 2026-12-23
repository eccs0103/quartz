---
status: accepted
date: 2026-12-21
decision-makers: project author
---

# A refused call names the type and operation

## Context and Problem Statement

A call that matched no overload listed the value it was made on among the arguments: `No overload for 'clamp' matches arguments (Number, String, Number)`, and for a call on a type, the word `Type`.

## Considered Options

1. Keep the value in the list
2. Name the type and operation, list only the arguments
3. Name the one argument that does not fit, as C# and TypeScript do

## Decision Outcome

Chosen option: "Name the type and operation, list only the arguments": `No overload for 'Number.clamp' matches arguments (String, Number)`.

### Consequences

- Good, because the message reads like the call that was written.
- Bad, because it still does not point at the one wrong argument.

### Confirmation

`Node<Number>.of("a")` reports `No overload for 'Node<Number>.of' matches arguments (String)`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
