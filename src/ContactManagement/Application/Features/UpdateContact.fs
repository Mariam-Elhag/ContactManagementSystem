module ContactManagement.Application.Features.UpdateContact

open System
open ContactManagement.Domain
open ContactManagement.Application

/// Updates an existing contact
/// Validates new contact details first
/// Returns Result with new ContactMap on success, or ContactError on failure
/// Original map is unchanged (immutability preserved)
let updateContact (contactId: Guid) (details: ContactDetails) (store: ContactMap) : Result<ContactMap, ContactError> =
    match ContactStore.getContactById contactId store with
    | Some existingContact ->
        ContactValidation.validateContactDetails details
        |> Result.bind (fun validatedDetails ->

            let updatedContact = {
                Id = existingContact.Id
                Name = validatedDetails.Name
                Phone = validatedDetails.Phone
                Email = validatedDetails.Email
            }

            match ContactStore.updateContactInStore contactId updatedContact store with
            | Some newStore -> Ok newStore
            | None -> Error(ValidationError "Failed to update contact in store")
        )

    | None ->
        Error(ContactNotFound (sprintf "Contact with ID %A not found" contactId))