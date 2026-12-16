Namespace WinAppLaberynth

    Partial Class frmBeginnerManual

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
            Me.picCheese = New System.Windows.Forms.PictureBox()
            Me.picWalker = New System.Windows.Forms.PictureBox()
            Me.picMouse = New System.Windows.Forms.PictureBox()
            Me.picLaberynth = New System.Windows.Forms.PictureBox()
            Me.txtData = New System.Windows.Forms.TextBox()
            CType(Me.picCheese, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.picWalker, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.picMouse, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.picLaberynth, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'picCheese
            '
            Me.picCheese.Location = New System.Drawing.Point(528, 498)
            Me.picCheese.Name = "picCheese"
            Me.picCheese.Size = New System.Drawing.Size(75, 75)
            Me.picCheese.TabIndex = 15
            Me.picCheese.TabStop = False
            '
            'picWalker
            '
            Me.picWalker.Location = New System.Drawing.Point(192, 43)
            Me.picWalker.Name = "picWalker"
            Me.picWalker.Size = New System.Drawing.Size(25, 25)
            Me.picWalker.TabIndex = 14
            Me.picWalker.TabStop = False
            AddHandler Me.picWalker.Click, AddressOf Me.picWalker_Click
            '
            'picMouse
            '
            Me.picMouse.Location = New System.Drawing.Point(62, 13)
            Me.picMouse.Name = "picMouse"
            Me.picMouse.Size = New System.Drawing.Size(75, 105)
            Me.picMouse.TabIndex = 13
            Me.picMouse.TabStop = False
            '
            'picLaberynth
            '
            Me.picLaberynth.Location = New System.Drawing.Point(141, 17)
            Me.picLaberynth.Name = "picLaberynth"
            Me.picLaberynth.Size = New System.Drawing.Size(475, 475)
            Me.picLaberynth.TabIndex = 12
            Me.picLaberynth.TabStop = False
            '
            'txtData
            '
            Me.txtData.Enabled = False
            Me.txtData.Location = New System.Drawing.Point(717, 119)
            Me.txtData.Multiline = True
            Me.txtData.Name = "txtData"
            Me.txtData.Size = New System.Drawing.Size(236, 214)
            Me.txtData.TabIndex = 16
            '
            'frmBeginnerManual
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0F, 13.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(637, 585)
            Me.Controls.Add(Me.txtData)
            Me.Controls.Add(Me.picCheese)
            Me.Controls.Add(Me.picWalker)
            Me.Controls.Add(Me.picMouse)
            Me.Controls.Add(Me.picLaberynth)
            Me.Margin = New System.Windows.Forms.Padding(2)
            Me.Name = "frmBeginnerManual"
            Me.Text = "Laberinto Principiante"
            AddHandler Me.Load, AddressOf Me.frmLaberynth_Load
            AddHandler Me.KeyDown, AddressOf Me.frmLaberynth_KeyDown
            AddHandler Me.FormClosed, AddressOf Me.frmLaberynth_FormClosed
            CType(Me.picCheese, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.picWalker, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.picMouse, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.picLaberynth, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private picCheese As System.Windows.Forms.PictureBox
        Private picWalker As System.Windows.Forms.PictureBox
        Private picMouse As System.Windows.Forms.PictureBox
        Private picLaberynth As System.Windows.Forms.PictureBox
        Private txtData As System.Windows.Forms.TextBox

    End Class

End Namespace
