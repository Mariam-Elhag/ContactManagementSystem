namespace ContactManagement.Domain

open System

/// Represents a single contact in the system
type Contact = {
    Id: Guid
    Name: string
    Phone: string
    Email: string
}

/// Input record for contact details (without ID)
type ContactDetails = {
    Name: string
    Phone: string
    Email: string
}

/// Discriminated Union for contact operation errors
type ContactError =
    | InvalidName of string
    | InvalidPhone of string
    | InvalidEmail of string
    | ContactNotFound of string
    | ValidationError of string

/// Type alias for the immutable contact storage
type ContactMap = Map<Guid, Contact>