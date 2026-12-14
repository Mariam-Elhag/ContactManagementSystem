# Contact Management System

A functional F# application for managing contact information using immutable data structures and Windows Forms UI.

## Project Idea

A program to manage a list of contacts, including adding, searching, updating, and deleting contacts.

## Required Features

| Feature              | Status                  |
| -------------------- | ----------------------- |
| Add new contacts     | Implemented by Member 2 |
| Search by name       | Implemented by Member 3 |
| Search by phone      | Implemented by Member 4 |
| Edit contact details | Implemented by Member 5 |
| Delete contacts      | Implemented by Member 6 |
| Windows Forms UI     | Implemented by Member 7 |

## Technologies

- **Language:** F# (.NET 10 LTS)
- **UI Framework:** Windows Forms
- **Version Control:** Git & GitHub
- **Build Tool:** .NET CLI

## Project Architecture

### Domain Layer

- **Contact.fs** — Contact Record definition
- **ContactValidation.fs** — Pure validation functions
- **ContactStore.fs** — Immutable Map operations

### Application Layer (Features)

- **AddContact.fs** — Add new contact functionality
- **SearchByName.fs** — Search by name functionality
- **SearchByPhone.fs** — Search by phone functionality
- **UpdateContact.fs** — Update contact functionality
- **DeleteContact.fs** — Delete contact functionality

### Presentation Layer

- **MainForm.fs** — Windows Forms UI
- **Program.fs** — Application entry point

## Functional Programming Concepts

✓ Immutable data structures (Records, Maps)
✓ Pure functions (validation, operations)
✓ First-class functions (higher-order search)
✓ Pattern matching (error handling)
✓ Result and Option types (safe operations)

## Setup and Build

### Prerequisites

- .NET 10 SDK or later
- Git
- Visual Studio, VS Code, or any F# editor

### Build Steps

```powershell
# Restore NuGet packages
dotnet restore src/ContactManagement/ContactManagement.fsproj

# Build the project
dotnet build src/ContactManagement/ContactManagement.fsproj

# Run the application
dotnet run --project src/ContactManagement/ContactManagement.fsproj
```
