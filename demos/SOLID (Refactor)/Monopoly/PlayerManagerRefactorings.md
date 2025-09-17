# Making `PlayerManager` SOLID

This document outlines high-level steps to refactor the `PlayerManager` class so it adheres to the SOLID principles.

---

## ✅ Steps to Make `PlayerManager` SOLID

### 1. Single Responsibility Principle (SRP)
- **Problem:** `PlayerManager` manages players, money, properties, dice rolls, game rules, and console output.  
- **Fix (split responsibilities):**
  - `Player` → Holds player state (name, money, properties).  
  - `Bank` → Handles money transactions.  
  - `PropertyManager` → Manages property ownership.  
  - `TurnService` → Encapsulates turn logic (what happens when a player rolls).  
  - `OutputService` → Handles logging/printing (console, file, UI, etc.).  
  - `PlayerManager` → Coordinates these components, but doesn’t do everything itself.  

---

### 2. Open/Closed Principle (OCP)
- **Problem:** Hardcoded rules (e.g., always giving $200 on even rolls, always Boardwalk on odd).  
- **Fix (make extensible):**
  - Define an `IRule` interface (e.g., `Apply(Player player, int roll)`).  
  - Implement concrete rules (`EvenRollGivesMoneyRule`, `OddRollGivesBoardwalkRule`, `WinConditionRule`).  
  - `TurnService` takes a collection of `IRule`s and applies them → adding new rules means new classes, not modifying `PlayerManager`.

---

### 3. Liskov Substitution Principle (LSP)
- **Problem:** Currently not applicable since no hierarchy, but you might introduce subclasses later (e.g., `SpecialDie`, `LoadedDie`).  
- **Fix (design for substitutability):**
  - If you create subclasses of `Die`, ensure they can be swapped in without breaking `IDie` expectations.

---

### 4. Interface Segregation Principle (ISP)
- **Problem:** One “God class” does everything.  
- **Fix (define small interfaces):**
  - `IDie` → `int Roll()`.  
  - `IBank` → `void Credit(Player, int amount)`, `void Debit(Player, int amount)`.  
  - `IPropertyManager` → `void AssignProperty(Player, string property)`.  
  - `IOutput` → `void Write(string message)`.  
  - Each consumer depends only on what it actually needs.

---

### 5. Dependency Inversion Principle (DIP)
- **Problem:** `PlayerManager` depends directly on `Die` and `Console`.  
- **Fix (invert dependencies):**
  - Depend on abstractions (`IDie`, `IOutput`) instead of concrete classes.  
  - Provide implementations (`RandomDie`, `ConsoleOutput`) via dependency injection (constructor injection or IoC container).  
  - Tests can substitute mocks/stubs for full control.

---

## 🎯 End Result
- `PlayerManager` becomes a **coordinator** instead of a “God class.”  
- Each responsibility (money, properties, dice, output) lives in its own class.  
- Rules can be added without modifying existing code.  
- Dependencies can be mocked in tests, making everything deterministic.