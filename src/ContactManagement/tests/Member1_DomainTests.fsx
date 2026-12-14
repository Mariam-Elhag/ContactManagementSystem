#load "../Domain/Contact.fs"
#load "../Domain/ContactValidation.fs"
#load "../Application/ContactStore.fs"

open System
open ContactManagement.Domain
open ContactManagement.Application

printfn "=== Member 1: Domain Layer Tests ===\n"

// Test 1: Create a contact record
printfn "Test 1: Create Contact Record"
let contact1 = {
    Id = Guid.NewGuid()
    Name = "Ahmed Ehab"
    Phone = "+20 100 123 4567"
    Email = "ahmed@example.com"
}
printfn "  Created: %s (%s)" contact1.Name contact1.Email
printfn "  PASS\n"

// Test 2: Validate a good name
printfn "Test 2: Validate Good Name"
let validName = ContactValidation.validateName "Ahmed Ehab"
match validName with
| Ok name -> printfn "  Valid: %s" name; printfn "  PASS\n"
| Error err -> printfn "  FAIL: %A\n" err

// Test 3: Reject empty name
printfn "Test 3: Reject Empty Name"
let invalidName = ContactValidation.validateName ""
match invalidName with
| Ok _ -> printfn "  FAIL: Should have rejected empty name\n"
| Error(InvalidName msg) -> printfn "  Correctly rejected: %s" msg; printfn "  PASS\n"
| Error _ -> printfn "  FAIL: Wrong error type\n"

// Test 4: Reject short name
printfn "Test 4: Reject Short Name"
let shortName = ContactValidation.validateName "A"
match shortName with
| Ok _ -> printfn "  FAIL: Should have rejected short name\n"
| Error(InvalidName msg) -> printfn "  Correctly rejected: %s" msg; printfn "  PASS\n"
| Error _ -> printfn "  FAIL: Wrong error type\n"

// Test 5: Validate a good phone
printfn "Test 5: Validate Good Phone"
let validPhone = ContactValidation.validatePhone "+20 100 123 4567"
match validPhone with
| Ok phone -> printfn "  Valid: %s" phone; printfn "  PASS\n"
| Error err -> printfn "  FAIL: %A\n" err

// Test 6: Reject empty phone
printfn "Test 6: Reject Empty Phone"
let invalidPhone = ContactValidation.validatePhone ""
match invalidPhone with
| Ok _ -> printfn "  FAIL: Should have rejected empty phone\n"
| Error(InvalidPhone msg) -> printfn "  Correctly rejected: %s" msg; printfn "  PASS\n"
| Error _ -> printfn "  FAIL: Wrong error type\n"

// Test 7: Reject phone with too few digits
printfn "Test 7: Reject Phone with Insufficient Digits"
let poorPhone = ContactValidation.validatePhone "ABC"
match poorPhone with
| Ok _ -> printfn "  FAIL: Should have rejected\n"
| Error(InvalidPhone msg) -> printfn "  Correctly rejected: %s" msg; printfn "  PASS\n"
| Error _ -> printfn "  FAIL: Wrong error type\n"

// Test 8: Validate a good email
printfn "Test 8: Validate Good Email"
let validEmail = ContactValidation.validateEmail "ahmed@example.com"
match validEmail with
| Ok email -> printfn "  Valid: %s" email; printfn "  PASS\n"
| Error err -> printfn "  FAIL: %A\n" err

// Test 9: Reject email without @
printfn "Test 9: Reject Email Without @"
let noAtEmail = ContactValidation.validateEmail "ahmed.example.com"
match noAtEmail with
| Ok _ -> printfn "  FAIL: Should have rejected\n"
| Error(InvalidEmail msg) -> printfn "  Correctly rejected: %s" msg; printfn "  PASS\n"
| Error _ -> printfn "  FAIL: Wrong error type\n"

// Test 10: Reject email without domain
printfn "Test 10: Reject Email Without Domain"
let noDomainEmail = ContactValidation.validateEmail "ahmed@"
match noDomainEmail with
| Ok _ -> printfn "  FAIL: Should have rejected\n"
| Error(InvalidEmail msg) -> printfn "  Correctly rejected: %s" msg; printfn "  PASS\n"
| Error _ -> printfn "  FAIL: Wrong error type\n"

// Test 11: Validate complete contact details
printfn "Test 11: Validate Complete Contact Details"
let goodDetails = {
    Name = "Ahmed Ehab"
    Phone = "+20 100 123 4567"
    Email = "ahmed@example.com"
}
let validationResult = ContactValidation.validateContactDetails goodDetails
match validationResult with
| Ok details -> 
    printfn "  All fields valid:"
    printfn "    Name: %s" details.Name
    printfn "    Phone: %s" details.Phone
    printfn "    Email: %s" details.Email
    printfn "  PASS\n"
| Error err -> printfn "  FAIL: %A\n" err

// Test 12: Reject invalid contact details (bad name)
printfn "Test 12: Reject Invalid Details (Empty Name)"
let badDetails1 = {
    Name = ""
    Phone = "+20 100 123 4567"
    Email = "ahmed@example.com"
}
let invalidationResult1 = ContactValidation.validateContactDetails badDetails1
match invalidationResult1 with
| Ok _ -> printfn "  FAIL: Should have rejected\n"
| Error(InvalidName msg) -> printfn "  Correctly rejected: %s" msg; printfn "  PASS\n"
| Error _ -> printfn "  FAIL: Wrong error type\n"

// Test 13: Create empty store
printfn "Test 13: Create Empty Store"
let store = ContactStore.createEmptyStore ()
let count = ContactStore.countContacts store
printfn "  Created store with %d contacts" count
if count = 0 then printfn "  PASS\n" else printfn "  FAIL\n"

// Test 14: Add contact to store
printfn "Test 14: Add Contact to Store"
let details = {
    Name = "Mariam Youssef"
    Phone = "+20 100 234 5678"
    Email = "mariam@example.com"
}
let (newContact, updatedStore) = ContactStore.createContact details store
let countAfterAdd = ContactStore.countContacts updatedStore
printfn "  Added contact: %s" newContact.Name
printfn "  Store now contains %d contacts" countAfterAdd
if countAfterAdd = 1 then printfn "  PASS\n" else printfn "  FAIL\n"

// Test 15: Verify original store unchanged (immutability)
printfn "Test 15: Verify Immutability (Original Store Unchanged)"
let originalCount = ContactStore.countContacts store
printfn "  Original store still has %d contacts" originalCount
printfn "  Updated store has %d contacts" countAfterAdd
if originalCount = 0 && countAfterAdd = 1 then
    printfn "  PASS: Original store unchanged\n"
else
    printfn "  FAIL: Immutability violated\n"

// Test 16: Retrieve contact by ID
printfn "Test 16: Retrieve Contact by ID"
let retrieved = ContactStore.getContactById newContact.Id updatedStore
match retrieved with
| Some contact -> 
    printfn "  Retrieved: %s" contact.Name
    printfn "  PASS\n"
| None -> 
    printfn "  FAIL: Contact not found\n"

// Test 17: Try to retrieve non-existent contact
printfn "Test 17: Handle Non-Existent Contact"
let notFound = ContactStore.getContactById (Guid.NewGuid()) updatedStore
match notFound with
| Some _ -> printfn "  FAIL: Should return None\n"
| None -> printfn "  Correctly returned None\n"; printfn "  PASS\n"

// Test 18: Get all contacts
printfn "Test 18: Get All Contacts"
let allContacts = ContactStore.getAllContacts updatedStore
printfn "  Found %d contacts:" (List.length allContacts)
allContacts |> List.iter (fun c -> printfn "    - %s" c.Name)
if List.length allContacts = 1 then printfn "  PASS\n" else printfn "  FAIL\n"

// Test 19: Check contact exists
printfn "Test 19: Check Contact Exists"
let exists = ContactStore.contactExists newContact.Id updatedStore
printfn "  Contact exists: %b" exists
if exists then printfn "  PASS\n" else printfn "  FAIL\n"

// Test 20: Remove contact from store
printfn "Test 20: Remove Contact from Store"
let removedStore = ContactStore.removeContactFromStore newContact.Id updatedStore
match removedStore with
| Some finalStore ->
    let finalCount = ContactStore.countContacts finalStore
    printfn "  After removal, store has %d contacts" finalCount
    if finalCount = 0 then printfn "  PASS\n" else printfn "  FAIL\n"
| None ->
    printfn "  FAIL: Removal should have succeeded\n"

printfn "\n=== All Tests Completed ==="