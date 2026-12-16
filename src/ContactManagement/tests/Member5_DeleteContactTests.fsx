
#load "../Domain/Contact.fs"
#load "../Domain/ContactValidation.fs"
#load "../Application/ContactStore.fs"
#load "../Application/Features/AddContact.fs"
#load "../Application/Features/DeleteContact.fs"

open System
open ContactManagement.Domain
open ContactManagement.Application
open ContactManagement.Application.Features

printfn "=== Member 6: Delete Contact Tests ===\n"

// Setup: Create a store with test contacts
let initialStore = ContactStore.createEmptyStore ()

let details1 = { Name = "Ahmed Ehab"; Phone = "+20 100 123 4567"; Email = "ahmed@example.com" }
let details2 = { Name = "Mariam Youssef"; Phone = "+20 100 234 5678"; Email = "mariam@example.com" }
let details3 = { Name = "Mohamed Hassan"; Phone = "+20 100 345 6789"; Email = "hassan@example.com" }

// Helper: Add a contact and retrieve its ID using its name
let addContactAndGetId details name store =
    match AddContact.addContact details store with
    | Ok newStore ->
        match ContactStore.getAllContacts newStore
              |> List.tryFind (fun c -> c.Name = name) with
        | Some contact -> (newStore, contact.Id)
        | None -> failwithf "Contact %s was added but could not be found" name
    | Error err ->
        failwithf "Failed to add contact %s: %A" name err

// Add the three test contacts
let store1, contactId1 =
    addContactAndGetId details1 "Ahmed Ehab" initialStore

let store2, contactId2 =
    addContactAndGetId details2 "Mariam Youssef" store1

let store, contactId3 =
    addContactAndGetId details3 "Mohamed Hassan" store2

printfn "Setup: Store contains %d contacts\n" (ContactStore.countContacts store)


// Test 1: Delete an existing contact
printfn "Test 1: Delete An Existing Contact"
let result1 = DeleteContact.deleteContact contactId1 store
match result1 with
| Ok newStore ->
    let count = ContactStore.countContacts newStore
    printfn "  After deletion, store contains %d contacts" count
    if count = 2 then printfn "  PASS\n" else printfn "  FAIL\n"
| Error err -> printfn "  FAIL: %A\n" err


// Test 2: Verify deleted contact no longer exists
printfn "Test 2: Verify Deleted Contact No Longer Exists"
match DeleteContact.deleteContact contactId1 store with
| Ok newStore ->
    match ContactStore.getContactById contactId1 newStore with
    | Some _ -> printfn "  FAIL: Deleted contact still exists\n"
    | None ->
        printfn "  Deleted contact not found (correct)"
        printfn "  PASS\n"
| Error err -> printfn "  FAIL: %A\n" err


// Test 3: Delete from store with multiple contacts
printfn "Test 3: Delete From Store With Multiple Contacts"
match DeleteContact.deleteContact contactId2 store with
| Ok newStore ->
    let count = ContactStore.countContacts newStore
    let contact1Exists = ContactStore.contactExists contactId1 newStore
    let contact3Exists = ContactStore.contactExists contactId3 newStore

    printfn "  Deleted contact 2"
    printfn "  Store now contains %d contacts" count
    printfn "  Contact 1 still exists: %b" contact1Exists
    printfn "  Contact 3 still exists: %b" contact3Exists

    if count = 2 && contact1Exists && contact3Exists then
        printfn "  PASS\n"
    else
        printfn "  FAIL\n"
| Error err -> printfn "  FAIL: %A\n" err


// Test 4: Reject deletion of non-existent contact
printfn "Test 4: Reject Deletion Of Non-Existent Contact"
let fakeId = Guid.NewGuid()
let result4 = DeleteContact.deleteContact fakeId store
match result4 with
| Ok _ -> printfn "  FAIL: Should have rejected non-existent contact\n"
| Error(ContactNotFound msg) ->
    printfn "  Correctly rejected: %s" msg
    printfn "  PASS\n"
| Error err -> printfn "  FAIL: Wrong error - %A\n" err


// Test 5: Delete all contacts one by one
printfn "Test 5: Delete All Contacts One By One"
let emptyStoreResult =
    match DeleteContact.deleteContact contactId1 store with
    | Ok s1 ->
        match DeleteContact.deleteContact contactId2 s1 with
        | Ok s2 ->
            match DeleteContact.deleteContact contactId3 s2 with
            | Ok s3 -> Some s3
            | Error _ -> None
        | Error _ -> None
    | Error _ -> None

match emptyStoreResult with
| Some emptyStore ->
    let count = ContactStore.countContacts emptyStore
    printfn "  After deleting all contacts, store contains %d contacts" count
    if count = 0 then printfn "  PASS\n" else printfn "  FAIL\n"
| None -> printfn "  FAIL: Deletion sequence failed\n"


// Test 6: Verify original store unchanged (immutability)
printfn "Test 6: Verify Original Store Unchanged (Immutability)"
let originalCount = ContactStore.countContacts store
match DeleteContact.deleteContact contactId1 store with
| Ok newStore ->
    let newCount = ContactStore.countContacts newStore
    let originalCountAfter = ContactStore.countContacts store

    printfn "  Original store before: %d contacts" originalCount
    printfn "  Original store after: %d contacts" originalCountAfter
    printfn "  New store: %d contacts" newCount

    if originalCount = originalCountAfter && newCount < originalCount then
        printfn "  PASS: Original store unchanged\n"
    else
        printfn "  FAIL: Original store was modified\n"
| Error err -> printfn "  FAIL: %A\n" err


// Test 7: Delete middle contact from list
printfn "Test 7: Delete Middle Contact From List"
match DeleteContact.deleteContact contactId2 store with
| Ok newStore ->
    let contact1 = ContactStore.getContactById contactId1 newStore
    let contact2 = ContactStore.getContactById contactId2 newStore
    let contact3 = ContactStore.getContactById contactId3 newStore

    let contact1Exists = match contact1 with Some _ -> true | None -> false
    let contact2Exists = match contact2 with Some _ -> true | None -> false
    let contact3Exists = match contact3 with Some _ -> true | None -> false

    printfn "  Contact 1 exists: %b" contact1Exists
    printfn "  Contact 2 exists: %b" contact2Exists
    printfn "  Contact 3 exists: %b" contact3Exists

    if contact1Exists && not contact2Exists && contact3Exists then
        printfn "  PASS\n"
    else
        printfn "  FAIL\n"
| Error err -> printfn "  FAIL: %A\n" err


// Test 8: Retrieve deleted contact returns None
printfn "Test 8: Retrieve Deleted Contact Returns None"
match DeleteContact.deleteContact contactId1 store with
| Ok newStore ->
    let retrieved = ContactStore.getContactById contactId1 newStore
    match retrieved with
    | Some _ -> printfn "  FAIL: Contact should not exist\n"
    | None ->
        printfn "  Correctly returned None"
        printfn "  PASS\n"
| Error err -> printfn "  FAIL: %A\n" err


// Test 9: contactExists returns false for deleted contact
printfn "Test 9: ContactExists Returns False For Deleted Contact"
match DeleteContact.deleteContact contactId1 store with
| Ok newStore ->
    let exists = ContactStore.contactExists contactId1 newStore
    printfn "  Deleted contact exists: %b" exists
    if not exists then printfn "  PASS\n" else printfn "  FAIL\n"
| Error err -> printfn "  FAIL: %A\n" err


// Test 10: Delete returns new map with correct contact list
printfn "Test 10: Delete Returns New Map With Correct Contact List"
match DeleteContact.deleteContact contactId2 store with
| Ok newStore ->
    let allContacts = ContactStore.getAllContacts newStore
    let names = allContacts |> List.map (fun c -> c.Name)

    printfn "  Remaining contacts:"
    names |> List.iter (fun name -> printfn "    - %s" name)

    if List.length names = 2 &&
       not (List.exists (fun n -> n = "Mariam Youssef") names) then
        printfn "  PASS\n"
    else
        printfn "  FAIL\n"
| Error err -> printfn "  FAIL: %A\n" err


printfn "=== All Tests Completed ==="
