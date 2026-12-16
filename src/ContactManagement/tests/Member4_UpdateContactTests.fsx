
#load "../Domain/Contact.fs"
#load "../Domain/ContactValidation.fs"
#load "../Application/ContactStore.fs"
#load "../Application/Features/AddContact.fs"
#load "../Application/Features/UpdateContact.fs"

open System
open ContactManagement.Domain
open ContactManagement.Application
open ContactManagement.Application.Features

printfn "=== Member 5: Update Contact Tests ===\n"

// Setup: Create a store with test contacts
let initialStore = ContactStore.createEmptyStore ()

let details1 = { Name = "Ahmed Ehab"; Phone = "+20 100 123 4567"; Email = "ahmed@example.com" }
let details2 = { Name = "Mariam Youssef"; Phone = "+20 100 234 5678"; Email = "mariam@example.com" }

// Helper: Add a contact and retrieve its ID using its name
let addContactAndGetId details name currentStore =
    match AddContact.addContact details currentStore with
    | Ok newStore ->
        match ContactStore.getAllContacts newStore
              |> List.tryFind (fun c -> c.Name = name) with
        | Some contact -> (newStore, contact.Id)
        | None -> failwithf "Contact %s was added but could not be found" name
    | Error err ->
        failwithf "Failed to add contact %s: %A" name err

// Add the two test contacts
let store1, contactId1 =
    addContactAndGetId details1 "Ahmed Ehab" initialStore

let store, contactId2 =
    addContactAndGetId details2 "Mariam Youssef" store1

printfn "Setup: Store contains %d contacts\n" (ContactStore.countContacts store)


// Test 1: Update contact name
printfn "Test 1: Update Contact Name"
let newDetails1 = { Name = "Ahmed Ibrahim"; Phone = "+20 100 123 4567"; Email = "ahmed@example.com" }
let result1 = UpdateContact.updateContact contactId1 newDetails1 store
match result1 with
| Ok newStore ->
    match ContactStore.getContactById contactId1 newStore with
    | Some contact ->
        printfn "  Updated name to: %s" contact.Name
        if contact.Name = "Ahmed Ibrahim" then printfn "  PASS\n" else printfn "  FAIL\n"
    | None -> printfn "  FAIL: Contact not found after update\n"
| Error err -> printfn "  FAIL: %A\n" err


// Test 2: Update contact phone
printfn "Test 2: Update Contact Phone"
let newDetails2 = { Name = "Ahmed Ehab"; Phone = "+20 100 999 9999"; Email = "ahmed@example.com" }
let result2 = UpdateContact.updateContact contactId1 newDetails2 store
match result2 with
| Ok newStore ->
    match ContactStore.getContactById contactId1 newStore with
    | Some contact ->
        printfn "  Updated phone to: %s" contact.Phone
        if contact.Phone = "+20 100 999 9999" then printfn "  PASS\n" else printfn "  FAIL\n"
    | None -> printfn "  FAIL: Contact not found after update\n"
| Error err -> printfn "  FAIL: %A\n" err


// Test 3: Update contact email
printfn "Test 3: Update Contact Email"
let newDetails3 = { Name = "Ahmed Ehab"; Phone = "+20 100 123 4567"; Email = "newemail@example.com" }
let result3 = UpdateContact.updateContact contactId1 newDetails3 store
match result3 with
| Ok newStore ->
    match ContactStore.getContactById contactId1 newStore with
    | Some contact ->
        printfn "  Updated email to: %s" contact.Email
        if contact.Email = "newemail@example.com" then printfn "  PASS\n" else printfn "  FAIL\n"
    | None -> printfn "  FAIL: Contact not found after update\n"
| Error err -> printfn "  FAIL: %A\n" err


// Test 4: Update multiple fields at once
printfn "Test 4: Update Multiple Fields At Once"
let newDetails4 = { Name = "Ahmed Updated"; Phone = "+20 100 777 7777"; Email = "updated@example.com" }
let result4 = UpdateContact.updateContact contactId1 newDetails4 store
match result4 with
| Ok newStore ->
    match ContactStore.getContactById contactId1 newStore with
    | Some contact ->
        printfn "  Name: %s" contact.Name
        printfn "  Phone: %s" contact.Phone
        printfn "  Email: %s" contact.Email
        if contact.Name = "Ahmed Updated" &&
           contact.Phone = "+20 100 777 7777" &&
           contact.Email = "updated@example.com" then
            printfn "  PASS\n"
        else
            printfn "  FAIL\n"
    | None -> printfn "  FAIL: Contact not found after update\n"
| Error err -> printfn "  FAIL: %A\n" err


// Test 5: Reject update with invalid name
printfn "Test 5: Reject Update With Invalid Name"
let badDetails1 = { Name = ""; Phone = "+20 100 123 4567"; Email = "ahmed@example.com" }
let result5 = UpdateContact.updateContact contactId1 badDetails1 store
match result5 with
| Ok _ -> printfn "  FAIL: Should have rejected invalid name\n"
| Error(InvalidName msg) ->
    printfn "  Correctly rejected: %s\n" msg
    printfn "  PASS\n"
| Error err -> printfn "  FAIL: Wrong error - %A\n" err


// Test 6: Reject update with invalid phone
printfn "Test 6: Reject Update With Invalid Phone"
let badDetails2 = { Name = "Ahmed Ehab"; Phone = ""; Email = "ahmed@example.com" }
let result6 = UpdateContact.updateContact contactId1 badDetails2 store
match result6 with
| Ok _ -> printfn "  FAIL: Should have rejected invalid phone\n"
| Error(InvalidPhone msg) ->
    printfn "  Correctly rejected: %s\n" msg
    printfn "  PASS\n"
| Error err -> printfn "  FAIL: Wrong error - %A\n" err


// Test 7: Reject update with invalid email
printfn "Test 7: Reject Update With Invalid Email"
let badDetails3 = { Name = "Ahmed Ehab"; Phone = "+20 100 123 4567"; Email = "invalid-email" }
let result7 = UpdateContact.updateContact contactId1 badDetails3 store
match result7 with
| Ok _ -> printfn "  FAIL: Should have rejected invalid email\n"
| Error(InvalidEmail msg) ->
    printfn "  Correctly rejected: %s\n" msg
    printfn "  PASS\n"
| Error err -> printfn "  FAIL: Wrong error - %A\n" err


// Test 8: Reject update for non-existent contact
printfn "Test 8: Reject Update For Non-Existent Contact"
let fakeId = Guid.NewGuid()
let newDetails8 = { Name = "Test"; Phone = "+20 100 123 4567"; Email = "test@example.com" }
let result8 = UpdateContact.updateContact fakeId newDetails8 store
match result8 with
| Ok _ -> printfn "  FAIL: Should have rejected non-existent contact\n"
| Error(ContactNotFound msg) ->
    printfn "  Correctly rejected: %s\n" msg
    printfn "  PASS\n"
| Error err -> printfn "  FAIL: Wrong error - %A\n" err


// Test 9: Verify contact ID unchanged after update
printfn "Test 9: Verify Contact ID Unchanged After Update"
let newDetails9 = { Name = "New Name"; Phone = "+20 100 888 8888"; Email = "new@example.com" }
match UpdateContact.updateContact contactId1 newDetails9 store with
| Ok newStore ->
    match ContactStore.getContactById contactId1 newStore with
    | Some contact ->
        printfn "  Contact ID: %A" contact.Id
        if contact.Id = contactId1 then
            printfn "  PASS: ID unchanged\n"
        else
            printfn "  FAIL: ID was changed\n"
    | None -> printfn "  FAIL: Contact not found\n"
| Error err -> printfn "  FAIL: %A\n" err


// Test 10: Verify original store unchanged (immutability)
printfn "Test 10: Verify Original Store Unchanged (Immutability)"
let newDetails10 = { Name = "Immutable Test"; Phone = "+20 100 666 6666"; Email = "immutable@example.com" }
match UpdateContact.updateContact contactId1 newDetails10 store with
| Ok newStore ->
    match ContactStore.getContactById contactId1 store with
    | Some originalContact ->
        match ContactStore.getContactById contactId1 newStore with
        | Some updatedContact ->
            printfn "  Original: %s" originalContact.Name
            printfn "  Updated: %s" updatedContact.Name
            if originalContact.Name <> updatedContact.Name then
                printfn "  PASS: Original store unchanged\n"
            else
                printfn "  FAIL: Original store was modified\n"
        | None -> printfn "  FAIL: Updated contact not found\n"
    | None -> printfn "  FAIL: Original contact not found\n"
| Error err -> printfn "  FAIL: %A\n" err


printfn "=== All Tests Completed ==="
