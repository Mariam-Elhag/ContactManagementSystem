module ContactManagement.Program

open System.Windows.Forms
open ContactManagement.Application

[<EntryPoint>]
let main argv =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)
    
    // Initialize the empty contact store
    let initialStore = ContactStore.createEmptyStore ()
    
    // Store a mutable reference to the current state
    // This will be passed to and updated by the Windows Forms UI
    let mutable currentStore = initialStore
    
    // For now, start the application without UI (UI will be added by Member 7)
    printfn "Contact Management System initialized."
    printfn "Total contacts: %d" (ContactStore.countContacts currentStore)
    
    0