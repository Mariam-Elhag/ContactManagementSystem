# Shared Function Contracts

This document defines the exact function signatures and behavior that Members 2–6 must implement.

All team members must follow these contracts exactly.

If a contract must change, the repository owner must coordinate the change before implementation begins.

## Domain Types (Member 1)

Defined in: `Domain/Contact.fs`

```fsharp
type Contact = {
    Id: Guid
    Name: string
    Phone: string
    Email: string
}

type ContactDetails = {
    Name: string
    Phone: string
    Email: string
}

type ContactError =
    | InvalidName of string
    | InvalidPhone of string
    | InvalidEmail of string
    | ContactNotFound of string
    | ValidationError of string

type ContactMap = Map<Guid, Contact>
```
