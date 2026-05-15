<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Options
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.GbDificulty = New System.Windows.Forms.GroupBox()
        Me.RbAdvanced = New System.Windows.Forms.RadioButton()
        Me.RbIntermediate = New System.Windows.Forms.RadioButton()
        Me.RbBeginner = New System.Windows.Forms.RadioButton()
        Me.BtnOk = New System.Windows.Forms.Button()
        Me.BntCancel = New System.Windows.Forms.Button()
        Me.GbDificulty.SuspendLayout()
        Me.SuspendLayout()
        '
        'GbDificulty
        '
        Me.GbDificulty.Controls.Add(Me.RbAdvanced)
        Me.GbDificulty.Controls.Add(Me.RbIntermediate)
        Me.GbDificulty.Controls.Add(Me.RbBeginner)
        Me.GbDificulty.Location = New System.Drawing.Point(47, 50)
        Me.GbDificulty.Name = "GbDificulty"
        Me.GbDificulty.Size = New System.Drawing.Size(512, 357)
        Me.GbDificulty.TabIndex = 0
        Me.GbDificulty.TabStop = False
        Me.GbDificulty.Text = "Dificulty"
        '
        'RbAdvanced
        '
        Me.RbAdvanced.AutoSize = True
        Me.RbAdvanced.Location = New System.Drawing.Point(68, 263)
        Me.RbAdvanced.Name = "RbAdvanced"
        Me.RbAdvanced.Size = New System.Drawing.Size(297, 29)
        Me.RbAdvanced.TabIndex = 2
        Me.RbAdvanced.Text = "Advanced 24x24 99 mines"
        Me.RbAdvanced.UseVisualStyleBackColor = True
        '
        'RbIntermediate
        '
        Me.RbIntermediate.AutoSize = True
        Me.RbIntermediate.Location = New System.Drawing.Point(68, 176)
        Me.RbIntermediate.Name = "RbIntermediate"
        Me.RbIntermediate.Size = New System.Drawing.Size(319, 29)
        Me.RbIntermediate.TabIndex = 1
        Me.RbIntermediate.Text = "Intermediate 16x16 10 mines"
        Me.RbIntermediate.UseVisualStyleBackColor = True
        '
        'RbBeginner
        '
        Me.RbBeginner.AutoSize = True
        Me.RbBeginner.Checked = True
        Me.RbBeginner.Location = New System.Drawing.Point(68, 86)
        Me.RbBeginner.Name = "RbBeginner"
        Me.RbBeginner.Size = New System.Drawing.Size(263, 29)
        Me.RbBeginner.TabIndex = 0
        Me.RbBeginner.TabStop = True
        Me.RbBeginner.Text = "Beginner 7x7 10 mines"
        Me.RbBeginner.UseVisualStyleBackColor = True
        '
        'BtnOk
        '
        Me.BtnOk.Location = New System.Drawing.Point(57, 486)
        Me.BtnOk.Name = "BtnOk"
        Me.BtnOk.Size = New System.Drawing.Size(177, 75)
        Me.BtnOk.TabIndex = 1
        Me.BtnOk.Text = "OK"
        Me.BtnOk.UseVisualStyleBackColor = True
        '
        'BntCancel
        '
        Me.BntCancel.Location = New System.Drawing.Point(382, 486)
        Me.BntCancel.Name = "BntCancel"
        Me.BntCancel.Size = New System.Drawing.Size(177, 75)
        Me.BntCancel.TabIndex = 2
        Me.BntCancel.Text = "Cancel"
        Me.BntCancel.UseVisualStyleBackColor = True
        '
        'Options
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(628, 647)
        Me.Controls.Add(Me.BntCancel)
        Me.Controls.Add(Me.BtnOk)
        Me.Controls.Add(Me.GbDificulty)
        Me.Name = "Options"
        Me.Text = "Options"
        Me.GbDificulty.ResumeLayout(False)
        Me.GbDificulty.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GbDificulty As GroupBox
    Friend WithEvents RbAdvanced As RadioButton
    Friend WithEvents RbIntermediate As RadioButton
    Friend WithEvents RbBeginner As RadioButton
    Friend WithEvents BtnOk As Button
    Friend WithEvents BntCancel As Button
End Class
