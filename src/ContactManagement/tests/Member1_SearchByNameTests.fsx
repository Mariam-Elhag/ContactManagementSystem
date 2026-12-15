
#load "../Domain/Contact.fs"
#load "../Domain/ContactValidation.fs"
#load "../Application/ContactStore.fs"
#load "../Application/Features/AddContact.fs"
#load "../Application/Features/SearchByName.fs"

open System
open ContactManagement.Domain
open ContactManagement.Application
open ContactManagement.Application.Features

printfn "=== Member 3: Search By Name Tests ===\n"

// Setup: Create a store with test contacts
let initialStore = ContactStore.createEmptyStore ()

let details1 = { Name = "Ahmed Ehab"; Phone = "+20 100 111 1111"; Email = "ahmed@example.com" }
let details2 = { Name = "Ahmed Ali"; Phone = "+20 100 222 2222"; Email = "ali@example.com" }
let details3 = { Name = "Mohamed Hassan"; Phone = "+20 100 333 3333"; Email = "hassan@example.com" }
let details4 = { Name = "Mariam Ahmed"; Phone = "+20 100 444 4444"; Email = "mariam@example.com" }

// Add the first contact
let store1 =
    match AddContact.addContact details1 initialStore with
    | Ok newStore -> newStore
    | Error err -> failwithf "Failed to add Ahmed Ehab: %A" err

// Add the second contact
let store2 =
    match AddContact.addContact details2 store1 with
    | Ok newStore -> newStore
    | Error err -> failwithf "Failed to add Ahmed Ali: %A" err

// Add the third contact
let store3 =
    match AddContact.addContact details3 store2 with
    | Ok newStore -> newStore
    | Error err -> failwithf "Failed to add Mohamed Hassan: %A" err

// Add the fourth contact
let store =
    match AddContact.addContact details4 store3 with
    | Ok newStore -> newStore
    | Error err -> failwithf "Failed to add Mariam Ahmed: %A" err

printfn "Setup: Store contains %d contacts\n" (ContactStore.countContacts store)


// Test 1: Search by exact first name
printfn "Test 1: Search by Exact First Name (Ahmed)"
let results1 = SearchByName.searchByName "Ahmed" store
let count1 = List.length results1
printfn "  Found %d contacts:" count1
results1 |> List.iter (fun c -> printfn "    - %s" c.Name)
if count1 = 3 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 2: Search by last name
printfn "Test 2: Search by Last Name (Hassan)"
let results2 = SearchByName.searchByName "Hassan" store
let count2 = List.length results2
printfn "  Found %d contacts:" count2
results2 |> List.iter (fun c -> printfn "    - %s" c.Name)
if count2 = 1 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 3: Case-insensitive search
printfn "Test 3: Case-Insensitive Search (ahmed)"
let results3 = SearchByName.searchByName "ahmed" store
let count3 = List.length results3
printfn "  Found %d contacts:" count3
results3 |> List.iter (fun c -> printfn "    - %s" c.Name)
if count3 = 3 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 4: Uppercase search
printfn "Test 4: Uppercase Search (AHMED)"
let results4 = SearchByName.searchByName "AHMED" store
let count4 = List.length results4
printfn "  Found %d contacts:" count4
if count4 = 3 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 5: Partial name match
printfn "Test 5: Partial Name Match (eh)"
let results5 = SearchByName.searchByName "eh" store
let count5 = List.length results5
printfn "  Found %d contacts:" count5
results5 |> List.iter (fun c -> printfn "    - %s" c.Name)
if count5 = 1 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 6: No matching contacts
printfn "Test 6: No Matching Contacts"
let results6 = SearchByName.searchByName "Fatima" store
let count6 = List.length results6
printfn "  Found %d contacts" count6
if count6 = 0 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 7: Empty search query
printfn "Test 7: Empty Search Query"
let results7 = SearchByName.searchByName "" store
let count7 = List.length results7
printfn "  Found %d contacts" count7
if count7 = 0 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 8: Whitespace only query
printfn "Test 8: Whitespace Only Query"
let results8 = SearchByName.searchByName "   " store
let count8 = List.length results8
printfn "  Found %d contacts" count8
if count8 = 0 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 9: Search returns actual contact objects
printfn "Test 9: Search Returns Actual Contact Objects"
let results9 = SearchByName.searchByName "Mohamed" store
match results9 with
| [contact] ->
    printfn "  Retrieved contact: %s" contact.Name
    printfn "  Email: %s" contact.Email
    printfn "  Phone: %s" contact.Phone
    if contact.Name = "Mohamed Hassan" && contact.Email = "hassan@example.com" then
        printfn "  PASS\n"
    else
        printfn "  FAIL\n"
| _ ->
    printfn "  FAIL: Expected exactly one contact\n"


// Test 10: Original store unchanged
printfn "Test 10: Original Store Unchanged"
let originalCount = ContactStore.countContacts store
printfn "  Store still contains %d contacts" originalCount
if originalCount = 4 then printfn "  PASS\n" else printfn "  FAIL\n"


printfn "=== All Tests Completed ==="
