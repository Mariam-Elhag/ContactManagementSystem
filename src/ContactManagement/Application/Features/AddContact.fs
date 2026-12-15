module ContactManagement.Application.Features.AddContact

open System
open ContactManagement.Domain
open ContactManagement.Application

/// Adds a new contact to the store
/// Validates contact details first
/// Returns Result with new ContactMap on success, or ContactError on failure
let addContact (details: ContactDetails) (store: ContactMap) : Result<ContactMap, ContactError> =
    ContactValidation.validateContactDetails details
    |> Result.map (fun validatedDetails ->
        let (_, newStore) = ContactStore.createContact validatedDetails store
        newStore
    )