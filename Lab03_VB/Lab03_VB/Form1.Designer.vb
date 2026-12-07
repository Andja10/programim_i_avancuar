<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblTopi = New Label()
        btnX = New Button()
        btnY = New Button()
        btnRastesisht = New Button()
        btnRivendos = New Button()
        nudHapi = New NumericUpDown()
        lblStatus = New Label()
        CType(nudHapi, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTopi
        ' 
        lblTopi.AutoSize = True
        lblTopi.Font = New Font("Lucida Bright", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTopi.Location = New Point(285, 168)
        lblTopi.Name = "lblTopi"
        lblTopi.Size = New Size(43, 22)
        lblTopi.TabIndex = 0
        lblTopi.Text = "FTI"
        ' 
        ' btnX
        ' 
        btnX.BackColor = Color.LightPink
        btnX.Location = New Point(35, 32)
        btnX.Name = "btnX"
        btnX.Size = New Size(75, 23)
        btnX.TabIndex = 1
        btnX.Text = "Leviz X"
        btnX.UseVisualStyleBackColor = False
        ' 
        ' btnY
        ' 
        btnY.BackColor = Color.LightPink
        btnY.Location = New Point(35, 71)
        btnY.Name = "btnY"
        btnY.Size = New Size(75, 23)
        btnY.TabIndex = 2
        btnY.Text = "Leviz Y"
        btnY.UseVisualStyleBackColor = False
        ' 
        ' btnRastesisht
        ' 
        btnRastesisht.BackColor = Color.LightPink
        btnRastesisht.Location = New Point(35, 109)
        btnRastesisht.Name = "btnRastesisht"
        btnRastesisht.Size = New Size(107, 23)
        btnRastesisht.TabIndex = 3
        btnRastesisht.Text = "Leviz Rastesisht"
        btnRastesisht.UseVisualStyleBackColor = False
        ' 
        ' btnRivendos
        ' 
        btnRivendos.BackColor = Color.LightPink
        btnRivendos.Location = New Point(35, 156)
        btnRivendos.Name = "btnRivendos"
        btnRivendos.Size = New Size(75, 23)
        btnRivendos.TabIndex = 4
        btnRivendos.Text = "Rivendos"
        btnRivendos.UseVisualStyleBackColor = False
        ' 
        ' nudHapi
        ' 
        nudHapi.BackColor = Color.Pink
        nudHapi.InterceptArrowKeys = False
        nudHapi.Location = New Point(35, 263)
        nudHapi.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        nudHapi.Name = "nudHapi"
        nudHapi.Size = New Size(120, 23)
        nudHapi.TabIndex = 5
        nudHapi.Value = New Decimal(New Integer() {20, 0, 0, 0})
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(45, 308)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(51, 15)
        lblStatus.TabIndex = 6
        lblStatus.Text = "X: 0, Y: 0"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.MistyRose
        ClientSize = New Size(534, 394)
        Controls.Add(lblStatus)
        Controls.Add(nudHapi)
        Controls.Add(btnRivendos)
        Controls.Add(btnRastesisht)
        Controls.Add(btnY)
        Controls.Add(btnX)
        Controls.Add(lblTopi)
        ForeColor = Color.Black
        Name = "Form1"
        Text = "Form1"
        CType(nudHapi, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTopi As Label
    Friend WithEvents btnX As Button
    Friend WithEvents btnY As Button
    Friend WithEvents btnRastesisht As Button
    Friend WithEvents btnRivendos As Button
    Friend WithEvents nudHapi As NumericUpDown
    Friend WithEvents lblStatus As Label

End Class
