module ContactManagement.Application.ContactStore

open System
open ContactManagement.Domain

/// Creates an empty contact map
let createEmptyStore () : ContactMap =
    Map.empty

/// Creates a new contact with generated ID and stores it
let createContact (details: ContactDetails) (store: ContactMap) : Contact * ContactMap =
    let id = Guid.NewGuid()
    let contact = {
        Id = id
        Name = details.Name
        Phone = details.Phone
        Email = details.Email
    }
    let newStore = store.Add(id, contact)
    (contact, newStore)

/// Retrieves a contact by ID
let getContactById (id: Guid) (store: ContactMap) : Contact option =
    store.TryFind(id)

/// Gets all contacts as a list
let getAllContacts (store: ContactMap) : Contact list =
    store
    |> Map.toList
    |> List.map snd

/// Counts total contacts
let countContacts (store: ContactMap) : int =
    Map.count store

/// Updates a contact in the store (returns new store)
let updateContactInStore (id: Guid) (updatedContact: Contact) (store: ContactMap) : ContactMap option =
    if Map.containsKey id store then
        store.Remove(id).Add(id, updatedContact) |> Some
    else
        None

/// Removes a contact from the store (returns new store)
let removeContactFromStore (id: Guid) (store: ContactMap) : ContactMap option =
    if Map.containsKey id store then
        store.Remove(id) |> Some
    else
        None

/// Checks if a contact exists
let contactExists (id: Guid) (store: ContactMap) : bool =
    Map.containsKey id store