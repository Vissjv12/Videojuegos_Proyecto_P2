Namespace WinAppLaberynth

    Partial Class frmMenu

        ''' <summary>
        ''' Variable del diseñador necesaria.
        ''' </summary>
        Private components As System.ComponentModel.IContainer = Nothing

        ''' <summary>
        ''' Limpiar los recursos que se estén usando.
        ''' </summary>
        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso (components IsNot Nothing) Then
                components.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

#Region "Código generado por el Diseñador de Windows Forms"

        Private Sub InitializeComponent()
            Me.grbMenu = New System.Windows.Forms.GroupBox()
            Me.btnExit = New System.Windows.Forms.Button()
            Me.btnBeginnerAutomaticLeft = New System.Windows.Forms.Button()
            Me.btnBeginnerManual = New System.Windows.Forms.Button()
            Me.grbMenu.SuspendLayout()
            Me.SuspendLayout()
            '
            'grbMenu
            '
            Me.grbMenu.Controls.Add(Me.btnExit)
            Me.grbMenu.Controls.Add(Me.btnBeginnerAutomaticLeft)
            Me.grbMenu.Controls.Add(Me.btnBeginnerManual)
            Me.grbMenu.Location = New System.Drawing.Point(14, 17)
            Me.grbMenu.Name = "grbMenu"
            Me.grbMenu.Size = New System.Drawing.Size(427, 195)
            Me.grbMenu.TabIndex = 0
            Me.grbMenu.TabStop = False
            '
            'btnBeginnerManual
            '
            Me.btnBeginnerManual.Location = New System.Drawing.Point(16, 21)
            Me.btnBeginnerManual.Name = "btnBeginnerManual"
            Me.btnBeginnerManual.Size = New System.Drawing.Size(396, 45)
            Me.btnBeginnerManual.TabIndex = 0
            Me.btnBeginnerManual.Text = "Laberinto Nivel Principiante Manual"
            Me.btnBeginnerManual.UseVisualStyleBackColor = True
            AddHandler Me.btnBeginnerManual.Click, AddressOf Me.btnBeginnerManual_Click
            '
            'btnBeginnerAutomaticLeft
            '
            Me.btnBeginnerAutomaticLeft.Location = New System.Drawing.Point(16, 72)
            Me.btnBeginnerAutomaticLeft.Name = "btnBeginnerAutomaticLeft"
            Me.btnBeginnerAutomaticLeft.Size = New System.Drawing.Size(396, 51)
            Me.btnBeginnerAutomaticLeft.TabIndex = 1
            Me.btnBeginnerAutomaticLeft.Text = "Laberinto Nivel Principiante Automático (Regla de la Mano Izquierda)"
            Me.btnBeginnerAutomaticLeft.UseVisualStyleBackColor = True
            AddHandler Me.btnBeginnerAutomaticLeft.Click, AddressOf Me.btnBeginnerAutomaticLeft_Click
            '
            'btnExit
            '
            Me.btnExit.Location = New System.Drawing.Point(16, 129)
            Me.btnExit.Name = "btnExit"
            Me.btnExit.Size = New System.Drawing.Size(396, 45)
            Me.btnExit.TabIndex = 2
            Me.btnExit.Text = "Salir"
            Me.btnExit.UseVisualStyleBackColor = True
            AddHandler Me.btnExit.Click, AddressOf Me.btnExit_Click
            '
            'frmMenu
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0F, 16.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(457, 225)
            Me.Controls.Add(Me.grbMenu)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
            Me.MaximizeBox = False
            Me.Name = "frmMenu"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Menú principal"
            AddHandler Me.Load, AddressOf Me.frmMenu_Load
            Me.grbMenu.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private grbMenu As System.Windows.Forms.GroupBox
        Private btnBeginnerManual As System.Windows.Forms.Button
        Private btnBeginnerAutomaticLeft As System.Windows.Forms.Button
        Private btnExit As System.Windows.Forms.Button

    End Class

End Namespace
