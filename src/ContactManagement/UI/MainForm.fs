
module ContactManagement.UI.MainForm

open System
open System.Windows.Forms
open System.Drawing
open ContactManagement.Domain
open ContactManagement.Application

/// Holds references to the UI controls and the current application state.
type MainFormView = {
    Form: Form
    NameTextBox: TextBox
    PhoneTextBox: TextBox
    EmailTextBox: TextBox
    AddButton: Button
    UpdateButton: Button
    DeleteButton: Button
    ClearButton: Button
    SearchQueryTextBox: TextBox
    SearchByNameButton: Button
    SearchByPhoneButton: Button
    ClearSearchButton: Button
    DataGridView: DataGridView
    StatusLabel: Label
    mutable CurrentStore: ContactMap
}

/// Creates and configures the main application form.
let createMainForm (initialStore: ContactMap) : MainFormView =

    // ===== MAIN FORM =====
    let form = new Form(
        Text = "Contact Management System",
        Size = Size(900, 700),
        StartPosition = FormStartPosition.CenterScreen,
        Font = new Font("Segoe UI", 10f)
    )

    // ===== INPUT SECTION =====
    let inputPanel = new Panel(
        Dock = DockStyle.Top,
        Height = 120,
        BackColor = Color.LightGray
    )

    let nameLabel =
        new Label(Text = "Name:", Location = Point(10, 10), AutoSize = true)

    let nameTextBox =
        new TextBox(Location = Point(100, 10), Width = 250)

    let phoneLabel =
        new Label(Text = "Phone:", Location = Point(10, 40), AutoSize = true)

    let phoneTextBox =
        new TextBox(Location = Point(100, 40), Width = 250)

    let emailLabel =
        new Label(Text = "Email:", Location = Point(10, 70), AutoSize = true)

    let emailTextBox =
        new TextBox(Location = Point(100, 70), Width = 250)

    inputPanel.Controls.AddRange(
        [|
            nameLabel :> Control
            nameTextBox :> Control
            phoneLabel :> Control
            phoneTextBox :> Control
            emailLabel :> Control
            emailTextBox :> Control
        |]
    )

    // ===== BUTTONS SECTION =====
    let buttonPanel = new Panel(
        Dock = DockStyle.Top,
        Height = 50,
        BackColor = Color.LightGray
    )

    let addButton = new Button(
        Text = "Add Contact",
        Location = Point(10, 10),
        Width = 100,
        Height = 30
    )

    let updateButton = new Button(
        Text = "Update Contact",
        Location = Point(120, 10),
        Width = 100,
        Height = 30
    )

    let deleteButton = new Button(
        Text = "Delete Contact",
        Location = Point(230, 10),
        Width = 100,
        Height = 30
    )

    let clearButton = new Button(
        Text = "Clear Fields",
        Location = Point(340, 10),
        Width = 100,
        Height = 30
    )

    buttonPanel.Controls.AddRange(
        [|
            addButton :> Control
            updateButton :> Control
            deleteButton :> Control
            clearButton :> Control
        |]
    )

    // ===== SEARCH SECTION =====
    let searchPanel = new Panel(
        Dock = DockStyle.Top,
        Height = 50,
        BackColor = Color.LightGray
    )

    let searchQueryLabel = new Label(
        Text = "Search:",
        Location = Point(10, 10),
        AutoSize = true
    )

    let searchQueryTextBox =
        new TextBox(Location = Point(70, 10), Width = 250)

    let searchByNameButton = new Button(
        Text = "Search by Name",
        Location = Point(330, 10),
        Width = 120,
        Height = 30
    )

    let searchByPhoneButton = new Button(
        Text = "Search by Phone",
        Location = Point(460, 10),
        Width = 120,
        Height = 30
    )

    let clearSearchButton = new Button(
        Text = "Clear Search",
        Location = Point(590, 10),
        Width = 100,
        Height = 30
    )

    searchPanel.Controls.AddRange(
        [|
            searchQueryLabel :> Control
            searchQueryTextBox :> Control
            searchByNameButton :> Control
            searchByPhoneButton :> Control
            clearSearchButton :> Control
        |]
    )

    // ===== DATA GRID VIEW =====
    let dataGridView = new DataGridView(
        Dock = DockStyle.Fill,
        AutoGenerateColumns = false,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false
    )

    let idColumn = new DataGridViewTextBoxColumn(
        HeaderText = "ID",
        DataPropertyName = "Id",
        Width = 100
    )

    let nameColumn = new DataGridViewTextBoxColumn(
        HeaderText = "Name",
        DataPropertyName = "Name",
        Width = 150
    )

    let phoneColumn = new DataGridViewTextBoxColumn(
        HeaderText = "Phone",
        DataPropertyName = "Phone",
        Width = 150
    )

    let emailColumn = new DataGridViewTextBoxColumn(
        HeaderText = "Email",
        DataPropertyName = "Email",
        Width = 300
    )

    dataGridView.Columns.AddRange(
        [|
            idColumn :> DataGridViewColumn
            nameColumn :> DataGridViewColumn
            phoneColumn :> DataGridViewColumn
            emailColumn :> DataGridViewColumn
        |]
    )

    // ===== STATUS LABEL =====
    let statusLabel = new Label(
        Text = "Ready",
        Dock = DockStyle.Bottom,
        Height = 25,
        BackColor = Color.White,
        BorderStyle = BorderStyle.Fixed3D
    )

    // ===== ADD CONTROLS TO FORM =====
    form.Controls.Add(statusLabel)
    form.Controls.Add(dataGridView)
    form.Controls.Add(searchPanel)
    form.Controls.Add(buttonPanel)
    form.Controls.Add(inputPanel)

    // ===== RETURN UI REFERENCES =====
    {
        Form = form
        NameTextBox = nameTextBox
        PhoneTextBox = phoneTextBox
        EmailTextBox = emailTextBox
        AddButton = addButton
        UpdateButton = updateButton
        DeleteButton = deleteButton
        ClearButton = clearButton
        SearchQueryTextBox = searchQueryTextBox
        SearchByNameButton = searchByNameButton
        SearchByPhoneButton = searchByPhoneButton
        ClearSearchButton = clearSearchButton
        DataGridView = dataGridView
        StatusLabel = statusLabel
        CurrentStore = initialStore
    }
