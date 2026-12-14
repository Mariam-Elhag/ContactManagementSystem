module ContactManagement.Domain.ContactValidation

open System
open ContactManagement.Domain

/// Validates a name
let validateName (name: string) : Result<string, ContactError> =
    let trimmed = name.Trim()
    if String.IsNullOrWhiteSpace(trimmed) then
        Error(InvalidName "Name cannot be empty")
    elif trimmed.Length < 2 then
        Error(InvalidName "Name must be at least 2 characters")
    elif trimmed.Length > 100 then
        Error(InvalidName "Name must not exceed 100 characters")
    else
        Ok trimmed

/// Validates a phone number
let validatePhone (phone: string) : Result<string, ContactError> =
    let trimmed = phone.Trim()
    if String.IsNullOrWhiteSpace(trimmed) then
        Error(InvalidPhone "Phone number cannot be empty")
    elif trimmed.Length < 7 then
        Error(InvalidPhone "Phone number must be at least 7 characters")
    elif trimmed.Length > 20 then
        Error(InvalidPhone "Phone number must not exceed 20 characters")
    else
        let digitCount = trimmed |> Seq.filter Char.IsDigit |> Seq.length
        if digitCount < 5 then
            Error(InvalidPhone "Phone number must contain at least 5 digits")
        else
            Ok trimmed

/// Validates an email address
let validateEmail (email: string) : Result<string, ContactError> =
    let trimmed = email.Trim()
    if String.IsNullOrWhiteSpace(trimmed) then
        Error(InvalidEmail "Email cannot be empty")
    elif trimmed.Length > 100 then
        Error(InvalidEmail "Email must not exceed 100 characters")
    elif not (trimmed.Contains("@")) then
        Error(InvalidEmail "Email must contain @ symbol")
    elif not (trimmed.Contains(".")) then
        Error(InvalidEmail "Email must contain a domain")
    else
        let parts = trimmed.Split('@')
        if parts.Length <> 2 then
            Error(InvalidEmail "Email format is invalid")
        elif String.IsNullOrWhiteSpace(parts.[0]) then
            Error(InvalidEmail "Email local part cannot be empty")
        elif String.IsNullOrWhiteSpace(parts.[1]) then
            Error(InvalidEmail "Email domain cannot be empty")
        else
            Ok trimmed

/// Validates all contact details together
let validateContactDetails (details: ContactDetails) : Result<ContactDetails, ContactError> =
    validateName details.Name
    |> Result.bind (fun validatedName ->
        validatePhone details.Phone
        |> Result.bind (fun validatedPhone ->
            validateEmail details.Email
            |> Result.map (fun validatedEmail ->
                {
                    Name = validatedName
                    Phone = validatedPhone
                    Email = validatedEmail
                }
            )
        )
    )