module ContactManagement.Application.Features.SearchByName

open System
open ContactManagement.Domain
open ContactManagement.Application

/// Searches for contacts by name
/// Performs case-insensitive partial matching
/// Returns list of matching contacts (empty list if no matches)
let searchByName (query: string) (store: ContactMap) : Contact list =
    let normalizedQuery = query.Trim().ToLowerInvariant()
    
    if String.IsNullOrWhiteSpace(normalizedQuery) then
        []
    else
        store
        |> Map.toList
        |> List.map snd
        |> List.filter (fun contact ->
            contact.Name.ToLowerInvariant().Contains(normalizedQuery)
        )