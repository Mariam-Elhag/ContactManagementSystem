
module ContactManagement.UI.MainFormHandlers

open System
open System.Windows.Forms
open ContactManagement.Domain
open ContactManagement.Application
open ContactManagement.Application.Features
open ContactManagement.UI.MainForm

/// Converts a ContactError into a readable message.
let private getErrorMessage (err: ContactError) =
    match err with
    | InvalidName msg -> msg
    | InvalidPhone msg -> msg
    | InvalidEmail msg -> msg
    | ContactNotFound msg -> msg
    | ValidationError msg -> msg

/// Displays a message box.
let private showMessage
    (title: string)
    (message: string)
    (icon: MessageBoxIcon) =

    MessageBox.Show(
        message,
        title,
        MessageBoxButtons.OK,
        icon
    )
    |> ignore

/// Clears the input fields.
let private clearForm (view: MainFormView) =
    view.NameTextBox.Text <- ""
    view.PhoneTextBox.Text <- ""
    view.EmailTextBox.Text <- ""

/// Refreshes the grid using the current store.
let private refreshGrid (view: MainFormView) =
    view.DataGridView.DataSource <- null

    let allContacts =
        ContactStore.getAllContacts view.CurrentStore

    let contactData =
        allContacts
        |> List.map (fun c ->
            {|
                Id = c.Id.ToString()
                Name = c.Name
                Phone = c.Phone
                Email = c.Email
            |}
        )
        |> List.toArray

    view.DataGridView.DataSource <- contactData

/// Displays a list of contacts in the grid.
let private displayContacts (view: MainFormView) (contacts: Contact list) =
    view.DataGridView.DataSource <- null

    let contactData =
        contacts
        |> List.map (fun c ->
            {|
                Id = c.Id.ToString()
                Name = c.Name
                Phone = c.Phone
                Email = c.Email
            |}
        )
        |> List.toArray

    view.DataGridView.DataSource <- contactData
    view.DataGridView.ClearSelection()

/// Attaches all event handlers to the main form.
let attachHandlers (view: MainFormView) =

    // ===== ADD BUTTON CLICK =====
    view.AddButton.Click.Add(fun _ ->
        let details = {
            Name = view.NameTextBox.Text
            Phone = view.PhoneTextBox.Text
            Email = view.EmailTextBox.Text
        }

        match AddContact.addContact details view.CurrentStore with
        | Ok newStore ->
            view.CurrentStore <- newStore
            refreshGrid view
            clearForm view
            view.DataGridView.ClearSelection()

            view.StatusLabel.Text <- "Contact added successfully"

            showMessage
                "Success"
                "Contact added successfully"
                MessageBoxIcon.Information

        | Error err ->
            let errorMsg = getErrorMessage err

            view.StatusLabel.Text <- "Error: " + errorMsg

            showMessage
                "Error"
                errorMsg
                MessageBoxIcon.Error
    )

    // ===== UPDATE BUTTON CLICK =====
    view.UpdateButton.Click.Add(fun _ ->
        if view.DataGridView.SelectedRows.Count > 0 then

            let selectedRow = view.DataGridView.SelectedRows.[0]
            let idStr = selectedRow.Cells.[0].Value.ToString()

            match Guid.TryParse(idStr) with
            | true, contactId ->

                let details = {
                    Name = view.NameTextBox.Text
                    Phone = view.PhoneTextBox.Text
                    Email = view.EmailTextBox.Text
                }

                match UpdateContact.updateContact contactId details view.CurrentStore with
                | Ok newStore ->
                    view.CurrentStore <- newStore
                    refreshGrid view
                    clearForm view
                    view.DataGridView.ClearSelection()

                    view.StatusLabel.Text <- "Contact updated successfully"

                    showMessage
                        "Success"
                        "Contact updated successfully"
                        MessageBoxIcon.Information

                | Error err ->
                    let errorMsg = getErrorMessage err

                    view.StatusLabel.Text <- "Error: " + errorMsg

                    showMessage
                        "Error"
                        errorMsg
                        MessageBoxIcon.Error

            | false, _ ->
                view.StatusLabel.Text <- "Invalid contact ID"

                showMessage
                    "Error"
                    "Invalid contact ID"
                    MessageBoxIcon.Error

        else
            view.StatusLabel.Text <- "Please select a contact to update"

            showMessage
                "Error"
                "Please select a contact to update"
                MessageBoxIcon.Warning
    )

    // ===== DELETE BUTTON CLICK =====
    view.DeleteButton.Click.Add(fun _ ->
        if view.DataGridView.SelectedRows.Count > 0 then

            let selectedRow = view.DataGridView.SelectedRows.[0]
            let idStr = selectedRow.Cells.[0].Value.ToString()
            let nameStr = selectedRow.Cells.[1].Value.ToString()

            let confirmResult =
                MessageBox.Show(
                    sprintf "Are you sure you want to delete '%s'?" nameStr,
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                )

            if confirmResult = DialogResult.Yes then

                match Guid.TryParse(idStr) with
                | true, contactId ->

                    match DeleteContact.deleteContact contactId view.CurrentStore with
                    | Ok newStore ->
                        view.CurrentStore <- newStore
                        refreshGrid view
                        clearForm view
                        view.DataGridView.ClearSelection()

                        view.StatusLabel.Text <- "Contact deleted successfully"

                        showMessage
                            "Success"
                            "Contact deleted successfully"
                            MessageBoxIcon.Information

                    | Error err ->
                        let errorMsg = getErrorMessage err

                        view.StatusLabel.Text <- "Error: " + errorMsg

                        showMessage
                            "Error"
                            errorMsg
                            MessageBoxIcon.Error

                | false, _ ->
                    view.StatusLabel.Text <- "Invalid contact ID"

                    showMessage
                        "Error"
                        "Invalid contact ID"
                        MessageBoxIcon.Error

        else
            view.StatusLabel.Text <- "Please select a contact to delete"

            showMessage
                "Error"
                "Please select a contact to delete"
                MessageBoxIcon.Warning
    )

    // ===== CLEAR FIELDS BUTTON CLICK =====
    view.ClearButton.Click.Add(fun _ ->
        clearForm view
        view.DataGridView.ClearSelection()
        view.StatusLabel.Text <- "Fields cleared"
    )

    // ===== SEARCH BY NAME BUTTON CLICK =====
    view.SearchByNameButton.Click.Add(fun _ ->
        let query = view.SearchQueryTextBox.Text

        let results =
            SearchByName.searchByName query view.CurrentStore

        displayContacts view results

        view.StatusLabel.Text <-
            sprintf "Found %d contact(s) matching '%s'"
                (List.length results) query
    )

    // ===== SEARCH BY PHONE BUTTON CLICK =====
    view.SearchByPhoneButton.Click.Add(fun _ ->
        let query = view.SearchQueryTextBox.Text

        let results =
            SearchByPhone.searchByPhone query view.CurrentStore

        displayContacts view results

        view.StatusLabel.Text <-
            sprintf "Found %d contact(s) matching '%s'"
                (List.length results) query
    )

    // ===== CLEAR SEARCH BUTTON CLICK =====
    view.ClearSearchButton.Click.Add(fun _ ->
        view.SearchQueryTextBox.Text <- ""
        refreshGrid view
        view.DataGridView.ClearSelection()
        view.StatusLabel.Text <- "Search cleared"
    )

    // ===== DATA GRID VIEW CELL CLICK =====
    view.DataGridView.CellClick.Add(fun e ->
        if e.RowIndex >= 0 then

            let row = view.DataGridView.Rows.[e.RowIndex]

            let name = row.Cells.[1].Value.ToString()
            let phone = row.Cells.[2].Value.ToString()
            let email = row.Cells.[3].Value.ToString()

            view.NameTextBox.Text <- name
            view.PhoneTextBox.Text <- phone
            view.EmailTextBox.Text <- email

            view.StatusLabel.Text <-
                sprintf "Selected contact: %s" name
    )

    // ===== FORM LOAD =====
    view.Form.Load.Add(fun _ ->
        refreshGrid view
        clearForm view
        view.DataGridView.ClearSelection()
        view.StatusLabel.Text <- "Application started"
    )
