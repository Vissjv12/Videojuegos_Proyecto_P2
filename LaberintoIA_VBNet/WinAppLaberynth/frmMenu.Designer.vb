Namespace WinAppLaberynth
    Partial Class frmMenu
        Inherits System.Windows.Forms.Form

        Private components As System.ComponentModel.IContainer = Nothing

        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing AndAlso (components IsNot Nothing) Then
                components.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Sub InitializeComponent()
            Me.grbMenu = New System.Windows.Forms.GroupBox()
            Me.btnExit = New System.Windows.Forms.Button()
            Me.btnBeginnerAutomatic = New System.Windows.Forms.Button()
            Me.btnBeginnerManual = New System.Windows.Forms.Button()
            Me.grbMenu.SuspendLayout()
            Me.SuspendLayout()
            '
            ' grbMenu
            '
            Me.grbMenu.Controls.Add(Me.btnExit)
            Me.grbMenu.Controls.Add(Me.btnBeginnerAutomatic)
            Me.grbMenu.Controls.Add(Me.btnBeginnerManual)
            Me.grbMenu.Location = New System.Drawing.Point(14, 17)
            Me.grbMenu.Name = "grbMenu"
            Me.grbMenu.Size = New System.Drawing.Size(427, 189)
            Me.grbMenu.TabIndex = 0
            Me.grbMenu.TabStop = False
            '
            ' btnExit
            '
            Me.btnExit.Location = New System.Drawing.Point(16, 129)
            Me.btnExit.Name = "btnExit"
            Me.btnExit.Size = New System.Drawing.Size(396, 45)
            Me.btnExit.TabIndex = 2
            Me.btnExit.Text = "Salir"
            Me.btnExit.UseVisualStyleBackColor = True
            AddHandler Me.btnExit.Click, AddressOf Me.btnExit_Click
            '
            ' btnBeginnerAutomatic
            '
            Me.btnBeginnerAutomatic.Location = New System.Drawing.Point(16, 72)
            Me.btnBeginnerAutomatic.Name = "btnBeginnerAutomatic"
            Me.btnBeginnerAutomatic.Size = New System.Drawing.Size(396, 51)
            Me.btnBeginnerAutomatic.TabIndex = 1
            Me.btnBeginnerAutomatic.Text = "Laberinto Nivel Principiante Automático (Regla de la Mano Derecha)"
            Me.btnBeginnerAutomatic.UseVisualStyleBackColor = True
            AddHandler Me.btnBeginnerAutomatic.Click, AddressOf Me.btnBeginnerAutomatic_Click
            '
            ' btnBeginnerManual
            '
            Me.btnBeginnerManual.Location = New System.Drawing.Point(16, 21)
            Me.btnBeginnerManual.Name = "btnBeginnerManual"
            Me.btnBeginnerManual.Size = New System.Drawing.Size(396, 45)
            Me.btnBeginnerManual.TabIndex = 0
            Me.btnBeginnerManual.Text = "Laberinto Nivel Principiante Manual"
            Me.btnBeginnerManual.UseVisualStyleBackColor = True
            AddHandler Me.btnBeginnerManual.Click, AddressOf Me.btnBeginnerManual_Click
            '
            ' frmMenu
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0F, 13.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(457, 217)
            Me.Controls.Add(Me.grbMenu)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
            Me.MaximizeBox = False
            Me.Name = "frmMenu"
            Me.Text = "Menú principal"
            AddHandler Me.Load, AddressOf Me.frmMenu_Load
            Me.grbMenu.ResumeLayout(False)
            Me.ResumeLayout(False)
        End Sub

        Private grbMenu As System.Windows.Forms.GroupBox
        Private btnBeginnerAutomatic As System.Windows.Forms.Button
        Private btnBeginnerManual As System.Windows.Forms.Button
        Private btnExit As System.Windows.Forms.Button
    End Class
End Namespace
