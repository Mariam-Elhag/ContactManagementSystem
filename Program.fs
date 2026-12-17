module ContactManagement.Program

open System.Windows.Forms
open ContactManagement.Application
open ContactManagement.UI.MainForm
open ContactManagement.UI.MainFormHandlers

[<System.STAThread>]
[<EntryPoint>]
let main argv =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)

    let initialStore = ContactStore.createEmptyStore ()

    let mainView = createMainForm initialStore

    attachHandlers mainView

    Application.Run(mainView.Form)

    0