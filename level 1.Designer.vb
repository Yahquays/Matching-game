<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        components = New ComponentModel.Container()
        TableLayoutPanel1 = New TableLayoutPanel()
        Label6 = New Label()
        Label5 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        Timer1 = New Timer(components)
        TableLayoutPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.BackColor = Color.CornflowerBlue
        TableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Inset
        TableLayoutPanel1.ColumnCount = 2
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        TableLayoutPanel1.Controls.Add(Label6, 1, 1)
        TableLayoutPanel1.Controls.Add(Label5, 0, 1)
        TableLayoutPanel1.Controls.Add(Label2, 1, 0)
        TableLayoutPanel1.Controls.Add(Label1, 0, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 2
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0F))
        TableLayoutPanel1.Size = New Size(800, 450)
        TableLayoutPanel1.TabIndex = 1
        ' 
        ' Label6
        ' 
        Label6.Dock = DockStyle.Fill
        Label6.Font = New Font("Webdings", 48.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(2))
        Label6.Location = New Point(404, 226)
        Label6.Name = "Label6"
        Label6.Size = New Size(391, 222)
        Label6.TabIndex = 5
        Label6.Text = "c"
        Label6.TextAlign = ContentAlignment.MiddleCenter
        Label6.UseCompatibleTextRendering = True
        ' 
        ' Label5
        ' 
        Label5.Dock = DockStyle.Fill
        Label5.Font = New Font("Webdings", 48.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(2))
        Label5.Location = New Point(5, 226)
        Label5.Name = "Label5"
        Label5.Size = New Size(391, 222)
        Label5.TabIndex = 4
        Label5.Text = "c"
        Label5.TextAlign = ContentAlignment.MiddleCenter
        Label5.UseCompatibleTextRendering = True
        ' 
        ' Label2
        ' 
        Label2.Dock = DockStyle.Fill
        Label2.Font = New Font("Webdings", 48.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(2))
        Label2.Location = New Point(404, 2)
        Label2.Name = "Label2"
        Label2.Size = New Size(391, 222)
        Label2.TabIndex = 1
        Label2.Text = "c"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        Label2.UseCompatibleTextRendering = True
        ' 
        ' Label1
        ' 
        Label1.Dock = DockStyle.Fill
        Label1.Font = New Font("Webdings", 48.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(2))
        Label1.Location = New Point(5, 2)
        Label1.Name = "Label1"
        Label1.Size = New Size(391, 222)
        Label1.TabIndex = 0
        Label1.Text = "c"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        Label1.UseCompatibleTextRendering = True
        ' 
        ' Timer1
        ' 
        Timer1.Interval = 750
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(TableLayoutPanel1)
        Name = "Form2"
        Text = "Form2"
        TableLayoutPanel1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Timer1 As Timer
End Class
