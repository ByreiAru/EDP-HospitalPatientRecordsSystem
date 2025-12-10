Imports MySql.Data.MySqlClient
Imports Mysqlx.Datatypes
Public Class Dashboard
    Dim conn As MySqlConnection
    Dim COMMAND As MySqlCommand
    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            conn = New MySqlConnection
            conn.ConnectionString = "server=localhost;user=root;password=123QWEasd,.-;database=hospitalpatientrecordsystem;"

            conn.Open()
            MessageBox.Show("Connection Successful!")

            Dim nextId = If(IsDBNull(New MySqlCommand("SELECT MAX(Id) FROM patientrecords", conn).ExecuteScalar()), 1, CLng(New MySqlCommand("SELECT MAX(Id) FROM patientrecords", conn).ExecuteScalar()) + 1)
            TextBoxCreateIDRecord.Text = nextId

            conn.Close()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    'CREATE
    Private Sub ButtonCreateData_Click(sender As Object, e As EventArgs) Handles ButtonCreateData.Click
        Dim query As String = "INSERT INTO patientrecords (Name, Age, Diagnostic, Room) VALUES (@Name, @Age, @Diagnostic, @Room)"
        Try
            Using conn As New MySqlConnection("server=localhost;user=root;password=123QWEasd,.-;database=hospitalpatientrecordsystem;")
                Dim hasError As Boolean = False
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)

                    'Check Name
                    Dim name As String = TextBoxCreateNameRecord.Text
                    If (Essential.IsValidName(name) <> String.Empty) Then
                        LabelNameFeedback.Text = Essential.IsValidName(name)
                        TextBoxCreateNameRecord.BackColor = Color.LightGray
                        hasError = True
                    End If

                    'Check Age
                    Dim age As String = TextBoxCreateAgeRecord.Text
                    If (Essential.IsValidAge(age) <> String.Empty) Then
                        LabelAgeFeedback.Text = Essential.IsValidAge(age)
                        TextBoxCreateAgeRecord.BackColor = Color.LightGray
                        hasError = True
                    End If

                    'Check Diagnostic
                    Dim diagnostic As String = TextBoxCreateDiagnosticRecord.Text
                    If (Essential.IsValidDiagnostic(diagnostic) <> String.Empty) Then
                        LabelDiagnosticFeedback.Text = Essential.IsValidDiagnostic(diagnostic)
                        TextBoxCreateDiagnosticRecord.BackColor = Color.LightGray
                        hasError = True
                    End If

                    ''Check Room
                    Dim room As String = TextBoxCreateRoomRecord.Text
                    If (Essential.IsValidRoom(room) <> String.Empty) Then
                        LabelRoomFeedback.Text = Essential.IsValidRoom(room)
                        TextBoxCreateRoomRecord.BackColor = Color.LightGray
                        hasError = True
                    End If

                    'Cuts the event in case of type error
                    If hasError Then
                        Return
                    End If

                    cmd.Parameters.AddWithValue("@Name", TextBoxCreateNameRecord.Text)
                    cmd.Parameters.AddWithValue("@Age", TextBoxCreateAgeRecord.Text)
                    cmd.Parameters.AddWithValue("@Diagnostic", TextBoxCreateDiagnosticRecord.Text)
                    cmd.Parameters.AddWithValue("@Room", TextBoxCreateRoomRecord.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record insert succesfully!")

                    TextBoxCreateNameRecord.Clear()
                    TextBoxCreateAgeRecord.Clear()
                    TextBoxCreateDiagnosticRecord.Clear()
                    TextBoxCreateRoomRecord.Clear()

                    Call ButtonReadAllData_Click(Nothing, Nothing)
                    UpdateNextId()
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    'READ
    Private Sub ButtonReadData_Click(sender As Object, e As EventArgs) Handles ButtonReadData.Click
        Dim query As String = "SELECT Id, Name, Age, Diagnostic, Room  FROM patientrecords WHERE Id = @Id"
        Dim id As String = TextBoxReadFindId.Text
        If (Essential.IsValidId(id) <> String.Empty) Then
            LabelReadFindIdFeedback.Text = Essential.IsValidId(id)
            Return
        End If
        Try
            Using conn As New MySqlConnection("server=localhost;user=root;password=123QWEasd,.-;database=hospitalpatientrecordsystem;")
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Id", TextBoxReadFindId.Text)
                    Dim adapter As New MySqlDataAdapter(cmd)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    If table.Rows.Count = 0 Then
                        LabelReadFindIdFeedback.Text = "Id doesn't exist"
                        Return
                    End If
                    DataGridViewData.DataSource = table
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ButtonReadAllData_Click(sender As Object, e As EventArgs) Handles ButtonReadAllData.Click
        Dim query As String = "SELECT Id, Name, Age, Diagnostic, Room FROM hospitalpatientrecordsystem.patientrecords"
        Try
            Using conn As New MySqlConnection("server=localhost;user=root;password=123QWEasd,.-;database=hospitalpatientrecordsystem;")
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                DataGridViewData.DataSource = table
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    'UPDATE
    Private Sub ButtonUpdateData_Click(sender As Object, e As EventArgs) Handles ButtonUpdateData.Click

        Dim id As String = TextBoxUpdateFindId.Text
        If (Essential.IsValidId(id) <> String.Empty) Then
            LabelUpdateFindIdFeedback.Text = Essential.IsValidId(id)
            Return
        End If

        Dim query As String = "UPDATE patientrecords SET Name = @Name, Age = @Age, Diagnostic = @Diagnostic, Room = @Room WHERE Id = @Id"
        Try
            Using conn As New MySqlConnection("server=localhost;user=root;password=123QWEasd,.-;database=hospitalpatientrecordsystem;")
                Dim hasError As Boolean = False
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)

                    Dim checkQuery As String = "SELECT COUNT(*) FROM patientrecords WHERE Id = @Id"
                    Using checkCmd As New MySqlCommand(checkQuery, conn)
                        checkCmd.Parameters.AddWithValue("@Id", id)
                        Dim exists As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                        If exists = 0 Then
                            LabelUpdateFindIdFeedback.Text = "Id doesn't exist"
                            Return
                        End If
                    End Using

                    'Check Name
                    Dim name As String = TextBoxCreateNameRecord.Text
                    If (Essential.IsValidName(name) <> String.Empty) Then
                        LabelNameFeedback.Text = Essential.IsValidName(name)
                        TextBoxCreateNameRecord.BackColor = Color.LightGray
                        hasError = True
                    End If

                    'Check Age
                    Dim age As String = TextBoxCreateAgeRecord.Text
                    If (Essential.IsValidAge(age) <> String.Empty) Then
                        LabelAgeFeedback.Text = Essential.IsValidAge(age)
                        TextBoxCreateAgeRecord.BackColor = Color.LightGray
                        hasError = True
                    End If

                    'Check Diagnostic
                    Dim diagnostic As String = TextBoxCreateDiagnosticRecord.Text
                    If (Essential.IsValidDiagnostic(diagnostic) <> String.Empty) Then
                        LabelDiagnosticFeedback.Text = Essential.IsValidDiagnostic(diagnostic)
                        TextBoxCreateDiagnosticRecord.BackColor = Color.LightGray
                        hasError = True
                    End If

                    'Check Room
                    Dim room As String = TextBoxCreateRoomRecord.Text
                    If (Essential.IsValidRoom(room) <> String.Empty) Then
                        LabelRoomFeedback.Text = Essential.IsValidRoom(room)
                        TextBoxCreateRoomRecord.BackColor = Color.LightGray
                        hasError = True
                    End If

                    'Cuts the event in case of type error
                    If hasError Then Return

                    ' Add parameters
                    cmd.Parameters.AddWithValue("@Id", id)
                    cmd.Parameters.AddWithValue("@Name", name)
                    cmd.Parameters.AddWithValue("@Age", age)
                    cmd.Parameters.AddWithValue("@Diagnostic", diagnostic)
                    cmd.Parameters.AddWithValue("@Room", room)

                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show(rowsAffected & " record(s) updated successfully!")

                        ' Clear textboxes
                        TextBoxCreateNameRecord.Clear()
                        TextBoxCreateAgeRecord.Clear()
                        TextBoxCreateDiagnosticRecord.Clear()
                        TextBoxCreateRoomRecord.Clear()

                        ' Refresh Data Grid View
                        Call ButtonReadAllData_Click(Nothing, Nothing)
                    Else
                        MessageBox.Show("Update failed: No record found with that ID.", "Update Status")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    'DELETE
    Private Sub ButtonDeleteAllData_Click(sender As Object, e As EventArgs) Handles ButtonDeleteAllData.Click
        If MessageBox.Show("Are you sure you want to delete ALL records?", "Confirm Delete All", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
            Return
        End If

        Dim query As String = "DELETE FROM patientrecords"
        Try
            Using conn As New MySqlConnection("server=localhost;user=root;password=123QWEasd,.-;database=hospitalpatientrecordsystem;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    MessageBox.Show(rowsAffected & " record(s) deleted successfully!")
                    Call ButtonRefresh_Click(Nothing, Nothing)
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ButtonDeleteData_Click(sender As Object, e As EventArgs) Handles ButtonDeleteData.Click
        Dim query As String = "DELETE FROM patientrecords WHERE Id = @Id"

        Dim id As String = TextBoxDeleteFindId.Text
        If (Essential.IsValidId(id) <> String.Empty) Then
            LabelDeleteFindIdFeedback.Text = Essential.IsValidId(id)
            Return
        End If

        If MessageBox.Show("Are you sure you want to delete the record(s) for " & id & "?", "Confirm Delete", MessageBoxButtons.YesNo) = DialogResult.No Then
            Return
        End If

        Try
            Using conn As New MySqlConnection("server=localhost;user=root;password=123QWEasd,.-;database=hospitalpatientrecordsystem;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Id", id)
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show(rowsAffected & " record(s) deleted successfully!")
                        Call ButtonRefresh_Click(Nothing, Nothing)
                    Else
                        MessageBox.Show("Delete failed: No record found with that name.", "Delete Status")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    'Show the info of selected
    Public Sub ShowData(id As String)
        If Not (Essential.IsValidId(id) <> String.Empty) Then
            TextBoxCreateNameRecord.Text = String.Empty
            TextBoxCreateAgeRecord.Text = String.Empty
            TextBoxCreateDiagnosticRecord.Text = String.Empty
            TextBoxCreateRoomRecord.Text = String.Empty
        End If

        Try
            Using conn As New MySqlConnection("server=localhost;user=root;password=123QWEasd,.-;database=hospitalpatientrecordsystem;")
                conn.Open()
                Dim query As String = "SELECT Name, Age, Diagnostic, Room FROM patientrecords WHERE Id = @Id"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Id", id)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            TextBoxCreateNameRecord.Text = reader("Name").ToString()
                            TextBoxCreateNameRecord.ForeColor = Color.Black
                            TextBoxCreateNameRecord.Font = New Font("Segoe UI", 8, FontStyle.Regular)

                            TextBoxCreateAgeRecord.Text = reader("Age").ToString()
                            TextBoxCreateAgeRecord.ForeColor = Color.Black
                            TextBoxCreateAgeRecord.Font = New Font("Segoe UI", 8, FontStyle.Regular)

                            TextBoxCreateDiagnosticRecord.Text = reader("Diagnostic").ToString()
                            TextBoxCreateDiagnosticRecord.ForeColor = Color.Black
                            TextBoxCreateDiagnosticRecord.Font = New Font("Segoe UI", 8, FontStyle.Regular)

                            TextBoxCreateRoomRecord.Text = reader("Room").ToString()
                            TextBoxCreateRoomRecord.ForeColor = Color.Black
                            TextBoxCreateRoomRecord.Font = New Font("Segoe UI", 8, FontStyle.Regular)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    'REFRESH
    Private Sub ButtonRefresh_Click(sender As Object, e As EventArgs) Handles ButtonRefresh.Click
        ApplyPlaceholder(TextBoxCreateNameRecord, "Enter Name")
        ApplyPlaceholder(TextBoxCreateAgeRecord, "Enter Age")
        ApplyPlaceholder(TextBoxCreateDiagnosticRecord, "Enter Diagnostic")
        ApplyPlaceholder(TextBoxCreateRoomRecord, "Enter Room")
        ApplyPlaceholder(TextBoxUpdateFindId, "Enter ID to Update")
        ApplyPlaceholder(TextBoxReadFindId, "Enter ID to Search")
        ApplyPlaceholder(TextBoxDeleteFindId, "Enter ID to Delete")

        LabelNameFeedback.Text = String.Empty
        LabelAgeFeedback.Text = String.Empty
        LabelDiagnosticFeedback.Text = String.Empty
        LabelRoomFeedback.Text = String.Empty
        LabelReadFindIdFeedback.Text = String.Empty
        LabelUpdateFindIdFeedback.Text = String.Empty
        LabelDeleteFindIdFeedback.Text = String.Empty

        DataGridViewData.DataSource = Nothing
    End Sub

    'TEXT BOX FEEDBACKS========================================================================================================================
    Private Sub TextBoxCreateNameRecord_Enter(sender As Object, e As EventArgs) Handles TextBoxCreateNameRecord.Enter
        If TextBoxCreateNameRecord.Text = "Enter Name" Then
            TextBoxCreateNameRecord.Text = String.Empty
            TextBoxCreateNameRecord.ForeColor = Color.Black
            TextBoxCreateNameRecord.Font = New Font("Segoe UI", 8, FontStyle.Regular)
        End If
    End Sub
    Private Sub TextBoxCreateNameRecord_Leave(sender As Object, e As EventArgs) Handles TextBoxCreateNameRecord.Leave
        If TextBoxCreateNameRecord.Text = String.Empty Then
            TextBoxCreateNameRecord.Text = "Enter Name"
            TextBoxCreateNameRecord.ForeColor = Color.Gray
            TextBoxCreateNameRecord.Font = New Font("Segoe UI", 8, FontStyle.Italic)
        End If
    End Sub
    Private Sub TextBoxCreateDiagnosticRecord_Enter(sender As Object, e As EventArgs) Handles TextBoxCreateDiagnosticRecord.Enter
        If TextBoxCreateDiagnosticRecord.Text = "Enter Diagnostic" Then
            TextBoxCreateDiagnosticRecord.Text = String.Empty
            TextBoxCreateDiagnosticRecord.ForeColor = Color.Black
            TextBoxCreateDiagnosticRecord.Font = New Font("Segoe UI", 8, FontStyle.Regular)
        End If
    End Sub
    Private Sub TextBoxCreateDiagnosticRecord_Leave(sender As Object, e As EventArgs) Handles TextBoxCreateDiagnosticRecord.Leave
        If TextBoxCreateDiagnosticRecord.Text = String.Empty Then
            TextBoxCreateDiagnosticRecord.Text = "Enter Diagnostic"
            TextBoxCreateDiagnosticRecord.ForeColor = Color.Gray
            TextBoxCreateDiagnosticRecord.Font = New Font("Segoe UI", 8, FontStyle.Italic)
        End If
    End Sub

    Private Sub TextBoxCreateAgeRecord_Enter(sender As Object, e As EventArgs) Handles TextBoxCreateAgeRecord.Enter
        If TextBoxCreateAgeRecord.Text = "Enter Age" Then
            TextBoxCreateAgeRecord.Text = String.Empty
            TextBoxCreateAgeRecord.ForeColor = Color.Black
            TextBoxCreateAgeRecord.Font = New Font("Segoe UI", 8, FontStyle.Regular)
        End If
    End Sub
    Private Sub TextBoxCreateAgeRecord_Leave(sender As Object, e As EventArgs) Handles TextBoxCreateAgeRecord.Leave
        If TextBoxCreateAgeRecord.Text = String.Empty Then
            TextBoxCreateAgeRecord.Text = "Enter Age"
            TextBoxCreateAgeRecord.ForeColor = Color.Gray
            TextBoxCreateAgeRecord.Font = New Font("Segoe UI", 8, FontStyle.Italic)
        End If
    End Sub
    Private Sub TextBoxCreateRoomRecord_Enter(sender As Object, e As EventArgs) Handles TextBoxCreateRoomRecord.Enter
        If TextBoxCreateRoomRecord.Text = "Enter Room" Then
            TextBoxCreateRoomRecord.Text = String.Empty
            TextBoxCreateRoomRecord.ForeColor = Color.Black
            TextBoxCreateRoomRecord.Font = New Font("Segoe UI", 8, FontStyle.Regular)
        End If
    End Sub
    Private Sub TextBoxCreateRoomRecord_Leave(sender As Object, e As EventArgs) Handles TextBoxCreateRoomRecord.Leave
        If TextBoxCreateRoomRecord.Text = String.Empty Then
            TextBoxCreateRoomRecord.Text = "Enter Room"
            TextBoxCreateRoomRecord.ForeColor = Color.Gray
            TextBoxCreateRoomRecord.Font = New Font("Segoe UI", 8, FontStyle.Italic)
        End If
    End Sub
    Private Sub TextBoxUpdateFindId_Enter(sender As Object, e As EventArgs) Handles TextBoxUpdateFindId.Enter
        If TextBoxUpdateFindId.Text = "Enter ID to Update" Then
            TextBoxUpdateFindId.Text = String.Empty
            TextBoxUpdateFindId.ForeColor = Color.Black
            TextBoxUpdateFindId.Font = New Font("Segoe UI", 8, FontStyle.Regular)
        End If
    End Sub
    Private Sub TextBoxUpdateFindId_Leave(sender As Object, e As EventArgs) Handles TextBoxUpdateFindId.Leave
        If TextBoxUpdateFindId.Text = String.Empty Then
            TextBoxUpdateFindId.Text = "Enter ID to Update"
            TextBoxUpdateFindId.ForeColor = Color.Gray
            TextBoxUpdateFindId.Font = New Font("Segoe UI", 8, FontStyle.Italic)
        End If
    End Sub
    Private Sub TextBoxReadFindId_Enter(sender As Object, e As EventArgs) Handles TextBoxReadFindId.Enter
        If TextBoxReadFindId.Text = "Enter ID to Search" Then
            TextBoxReadFindId.Text = String.Empty
            TextBoxReadFindId.ForeColor = Color.Black
            TextBoxReadFindId.Font = New Font("Segoe UI", 8, FontStyle.Regular)
        End If
    End Sub
    Private Sub TextBoxReadFindId_Leave(sender As Object, e As EventArgs) Handles TextBoxReadFindId.Leave
        If TextBoxReadFindId.Text = String.Empty Then
            TextBoxReadFindId.Text = "Enter ID to Search"
            TextBoxReadFindId.ForeColor = Color.Gray
            TextBoxReadFindId.Font = New Font("Segoe UI", 8, FontStyle.Italic)
        End If
    End Sub
    Private Sub TextBoxDeleteFindId_Enter(sender As Object, e As EventArgs) Handles TextBoxDeleteFindId.Enter
        If TextBoxDeleteFindId.Text = "Enter ID to Delete" Then
            TextBoxDeleteFindId.Text = String.Empty
            TextBoxDeleteFindId.ForeColor = Color.Black
            TextBoxDeleteFindId.Font = New Font("Segoe UI", 8, FontStyle.Regular)
        End If
    End Sub
    Private Sub TextBoxDeleteFindId_Leave(sender As Object, e As EventArgs) Handles TextBoxDeleteFindId.Leave
        If TextBoxDeleteFindId.Text = String.Empty Then
            TextBoxDeleteFindId.Text = "Enter ID to Delete"
            TextBoxDeleteFindId.ForeColor = Color.Gray
            TextBoxDeleteFindId.Font = New Font("Segoe UI", 8, FontStyle.Italic)
        End If
    End Sub

    'LABEL FEEDBACK========================================================================================================================
    Private Sub TextBoxCreateNameRecord_TextChanged(sender As Object, e As EventArgs) Handles TextBoxCreateNameRecord.TextChanged
        LabelNameFeedback.Text = String.Empty
        TextBoxCreateNameRecord.BackColor = Color.White
    End Sub

    Private Sub TextBoxCreateAgeRecord_TextChanged(sender As Object, e As EventArgs) Handles TextBoxCreateAgeRecord.TextChanged
        LabelAgeFeedback.Text = String.Empty
        TextBoxCreateAgeRecord.BackColor = Color.White
    End Sub

    Private Sub TextBoxCreateDiagnosticRecord_TextChanged(sender As Object, e As EventArgs) Handles TextBoxCreateDiagnosticRecord.TextChanged
        LabelDiagnosticFeedback.Text = String.Empty
        TextBoxCreateDiagnosticRecord.BackColor = Color.White
    End Sub

    Private Sub TextBoxCreateRoomRecord_TextChanged(sender As Object, e As EventArgs) Handles TextBoxCreateRoomRecord.TextChanged
        LabelRoomFeedback.Text = String.Empty
        TextBoxCreateRoomRecord.BackColor = Color.White
    End Sub
    Private Sub TextBoxReadFindId_TextChanged(sender As Object, e As EventArgs) Handles TextBoxReadFindId.TextChanged
        LabelReadFindIdFeedback.Text = String.Empty
        LabelUpdateFindIdFeedback.Text = String.Empty
        LabelDeleteFindIdFeedback.Text = String.Empty

        If TextBoxReadFindId.Text <> "Enter ID to Search" AndAlso TextBoxReadFindId.Text <> String.Empty Then
            ApplyPlaceholder(TextBoxUpdateFindId, "Enter ID to Update")
            ApplyPlaceholder(TextBoxDeleteFindId, "Enter ID to Delete")
        End If
    End Sub
    Private Sub TextBoxUpdateFindId_TextChanged(sender As Object, e As EventArgs) Handles TextBoxUpdateFindId.TextChanged
        LabelReadFindIdFeedback.Text = String.Empty
        LabelUpdateFindIdFeedback.Text = String.Empty
        LabelDeleteFindIdFeedback.Text = String.Empty

        If TextBoxUpdateFindId.Text <> "Enter ID to Update" AndAlso TextBoxUpdateFindId.Text <> String.Empty Then
            ApplyPlaceholder(TextBoxReadFindId, "Enter ID to Search")
            ApplyPlaceholder(TextBoxDeleteFindId, "Enter ID to Delete")
        End If

        ShowData(TextBoxUpdateFindId.Text)
    End Sub
    Private Sub TextBoxDeleteFindId_TextChanged(sender As Object, e As EventArgs) Handles TextBoxDeleteFindId.TextChanged
        LabelReadFindIdFeedback.Text = String.Empty
        LabelUpdateFindIdFeedback.Text = String.Empty
        LabelDeleteFindIdFeedback.Text = String.Empty

        If TextBoxDeleteFindId.Text <> "Enter ID to Delete" AndAlso TextBoxDeleteFindId.Text <> String.Empty Then
            ApplyPlaceholder(TextBoxReadFindId, "Enter ID to Search")
            ApplyPlaceholder(TextBoxUpdateFindId, "Enter ID to Update")
        End If
    End Sub

    'Placeholder
    Private Sub ApplyPlaceholder(txt As TextBox, text As String)
        txt.Text = text
        txt.ForeColor = Color.Gray
        txt.Font = New Font(txt.Font, FontStyle.Italic)
    End Sub

    'Update Next Id
    Private Sub UpdateNextId()
        Try
            Using conn As New MySqlConnection("server=localhost;user=root;password=123QWEasd,.-;database=hospitalpatientrecordsystem;")
                conn.Open()
                Dim cmd As New MySqlCommand("SELECT MAX(Id) FROM patientrecords", conn)
                Dim result = cmd.ExecuteScalar()
                Dim nextId As Long = If(IsDBNull(result), 1, CLng(result) + 1)
                TextBoxCreateIDRecord.Text = nextId
            End Using
        Catch ex As Exception
            MessageBox.Show("Error updating next ID: " & ex.Message)
        End Try
    End Sub
End Class