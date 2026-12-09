# chubb-repo
This is my Chubb repository for .NET

## Design Patterns

Design patterns are proven, reusable solutions to common software design problems. They are not code; they are general templates or guidelines for designing better, maintainable, and scalable software.

### Benefits

- Solve common design problems.
- Improve code reusability and maintainability.
- Make systems more flexible and extensible.
- Promote good design practices.

### Classification

- **Creational** — object creation (for example, Singleton, Factory, Builder).
- **Structural** — composition of classes and objects (for example, Adapter, Decorator, Facade).
- **Behavioral** — communication between objects (for example, Observer, Strategy, Command).

### Three Common Design Patterns

#### 1. Singleton (Creational)

Ensures that only one instance of a class exists in the system and provides a global point of access to it.

```java
class Singleton {
    private static Singleton instance;
    private Singleton() {}

    public static Singleton getInstance() {
        if (instance == null) {
            instance = new Singleton();
        }
        return instance;
    }
}
```

**Use cases:** logging, configuration, database connection pools, and cache managers.

#### 2. Factory Method (Creational)

Defines an interface for creating objects but lets subclasses decide which class to instantiate.

```java
interface Payment {
    void pay();
}

class CardPayment implements Payment {
    public void pay() { /* process card payment */ }
}

class UpiPayment implements Payment {
    public void pay() { /* process UPI payment */ }
}

class PaymentFactory {
    static Payment create(String type) {
        return type.equals("card") ? new CardPayment() : new UpiPayment();
    }
}
```

**Use cases:** creating objects based on conditions, different payment methods, and file parsers.

#### 3. Observer (Behavioral)

Defines a one-to-many dependency between objects so that when one object (the subject) changes state, all dependent objects (observers) are notified automatically.

```java
interface Observer {
    void update();
}

class Subject {
    private List<Observer> observers = new ArrayList<>();

    void add(Observer observer) {
        observers.add(observer);
    }

    void notifyObservers() {
        for (Observer observer : observers) {
            observer.update();
        }
    }
}
```

**Use cases:** event handling, real-time notifications, GUI systems, and stock price updates.

**Key takeaway:** Design patterns provide reusable, well-tested solutions to common design problems and help build flexible, maintainable, and scalable software.
