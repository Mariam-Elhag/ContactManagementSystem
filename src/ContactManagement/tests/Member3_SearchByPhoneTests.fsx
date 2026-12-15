
#load "../Domain/Contact.fs"
#load "../Domain/ContactValidation.fs"
#load "../Application/ContactStore.fs"
#load "../Application/Features/AddContact.fs"
#load "../Application/Features/SearchByPhone.fs"

open System
open ContactManagement.Domain
open ContactManagement.Application
open ContactManagement.Application.Features

printfn "=== Member 4: Search By Phone Tests ===\n"

// Setup: Create a store with test contacts
let initialStore = ContactStore.createEmptyStore ()

let details1 = { Name = "Ahmed Ehab"; Phone = "+20 100 123 4567"; Email = "ahmed@example.com" }
let details2 = { Name = "Ahmed Ali"; Phone = "+20 100 234 5678"; Email = "ali@example.com" }
let details3 = { Name = "Mohamed Hassan"; Phone = "+20 101 345 6789"; Email = "hassan@example.com" }
let details4 = { Name = "Mariam Ahmed"; Phone = "+966 50 456 7890"; Email = "mariam@example.com" }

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


// Test 1: Search by full phone number
printfn "Test 1: Search by Full Phone Number"
let results1 = SearchByPhone.searchByPhone "+20 100 123 4567" store
let count1 = List.length results1
printfn "  Found %d contact(s):" count1
results1 |> List.iter (fun c -> printfn "    - %s (%s)" c.Name c.Phone)
if count1 = 1 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 2: Search by partial phone number
printfn "Test 2: Search by Partial Phone Number"
let results2 = SearchByPhone.searchByPhone "100" store
let count2 = List.length results2
printfn "  Found %d contact(s):" count2
results2 |> List.iter (fun c -> printfn "    - %s (%s)" c.Name c.Phone)
if count2 = 2 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 3: Search with different formatting
printfn "Test 3: Search With Different Formatting"
let results3 = SearchByPhone.searchByPhone "20100123" store
let count3 = List.length results3
printfn "  Found %d contact(s):" count3
results3 |> List.iter (fun c -> printfn "    - %s (%s)" c.Name c.Phone)
if count3 = 1 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 4: Search ignoring formatting (dashes and spaces)
printfn "Test 4: Search Ignoring Formatting (Dashes and Spaces)"
let results4 = SearchByPhone.searchByPhone "20-100-123-4567" store
let count4 = List.length results4
printfn "  Found %d contact(s):" count4
if count4 = 1 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 5: Search with multiple formatting variations
printfn "Test 5: Search With Multiple Formatting Variations"
let results5 = SearchByPhone.searchByPhone "+20 (100) 123-4567" store
let count5 = List.length results5
printfn "  Found %d contact(s):" count5
if count5 = 1 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 6: No matching phone number
printfn "Test 6: No Matching Phone Number"
let results6 = SearchByPhone.searchByPhone "999 999 9999" store
let count6 = List.length results6
printfn "  Found %d contact(s)" count6
if count6 = 0 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 7: Empty search query
printfn "Test 7: Empty Search Query"
let results7 = SearchByPhone.searchByPhone "" store
let count7 = List.length results7
printfn "  Found %d contact(s)" count7
if count7 = 0 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 8: Whitespace only query
printfn "Test 8: Whitespace Only Query"
let results8 = SearchByPhone.searchByPhone "   " store
let count8 = List.length results8
printfn "  Found %d contact(s)" count8
if count8 = 0 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 9: Search with country code variations
printfn "Test 9: Search With Country Code Variations"
let results9a = SearchByPhone.searchByPhone "+966" store
let results9b = SearchByPhone.searchByPhone "966" store
let count9a = List.length results9a
let count9b = List.length results9b
printfn "  Found %d contact(s) with +966" count9a
printfn "  Found %d contact(s) with 966" count9b
if count9a = 1 && count9b = 1 then printfn "  PASS\n" else printfn "  FAIL\n"


// Test 10: Returns actual contact objects
printfn "Test 10: Returns Actual Contact Objects"
let results10 = SearchByPhone.searchByPhone "101" store
match results10 with
| [contact] ->
    printfn "  Retrieved contact: %s" contact.Name
    printfn "  Phone: %s" contact.Phone
    printfn "  Email: %s" contact.Email
    if contact.Name = "Mohamed Hassan" && contact.Phone = "+20 101 345 6789" then
        printfn "  PASS\n"
    else
        printfn "  FAIL\n"
| _ ->
    printfn "  FAIL: Expected exactly one contact\n"


printfn "=== All Tests Completed ==="
