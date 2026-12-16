module ContactManagement.Application.Features.DeleteContact

open System
open ContactManagement.Domain
open ContactManagement.Application

/// Deletes a contact from the store
let deleteContact (contactId: Guid) (store: ContactMap) : Result<ContactMap, ContactError> =
    match ContactStore.getContactById contactId store with
    | Some _ ->
        match ContactStore.removeContactFromStore contactId store with
        | Some newStore -> Ok newStore
        | None -> Error(ValidationError "Failed to delete contact from store")
    | None ->
        Error(ContactNotFound (sprintf "Contact with ID %A not found" contactId))
