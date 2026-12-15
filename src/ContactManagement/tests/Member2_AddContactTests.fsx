#load "../Domain/Contact.fs"
#load "../Domain/ContactValidation.fs"
#load "../Application/ContactStore.fs"
#load "../Application/Features/AddContact.fs"

open System
open ContactManagement.Domain
open ContactManagement.Application
open ContactManagement.Application.Features

printfn "=== Member 2: Add Contact Tests ===\n"

// Test 1: Add a valid contact
printfn "Test 1: Add Valid Contact"
let store = ContactStore.createEmptyStore ()
let details = {
    Name = "Ahmed Ehab"
    Phone = "+20 100 123 4567"
    Email = "ahmed@example.com"
}
let result1 = AddContact.addContact details store
match result1 with
| Ok newStore ->
    let count = ContactStore.countContacts newStore
    printfn "  Contact added successfully"
    printfn "  Store now contains %d contacts" count
    if count = 1 then printfn "  PASS\n" else printfn "  FAIL\n"
| Error err ->
    printfn "  FAIL: %A\n" err

// Test 2: Add multiple contacts
printfn "Test 2: Add Multiple Contacts"
let details2 = {
    Name = "Mariam Youssef"
    Phone = "+20 100 234 5678"
    Email = "mariam@example.com"
}
match result1 with
| Ok store1 ->
    let result2 = AddContact.addContact details2 store1
    match result2 with
    | Ok store2 ->
        let count = ContactStore.countContacts store2
        printfn "  Second contact added"
        printfn "  Store now contains %d contacts" count
        if count = 2 then printfn "  PASS\n" else printfn "  FAIL\n"
    | Error err ->
        printfn "  FAIL: %A\n" err
| Error err ->
    printfn "  FAIL: %A\n" err

// Test 3: Reject empty name
printfn "Test 3: Reject Empty Name"
let badDetails1 = {
    Name = ""
    Phone = "+20 100 123 4567"
    Email = "test@example.com"
}
let result3 = AddContact.addContact badDetails1 store
match result3 with
| Ok _ ->
    printfn "  FAIL: Should have rejected empty name\n"
| Error(InvalidName msg) ->
    printfn "  Correctly rejected: %s" msg
    printfn "  PASS\n"
| Error err ->
    printfn "  FAIL: Wrong error - %A\n" err

// Test 4: Reject empty phone
printfn "Test 4: Reject Empty Phone"
let badDetails2 = {
    Name = "Test User"
    Phone = ""
    Email = "test@example.com"
}
let result4 = AddContact.addContact badDetails2 store
match result4 with
| Ok _ ->
    printfn "  FAIL: Should have rejected empty phone\n"
| Error(InvalidPhone msg) ->
    printfn "  Correctly rejected: %s" msg
    printfn "  PASS\n"
| Error err ->
    printfn "  FAIL: Wrong error - %A\n" err

// Test 5: Reject empty email
printfn "Test 5: Reject Empty Email"
let badDetails3 = {
    Name = "Test User"
    Phone = "+20 100 123 4567"
    Email = ""
}
let result5 = AddContact.addContact badDetails3 store
match result5 with
| Ok _ ->
    printfn "  FAIL: Should have rejected empty email\n"
| Error(InvalidEmail msg) ->
    printfn "  Correctly rejected: %s" msg
    printfn "  PASS\n"
| Error err ->
    printfn "  FAIL: Wrong error - %A\n" err

// Test 6: Reject invalid email format
printfn "Test 6: Reject Invalid Email Format"
let badDetails4 = {
    Name = "Test User"
    Phone = "+20 100 123 4567"
    Email = "invalid-email"
}
let result6 = AddContact.addContact badDetails4 store
match result6 with
| Ok _ ->
    printfn "  FAIL: Should have rejected invalid email\n"
| Error(InvalidEmail msg) ->
    printfn "  Correctly rejected: %s" msg
    printfn "  PASS\n"
| Error err ->
    printfn "  FAIL: Wrong error - %A\n" err

// Test 7: Verify original store unchanged
printfn "Test 7: Verify Original Store Unchanged"
let originalCount = ContactStore.countContacts store
printfn "  Original store still has %d contacts" originalCount
if originalCount = 0 then
    printfn "  PASS: Original store unchanged\n"
else
    printfn "  FAIL: Original store was modified\n"

// Test 8: Each added contact has unique ID
printfn "Test 8: Each Added Contact Has Unique ID"
let store8 = ContactStore.createEmptyStore ()
let details8a = {
    Name = "Contact A"
    Phone = "+20 100 111 1111"
    Email = "a@example.com"
}
let details8b = {
    Name = "Contact B"
    Phone = "+20 100 222 2222"
    Email = "b@example.com"
}
match AddContact.addContact details8a store8 with
| Ok store8a ->
    match AddContact.addContact details8b store8a with
    | Ok store8b ->
        let allContacts = ContactStore.getAllContacts store8b
        let ids = allContacts |> List.map (fun c -> c.Id)
        let uniqueIds = ids |> List.distinct
        if List.length ids = List.length uniqueIds && List.length ids = 2 then
            printfn "  Both contacts have unique IDs"
            printfn "  PASS\n"
        else
            printfn "  FAIL: IDs are not unique\n"
    | Error err ->
        printfn "  FAIL: %A\n" err
| Error err ->
    printfn "  FAIL: %A\n" err

printfn "=== All Tests Completed ==="