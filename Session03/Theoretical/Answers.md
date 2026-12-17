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

## Q2. Sealed Classes and Methods

### a) What is the purpose of the sealed keyword when applied to a class?

The `sealed` keyword prevents a class from being inherited by other classes. It is used to restrict inheritance and prevent further extension of a class.

Example:
```csharp
public sealed class Logger
{
    // Class members
}
```

### b) What is the difference between a sealed class and a sealed method?

- **Sealed Class:** Prevents other classes from inheriting from it.
- **Sealed Method:** Prevents derived classes from further overriding an inherited method.

A sealed method is declared using `sealed override` and must override a virtual or abstract method inherited from a base class.

Example:
```csharp
public class Base
{
    public virtual void Display()
    {
        Console.WriteLine("Base");
    }
}

public class Derived : Base
{
    public sealed override void Display()
    {
        Console.WriteLine("Derived");
    }
}
```

### c) Can a sealed method be overridden? Why?

No, a sealed method cannot be overridden by further derived classes because the `sealed` keyword explicitly prevents any additional overriding in the inheritance chain.

It ensures that the implementation provided by the class declaring the sealed override remains unchanged in its derived classes.