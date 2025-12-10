Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Essential

    Public Shared Function IsValidName(name As String) As String
        If String.IsNullOrWhiteSpace(name) Or name = "Enter Name" Then
            Return "Name cannot be empty"
        End If
        Return ""
    End Function

    Public Shared Function IsValidAge(age As String) As String
        If String.IsNullOrWhiteSpace(age) Or age = "Enter Age" Then
            Return "Age cannot be empty"
        End If
        Dim output As Int16
        If Not Integer.TryParse(age, output) Then
            Return "Can only be numeric"
        End If
        If output < 0 OrElse output > 150 Then
            Return "Invalid Age"
        End If
        Return ""
    End Function
    Public Shared Function IsValidDiagnostic(diagnostic As String) As String
        If String.IsNullOrWhiteSpace(diagnostic) Or diagnostic = "Enter Diagnostic" Then
            Return "Diagnostic cannot be empty"
        End If
        Return ""
    End Function
    Public Shared Function IsValidRoom(room As String) As String
        If String.IsNullOrWhiteSpace(room) Or room = "Enter Room" Then
            Return "Room cannot be empty"
        End If
        If Not (room.Length > 0 AndAlso Char.IsLetter(room(0))) Then
            Return "Must start with building code"
        End If
        Dim index As Integer = 0
        While index < room.Length AndAlso Char.IsLetter(room(index))
            index += 1
        End While
        Dim numberPart As String = room.Substring(index)
        Dim roomNumber As Integer
        If Not Integer.TryParse(numberPart, roomNumber) Then
            Return "Must contain a room number"
        End If
        Return ""
    End Function

    Public Shared Function IsValidId(id As String) As String
        If String.IsNullOrWhiteSpace(id) Or id = "Enter Id to Update" Or id = "Enter Id to Search" Or id = "Enter Id to Delete" Then
            Return "Id cannot be empty"
        End If
        Dim output As Integer
        If Not Integer.TryParse(id, output) Then
            Return "Can only be numeric"
        End If
        If output < 0 Then
            Return "Invalid Id"
        End If
        Return ""
    End Function
End Class
