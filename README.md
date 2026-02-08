# Student Management Project (C#) Practice on Property and Inhertence and Encapsulation

## Overview
A simple C# console project to practice **OOP concepts**:

- Classes & Inheritance
- Properties (`get` / `set`)
- Encapsulation & Validation
- Constructors

This project is designed for beginners to understand how **OOP works in C#** and how to implement **validation** in properties.

---

## Classes

### Person
Base class with:

- `Name` (cannot be empty)
- `Id` (read-only)
- `Address`
- `Age` (>0, defaults to 1 if invalid)
- `FullName` (optional placeholder)

**Constructor:** Initializes Name, Id, Address, and Age.

---

### Student
Inherits `Person` and adds:

- `Grade` (0 to 4)

**Constructor:** Initializes all inherited properties plus Grade.  
Validation ensures that invalid grades are rejected.

---

## Example Output

```text
Welcome: Gamal
------------------------------------------------------
Khaled    -- name updated
1
cairo
Grade must be Greater than 0 and less than or equal 4
29
------------------------------------------------------
Welcome: Ali
Ali
2
alex
3.9
25
## Explanation

- `s1` initially had a grade of `-5`, so validation printed a message and did not store the invalid value.
- Name was updated from `"Gamal"` to `"Khaled"`.
- `s2` has valid properties, so all values print correctly.

---

## How to Run

1. Open the project in **Visual Studio** or **VS Code**.
2. Build the solution.
3. Run the program and observe the console output.

---

## Key Concepts Practiced

- **Encapsulation**: private fields with public properties for controlled access  
- **Inheritance**: `Student` class reuses code from `Person`  
- **Property Validation**: ensures `Name`, `Age`, and `Grade` are valid  
- **Constructors**: simplify object initialization

