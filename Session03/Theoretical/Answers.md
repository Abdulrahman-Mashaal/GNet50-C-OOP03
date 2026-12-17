# Part 01 — Theoretical Questions

## Q1. Overloading, Overriding, and Binding

### a) What is the difference between Method Overloading and Method Overriding?

**Method Overloading:**
Method Overloading occurs when multiple methods in the same class have the same name but different parameter lists (number, types, or order of parameters). It is an example of compile-time polymorphism.

**Method Overriding:**
Method Overriding occurs when a derived class provides a new implementation of a virtual or abstract method inherited from its base class. It is an example of runtime polymorphism.

**Key Difference:** Overloading depends on different method parameters, while overriding depends on inheritance and provides a different implementation of an existing method.

### b) What is the difference between Static Binding and Dynamic Binding?

**Static Binding (Early Binding):**
The method call is resolved at compile time based on the reference or variable type. It is commonly used with method overloading and method hiding.

**Dynamic Binding (Late Binding):**
The method implementation is determined at runtime based on the actual object type in memory. It is used with method overriding.

**Key Difference:** Static Binding is resolved at compile time, whereas Dynamic Binding is resolved at runtime.

---