<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.TextBoxCreateIDRecord = New System.Windows.Forms.TextBox()
        Me.TextBoxCreateNameRecord = New System.Windows.Forms.TextBox()
        Me.TextBoxCreateAgeRecord = New System.Windows.Forms.TextBox()
        Me.TextBoxCreateDiagnosticRecord = New System.Windows.Forms.TextBox()
        Me.TextBoxCreateRoomRecord = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.LabelCreateHeader = New System.Windows.Forms.Label()
        Me.ButtonReadData = New System.Windows.Forms.Button()
        Me.LabelNameFeedback = New System.Windows.Forms.Label()
        Me.LabelAgeFeedback = New System.Windows.Forms.Label()
        Me.LabelDiagnosticFeedback = New System.Windows.Forms.Label()
        Me.LabelRoomFeedback = New System.Windows.Forms.Label()
        Me.ButtonCreateData = New System.Windows.Forms.Button()
        Me.DataGridViewData = New System.Windows.Forms.DataGridView()
        Me.ButtonUpdateData = New System.Windows.Forms.Button()
        Me.ButtonDeleteData = New System.Windows.Forms.Button()
        Me.TextBoxReadFindId = New System.Windows.Forms.TextBox()
        Me.ButtonReadAllData = New System.Windows.Forms.Button()
        Me.LabelReadFindIdFeedback = New System.Windows.Forms.Label()
        Me.LabelUpdateFindIdFeedback = New System.Windows.Forms.Label()
        Me.TextBoxUpdateFindId = New System.Windows.Forms.TextBox()
        Me.LabelDeleteFindIdFeedback = New System.Windows.Forms.Label()
        Me.TextBoxDeleteFindId = New System.Windows.Forms.TextBox()
        Me.ButtonDeleteAllData = New System.Windows.Forms.Button()
        Me.ButtonRefresh = New System.Windows.Forms.Button()
        CType(Me.DataGridViewData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TextBoxCreateIDRecord
        '
        Me.TextBoxCreateIDRecord.Enabled = False
        Me.TextBoxCreateIDRecord.Location = New System.Drawing.Point(65, 88)
        Me.TextBoxCreateIDRecord.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxCreateIDRecord.Name = "TextBoxCreateIDRecord"
        Me.TextBoxCreateIDRecord.Size = New System.Drawing.Size(132, 22)
        Me.TextBoxCreateIDRecord.TabIndex = 0
        '
        'TextBoxCreateNameRecord
        '
        Me.TextBoxCreateNameRecord.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBoxCreateNameRecord.ForeColor = System.Drawing.Color.Gray
        Me.TextBoxCreateNameRecord.Location = New System.Drawing.Point(260, 88)
        Me.TextBoxCreateNameRecord.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxCreateNameRecord.Name = "TextBoxCreateNameRecord"
        Me.TextBoxCreateNameRecord.Size = New System.Drawing.Size(511, 25)
        Me.TextBoxCreateNameRecord.TabIndex = 1
        Me.TextBoxCreateNameRecord.Text = "Enter Name"
        '
        'TextBoxCreateAgeRecord
        '
        Me.TextBoxCreateAgeRecord.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBoxCreateAgeRecord.ForeColor = System.Drawing.Color.Gray
        Me.TextBoxCreateAgeRecord.Location = New System.Drawing.Point(847, 88)
        Me.TextBoxCreateAgeRecord.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxCreateAgeRecord.Name = "TextBoxCreateAgeRecord"
        Me.TextBoxCreateAgeRecord.Size = New System.Drawing.Size(167, 25)
        Me.TextBoxCreateAgeRecord.TabIndex = 2
        Me.TextBoxCreateAgeRecord.Text = "Enter Age"
        '
        'TextBoxCreateDiagnosticRecord
        '
        Me.TextBoxCreateDiagnosticRecord.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBoxCreateDiagnosticRecord.ForeColor = System.Drawing.Color.Gray
        Me.TextBoxCreateDiagnosticRecord.Location = New System.Drawing.Point(114, 143)
        Me.TextBoxCreateDiagnosticRecord.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxCreateDiagnosticRecord.Name = "TextBoxCreateDiagnosticRecord"
        Me.TextBoxCreateDiagnosticRecord.Size = New System.Drawing.Size(657, 25)
        Me.TextBoxCreateDiagnosticRecord.TabIndex = 3
        Me.TextBoxCreateDiagnosticRecord.Text = "Enter Diagnostic"
        '
        'TextBoxCreateRoomRecord
        '
        Me.TextBoxCreateRoomRecord.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBoxCreateRoomRecord.ForeColor = System.Drawing.Color.Gray
        Me.TextBoxCreateRoomRecord.Location = New System.Drawing.Point(847, 143)
        Me.TextBoxCreateRoomRecord.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxCreateRoomRecord.Name = "TextBoxCreateRoomRecord"
        Me.TextBoxCreateRoomRecord.Size = New System.Drawing.Size(167, 25)
        Me.TextBoxCreateRoomRecord.TabIndex = 4
        Me.TextBoxCreateRoomRecord.Text = "Enter Room"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(35, 90)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(23, 16)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "ID:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(210, 90)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(47, 16)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Name:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(795, 90)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(35, 16)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Age:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(35, 145)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 16)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Diagnostic"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(795, 145)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(44, 16)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Room"
        '
        'LabelCreateHeader
        '
        Me.LabelCreateHeader.AutoSize = True
        Me.LabelCreateHeader.BackColor = System.Drawing.SystemColors.Highlight
        Me.LabelCreateHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelCreateHeader.Font = New System.Drawing.Font("Microsoft Tai Le", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelCreateHeader.ForeColor = System.Drawing.SystemColors.Control
        Me.LabelCreateHeader.Location = New System.Drawing.Point(0, 0)
        Me.LabelCreateHeader.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LabelCreateHeader.MaximumSize = New System.Drawing.Size(1440, 62)
        Me.LabelCreateHeader.MinimumSize = New System.Drawing.Size(1440, 62)
        Me.LabelCreateHeader.Name = "LabelCreateHeader"
        Me.LabelCreateHeader.Size = New System.Drawing.Size(1440, 62)
        Me.LabelCreateHeader.TabIndex = 10
        Me.LabelCreateHeader.Text = "Hospital Record System"
        Me.LabelCreateHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ButtonReadData
        '
        Me.ButtonReadData.Location = New System.Drawing.Point(38, 487)
        Me.ButtonReadData.Name = "ButtonReadData"
        Me.ButtonReadData.Size = New System.Drawing.Size(132, 23)
        Me.ButtonReadData.TabIndex = 11
        Me.ButtonReadData.Text = "Read"
        Me.ButtonReadData.UseVisualStyleBackColor = True
        '
        'LabelNameFeedback
        '
        Me.LabelNameFeedback.AutoSize = True
        Me.LabelNameFeedback.Location = New System.Drawing.Point(265, 114)
        Me.LabelNameFeedback.MinimumSize = New System.Drawing.Size(504, 20)
        Me.LabelNameFeedback.Name = "LabelNameFeedback"
        Me.LabelNameFeedback.Size = New System.Drawing.Size(504, 20)
        Me.LabelNameFeedback.TabIndex = 13
        '
        'LabelAgeFeedback
        '
        Me.LabelAgeFeedback.AutoSize = True
        Me.LabelAgeFeedback.Location = New System.Drawing.Point(852, 114)
        Me.LabelAgeFeedback.MinimumSize = New System.Drawing.Size(159, 20)
        Me.LabelAgeFeedback.Name = "LabelAgeFeedback"
        Me.LabelAgeFeedback.Size = New System.Drawing.Size(159, 20)
        Me.LabelAgeFeedback.TabIndex = 14
        '
        'LabelDiagnosticFeedback
        '
        Me.LabelDiagnosticFeedback.AutoSize = True
        Me.LabelDiagnosticFeedback.Location = New System.Drawing.Point(119, 169)
        Me.LabelDiagnosticFeedback.MinimumSize = New System.Drawing.Size(649, 20)
        Me.LabelDiagnosticFeedback.Name = "LabelDiagnosticFeedback"
        Me.LabelDiagnosticFeedback.Size = New System.Drawing.Size(649, 20)
        Me.LabelDiagnosticFeedback.TabIndex = 15
        '
        'LabelRoomFeedback
        '
        Me.LabelRoomFeedback.AutoSize = True
        Me.LabelRoomFeedback.Location = New System.Drawing.Point(852, 169)
        Me.LabelRoomFeedback.MinimumSize = New System.Drawing.Size(159, 20)
        Me.LabelRoomFeedback.Name = "LabelRoomFeedback"
        Me.LabelRoomFeedback.Size = New System.Drawing.Size(159, 20)
        Me.LabelRoomFeedback.TabIndex = 16
        '
        'ButtonCreateData
        '
        Me.ButtonCreateData.Location = New System.Drawing.Point(38, 192)
        Me.ButtonCreateData.Name = "ButtonCreateData"
        Me.ButtonCreateData.Size = New System.Drawing.Size(167, 23)
        Me.ButtonCreateData.TabIndex = 17
        Me.ButtonCreateData.Text = "Create"
        Me.ButtonCreateData.UseVisualStyleBackColor = True
        '
        'DataGridViewData
        '
        Me.DataGridViewData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridViewData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridViewData.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.DataGridViewData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewData.Enabled = False
        Me.DataGridViewData.Location = New System.Drawing.Point(38, 243)
        Me.DataGridViewData.Name = "DataGridViewData"
        Me.DataGridViewData.ReadOnly = True
        Me.DataGridViewData.RowHeadersWidth = 51
        Me.DataGridViewData.RowTemplate.Height = 24
        Me.DataGridViewData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridViewData.Size = New System.Drawing.Size(984, 238)
        Me.DataGridViewData.TabIndex = 19
        Me.DataGridViewData.TabStop = False
        '
        'ButtonUpdateData
        '
        Me.ButtonUpdateData.Location = New System.Drawing.Point(211, 192)
        Me.ButtonUpdateData.Name = "ButtonUpdateData"
        Me.ButtonUpdateData.Size = New System.Drawing.Size(167, 23)
        Me.ButtonUpdateData.TabIndex = 20
        Me.ButtonUpdateData.Text = "Update"
        Me.ButtonUpdateData.UseVisualStyleBackColor = True
        '
        'ButtonDeleteData
        '
        Me.ButtonDeleteData.Location = New System.Drawing.Point(575, 488)
        Me.ButtonDeleteData.Name = "ButtonDeleteData"
        Me.ButtonDeleteData.Size = New System.Drawing.Size(132, 23)
        Me.ButtonDeleteData.TabIndex = 21
        Me.ButtonDeleteData.Text = "Delete"
        Me.ButtonDeleteData.UseVisualStyleBackColor = True
        '
        'TextBoxReadFindId
        '
        Me.TextBoxReadFindId.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBoxReadFindId.ForeColor = System.Drawing.Color.Gray
        Me.TextBoxReadFindId.Location = New System.Drawing.Point(177, 487)
        Me.TextBoxReadFindId.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxReadFindId.Name = "TextBoxReadFindId"
        Me.TextBoxReadFindId.Size = New System.Drawing.Size(308, 25)
        Me.TextBoxReadFindId.TabIndex = 22
        Me.TextBoxReadFindId.Text = "Enter ID to Search"
        '
        'ButtonReadAllData
        '
        Me.ButtonReadAllData.Location = New System.Drawing.Point(674, 192)
        Me.ButtonReadAllData.Name = "ButtonReadAllData"
        Me.ButtonReadAllData.Size = New System.Drawing.Size(167, 23)
        Me.ButtonReadAllData.TabIndex = 23
        Me.ButtonReadAllData.Text = "Read All"
        Me.ButtonReadAllData.UseVisualStyleBackColor = True
        '
        'LabelReadFindIdFeedback
        '
        Me.LabelReadFindIdFeedback.AutoSize = True
        Me.LabelReadFindIdFeedback.Location = New System.Drawing.Point(179, 513)
        Me.LabelReadFindIdFeedback.MinimumSize = New System.Drawing.Size(302, 20)
        Me.LabelReadFindIdFeedback.Name = "LabelReadFindIdFeedback"
        Me.LabelReadFindIdFeedback.Size = New System.Drawing.Size(302, 20)
        Me.LabelReadFindIdFeedback.TabIndex = 24
        '
        'LabelUpdateFindIdFeedback
        '
        Me.LabelUpdateFindIdFeedback.AutoSize = True
        Me.LabelUpdateFindIdFeedback.Location = New System.Drawing.Point(387, 220)
        Me.LabelUpdateFindIdFeedback.MinimumSize = New System.Drawing.Size(277, 20)
        Me.LabelUpdateFindIdFeedback.Name = "LabelUpdateFindIdFeedback"
        Me.LabelUpdateFindIdFeedback.Size = New System.Drawing.Size(277, 20)
        Me.LabelUpdateFindIdFeedback.TabIndex = 26
        '
        'TextBoxUpdateFindId
        '
        Me.TextBoxUpdateFindId.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBoxUpdateFindId.ForeColor = System.Drawing.Color.Gray
        Me.TextBoxUpdateFindId.Location = New System.Drawing.Point(385, 192)
        Me.TextBoxUpdateFindId.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxUpdateFindId.Name = "TextBoxUpdateFindId"
        Me.TextBoxUpdateFindId.Size = New System.Drawing.Size(282, 25)
        Me.TextBoxUpdateFindId.TabIndex = 25
        Me.TextBoxUpdateFindId.Text = "Enter ID to Update"
        '
        'LabelDeleteFindIdFeedback
        '
        Me.LabelDeleteFindIdFeedback.AutoSize = True
        Me.LabelDeleteFindIdFeedback.Location = New System.Drawing.Point(716, 514)
        Me.LabelDeleteFindIdFeedback.MinimumSize = New System.Drawing.Size(302, 20)
        Me.LabelDeleteFindIdFeedback.Name = "LabelDeleteFindIdFeedback"
        Me.LabelDeleteFindIdFeedback.Size = New System.Drawing.Size(302, 20)
        Me.LabelDeleteFindIdFeedback.TabIndex = 28
        '
        'TextBoxDeleteFindId
        '
        Me.TextBoxDeleteFindId.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBoxDeleteFindId.ForeColor = System.Drawing.Color.Gray
        Me.TextBoxDeleteFindId.Location = New System.Drawing.Point(714, 488)
        Me.TextBoxDeleteFindId.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxDeleteFindId.Name = "TextBoxDeleteFindId"
        Me.TextBoxDeleteFindId.Size = New System.Drawing.Size(308, 25)
        Me.TextBoxDeleteFindId.TabIndex = 27
        Me.TextBoxDeleteFindId.Text = "Enter ID to Delete"
        '
        'ButtonDeleteAllData
        '
        Me.ButtonDeleteAllData.Location = New System.Drawing.Point(847, 192)
        Me.ButtonDeleteAllData.Name = "ButtonDeleteAllData"
        Me.ButtonDeleteAllData.Size = New System.Drawing.Size(167, 23)
        Me.ButtonDeleteAllData.TabIndex = 29
        Me.ButtonDeleteAllData.Text = "Delete All"
        Me.ButtonDeleteAllData.UseVisualStyleBackColor = True
        '
        'ButtonRefresh
        '
        Me.ButtonRefresh.Location = New System.Drawing.Point(950, 12)
        Me.ButtonRefresh.Name = "ButtonRefresh"
        Me.ButtonRefresh.Size = New System.Drawing.Size(105, 36)
        Me.ButtonRefresh.TabIndex = 30
        Me.ButtonRefresh.Text = "Refresh"
        Me.ButtonRefresh.UseVisualStyleBackColor = True
        '
        'Dashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1067, 554)
        Me.Controls.Add(Me.ButtonRefresh)
        Me.Controls.Add(Me.ButtonDeleteAllData)
        Me.Controls.Add(Me.LabelDeleteFindIdFeedback)
        Me.Controls.Add(Me.TextBoxDeleteFindId)
        Me.Controls.Add(Me.LabelUpdateFindIdFeedback)
        Me.Controls.Add(Me.TextBoxUpdateFindId)
        Me.Controls.Add(Me.LabelReadFindIdFeedback)
        Me.Controls.Add(Me.ButtonReadAllData)
        Me.Controls.Add(Me.TextBoxReadFindId)
        Me.Controls.Add(Me.ButtonDeleteData)
        Me.Controls.Add(Me.ButtonUpdateData)
        Me.Controls.Add(Me.DataGridViewData)
        Me.Controls.Add(Me.ButtonCreateData)
        Me.Controls.Add(Me.LabelRoomFeedback)
        Me.Controls.Add(Me.LabelDiagnosticFeedback)
        Me.Controls.Add(Me.LabelAgeFeedback)
        Me.Controls.Add(Me.LabelNameFeedback)
        Me.Controls.Add(Me.ButtonReadData)
        Me.Controls.Add(Me.LabelCreateHeader)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TextBoxCreateRoomRecord)
        Me.Controls.Add(Me.TextBoxCreateDiagnosticRecord)
        Me.Controls.Add(Me.TextBoxCreateAgeRecord)
        Me.Controls.Add(Me.TextBoxCreateNameRecord)
        Me.Controls.Add(Me.TextBoxCreateIDRecord)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Dashboard"
        Me.Text = "CreateRecords"
        CType(Me.DataGridViewData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TextBoxCreateIDRecord As TextBox
    Friend WithEvents TextBoxCreateNameRecord As TextBox
    Friend WithEvents TextBoxCreateAgeRecord As TextBox
    Friend WithEvents TextBoxCreateDiagnosticRecord As TextBox
    Friend WithEvents TextBoxCreateRoomRecord As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents LabelCreateHeader As Label
    Friend WithEvents ButtonReadData As Button
    Friend WithEvents LabelNameFeedback As Label
    Friend WithEvents LabelAgeFeedback As Label
    Friend WithEvents LabelDiagnosticFeedback As Label
    Friend WithEvents LabelRoomFeedback As Label
    Friend WithEvents ButtonCreateData As Button
    Friend WithEvents DataGridViewData As DataGridView
    Friend WithEvents ButtonUpdateData As Button
    Friend WithEvents ButtonDeleteData As Button
    Friend WithEvents TextBoxReadFindId As TextBox
    Friend WithEvents ButtonReadAllData As Button
    Friend WithEvents LabelReadFindIdFeedback As Label
    Friend WithEvents LabelUpdateFindIdFeedback As Label
    Friend WithEvents TextBoxUpdateFindId As TextBox
    Friend WithEvents LabelDeleteFindIdFeedback As Label
    Friend WithEvents TextBoxDeleteFindId As TextBox
    Friend WithEvents ButtonDeleteAllData As Button
    Friend WithEvents ButtonRefresh As Button
End Class
