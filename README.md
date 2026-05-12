# Facade Design Pattern

The Facade pattern provides a unified interface to a set of interfaces in a subsystem. It defines a higher-level interface that makes the subsystem easier to use by:

- **Simplifying** complex systems with a single point of entry
- **Reducing dependencies** between client code and subsystems
- **Providing** a clear, focused API for common use cases
- **Coordinating** workflow across multiple components

## Benefits of the Facade Pattern

1. **Simplified Interface**: Client only needs one method call instead of managing multiple services
2. **Loose Coupling**: Client doesn't directly depend on subsystem implementations
3. **Centralized Logic**: Business workflow is coordinated in one place
4. **Easy to Maintain**: Changes to subsystems don't affect client code

## When to Use the Facade Pattern

- When you need to provide a simple interface to a complex subsystem
- When there are many dependencies between clients and implementation classes
- When you want to layer your subsystems
- When you need to simplify and unify a complex API

## My implementation

### Diagram
![Facade Pattern Diagram](diagram/facade-pattern.drawio.png)

