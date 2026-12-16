Namespace WinAppLaberynth

    Partial Class frmBeginnerAutomaticLeft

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
            Me.components = New System.ComponentModel.Container()
            Me.txtDirection = New System.Windows.Forms.TextBox()
            Me.btnExit = New System.Windows.Forms.Button()
            Me.btnSolve = New System.Windows.Forms.Button()
            Me.txtData = New System.Windows.Forms.TextBox()
            Me.picCheese = New System.Windows.Forms.PictureBox()
            Me.picWalker = New System.Windows.Forms.PictureBox()
            Me.picMouse = New System.Windows.Forms.PictureBox()
            Me.picLaberynth = New System.Windows.Forms.PictureBox()
            Me.tmrBeginner = New System.Windows.Forms.Timer(Me.components)
            CType(Me.picCheese, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.picWalker, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.picMouse, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.picLaberynth, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'txtDirection
            '
            Me.txtDirection.Location = New System.Drawing.Point(6, 242)
            Me.txtDirection.Name = "txtDirection"
            Me.txtDirection.Size = New System.Drawing.Size(100, 20)
            Me.txtDirection.TabIndex = 32
            Me.txtDirection.Visible = False
            '
            'btnExit
            '
            Me.btnExit.Location = New System.Drawing.Point(13, 179)
            Me.btnExit.Name = "btnExit"
            Me.btnExit.Size = New System.Drawing.Size(90, 42)
            Me.btnExit.TabIndex = 31
            Me.btnExit.Text = "Salir"
            Me.btnExit.UseVisualStyleBackColor = True
            AddHandler Me.btnExit.Click, AddressOf Me.btnExit_Click
            '
            'btnSolve
            '
            Me.btnSolve.Location = New System.Drawing.Point(13, 131)
            Me.btnSolve.Name = "btnSolve"
            Me.btnSolve.Size = New System.Drawing.Size(90, 42)
            Me.btnSolve.TabIndex = 30
            Me.btnSolve.Text = "Resolver"
            Me.btnSolve.UseVisualStyleBackColor = True
            AddHandler Me.btnSolve.Click, AddressOf Me.btnSolve_Click
            '
            'txtData
            '
            Me.txtData.Enabled = False
            Me.txtData.Location = New System.Drawing.Point(684, 131)
            Me.txtData.Multiline = True
            Me.txtData.Name = "txtData"
            Me.txtData.Size = New System.Drawing.Size(236, 214)
            Me.txtData.TabIndex = 29
            '
            'picCheese
            '
            Me.picCheese.Location = New System.Drawing.Point(521, 497)
            Me.picCheese.Name = "picCheese"
            Me.picCheese.Size = New System.Drawing.Size(75, 75)
            Me.picCheese.TabIndex = 28
            Me.picCheese.TabStop = False
            '
            'picWalker
            '
            Me.picWalker.Location = New System.Drawing.Point(185, 42)
            Me.picWalker.Name = "picWalker"
            Me.picWalker.Size = New System.Drawing.Size(25, 25)
            Me.picWalker.TabIndex = 27
            Me.picWalker.TabStop = False
            '
            'picMouse
            '
            Me.picMouse.Location = New System.Drawing.Point(55, 12)
            Me.picMouse.Name = "picMouse"
            Me.picMouse.Size = New System.Drawing.Size(75, 105)
            Me.picMouse.TabIndex = 26
            Me.picMouse.TabStop = False
            '
            'picLaberynth
            '
            Me.picLaberynth.Location = New System.Drawing.Point(134, 16)
            Me.picLaberynth.Name = "picLaberynth"
            Me.picLaberynth.Size = New System.Drawing.Size(475, 475)
            Me.picLaberynth.TabIndex = 25
            Me.picLaberynth.TabStop = False
            '
            'tmrBeginner
            '
            Me.tmrBeginner.Interval = 50
            AddHandler Me.tmrBeginner.Tick, AddressOf Me.tmrBeginner_Tick
            '
            'frmBeginnerAutomaticLeft
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0F, 13.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(632, 585)
            Me.Controls.Add(Me.txtDirection)
            Me.Controls.Add(Me.btnExit)
            Me.Controls.Add(Me.btnSolve)
            Me.Controls.Add(Me.txtData)
            Me.Controls.Add(Me.picCheese)
            Me.Controls.Add(Me.picWalker)
            Me.Controls.Add(Me.picMouse)
            Me.Controls.Add(Me.picLaberynth)
            Me.Name = "frmBeginnerAutomaticLeft"
            Me.Text = "Laberinto Principiante - Regla de la Mano Izquierda"
            AddHandler Me.Load, AddressOf Me.frmBeginnerAutomaticLeft_Load
            CType(Me.picCheese, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.picWalker, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.picMouse, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.picLaberynth, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private txtDirection As System.Windows.Forms.TextBox
        Private btnExit As System.Windows.Forms.Button
        Private btnSolve As System.Windows.Forms.Button
        Private txtData As System.Windows.Forms.TextBox
        Private picCheese As System.Windows.Forms.PictureBox
        Private picWalker As System.Windows.Forms.PictureBox
        Private picMouse As System.Windows.Forms.PictureBox
        Private picLaberynth As System.Windows.Forms.PictureBox
        Private tmrBeginner As System.Windows.Forms.Timer

    End Class

End Namespace
