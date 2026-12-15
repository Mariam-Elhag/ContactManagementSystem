module ContactManagement.Application.Features.SearchByPhone

open System
open ContactManagement.Domain
open ContactManagement.Application

/// Normalizes phone number by removing non-digit characters
let private normalizePhone (phone: string) : string =
    phone
    |> Seq.filter Char.IsDigit
    |> System.String.Concat

/// Searches for contacts by phone number
/// Performs partial matching and ignores formatting differences
/// Returns list of matching contacts (empty list if no matches)
let searchByPhone (query: string) (store: ContactMap) : Contact list =
    let normalizedQuery = normalizePhone query
    
    if String.IsNullOrWhiteSpace(normalizedQuery) then
        []
    else
        store
        |> Map.toList
        |> List.map snd
        |> List.filter (fun contact ->
            let normalizedPhone = normalizePhone contact.Phone
            normalizedPhone.Contains(normalizedQuery)
        )