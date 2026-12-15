Imports System.IO

Namespace WinAppLaberynth
    Partial Class frmBeginnerAutomaticRight
        Inherits System.Windows.Forms.Form

        Private components As System.ComponentModel.IContainer = Nothing

        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing AndAlso (components IsNot Nothing) Then
                components.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Shared Function LoadResourceImage(ByVal fileName As String) As System.Drawing.Image
            Dim imgPath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", fileName)
            If File.Exists(imgPath) Then
                Return System.Drawing.Image.FromFile(imgPath)
            End If
            Return Nothing
        End Function

        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Me.txtData = New System.Windows.Forms.TextBox()
            Me.picCheese = New System.Windows.Forms.PictureBox()
            Me.picWalker = New System.Windows.Forms.PictureBox()
            Me.picMouse = New System.Windows.Forms.PictureBox()
            Me.picLaberynth = New System.Windows.Forms.PictureBox()
            Me.txtDirection = New System.Windows.Forms.TextBox()
            Me.btnExit = New System.Windows.Forms.Button()
            Me.btnSolve = New System.Windows.Forms.Button()
            Me.tmrBeginner = New System.Windows.Forms.Timer(Me.components)
            CType(Me.picCheese, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.picWalker, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.picMouse, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.picLaberynth, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            ' txtData
            '
            Me.txtData.Enabled = False
            Me.txtData.Location = New System.Drawing.Point(691, 132)
            Me.txtData.Multiline = True
            Me.txtData.Name = "txtData"
            Me.txtData.Size = New System.Drawing.Size(236, 214)
            Me.txtData.TabIndex = 21
            '
            ' picCheese
            '
            Me.picCheese.Image = LoadResourceImage("ima_queso.gif")
            Me.picCheese.Location = New System.Drawing.Point(528, 498)
            Me.picCheese.Name = "picCheese"
            Me.picCheese.Size = New System.Drawing.Size(75, 75)
            Me.picCheese.TabIndex = 20
            Me.picCheese.TabStop = False
            '
            ' picWalker
            '
            Me.picWalker.Image = LoadResourceImage("picWalker.gif")
            Me.picWalker.Location = New System.Drawing.Point(192, 43)
            Me.picWalker.Name = "picWalker"
            Me.picWalker.Size = New System.Drawing.Size(25, 25)
            Me.picWalker.TabIndex = 19
            Me.picWalker.TabStop = False
            '
            ' picMouse
            '
            Me.picMouse.Image = LoadResourceImage("raton perez.jpg")
            Me.picMouse.Location = New System.Drawing.Point(62, 13)
            Me.picMouse.Name = "picMouse"
            Me.picMouse.Size = New System.Drawing.Size(75, 105)
            Me.picMouse.TabIndex = 18
            Me.picMouse.TabStop = False
            '
            ' picLaberynth
            '
            Me.picLaberynth.Image = LoadResourceImage("Laberinto1.jpg")
            Me.picLaberynth.Location = New System.Drawing.Point(141, 17)
            Me.picLaberynth.Name = "picLaberynth"
            Me.picLaberynth.Size = New System.Drawing.Size(475, 475)
            Me.picLaberynth.TabIndex = 17
            Me.picLaberynth.TabStop = False
            '
            ' txtDirection
            '
            Me.txtDirection.Location = New System.Drawing.Point(13, 243)
            Me.txtDirection.Name = "txtDirection"
            Me.txtDirection.Size = New System.Drawing.Size(100, 20)
            Me.txtDirection.TabIndex = 24
            Me.txtDirection.Visible = False
            AddHandler Me.txtDirection.TextChanged, AddressOf Me.txtDirection_TextChanged
            '
            ' btnExit
            '
            Me.btnExit.Location = New System.Drawing.Point(20, 180)
            Me.btnExit.Name = "btnExit"
            Me.btnExit.Size = New System.Drawing.Size(90, 42)
            Me.btnExit.TabIndex = 23
            Me.btnExit.Text = "Salir"
            Me.btnExit.UseVisualStyleBackColor = True
            AddHandler Me.btnExit.Click, AddressOf Me.btnExit_Click
            '
            ' btnSolve
            '
            Me.btnSolve.Location = New System.Drawing.Point(20, 132)
            Me.btnSolve.Name = "btnSolve"
            Me.btnSolve.Size = New System.Drawing.Size(90, 42)
            Me.btnSolve.TabIndex = 22
            Me.btnSolve.Text = "Resolver"
            Me.btnSolve.UseVisualStyleBackColor = True
            AddHandler Me.btnSolve.Click, AddressOf Me.btnSolve_Click
            '
            ' tmrBeginner
            '
            Me.tmrBeginner.Interval = 50
            AddHandler Me.tmrBeginner.Tick, AddressOf Me.tmrBeginner_Tick
            '
            ' frmBeginnerAutomaticRight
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
            Me.Margin = New System.Windows.Forms.Padding(2)
            Me.Name = "frmBeginnerAutomatic"
            Me.Text = "Laberinto Principiante"
            AddHandler Me.Load, AddressOf Me.frmBeginnerAutomatic_Load
            CType(Me.picCheese, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.picWalker, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.picMouse, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.picLaberynth, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()
        End Sub

        Private txtData As System.Windows.Forms.TextBox
        Private picCheese As System.Windows.Forms.PictureBox
        Private picWalker As System.Windows.Forms.PictureBox
        Private picMouse As System.Windows.Forms.PictureBox
        Private picLaberynth As System.Windows.Forms.PictureBox
        Private txtDirection As System.Windows.Forms.TextBox
        Private btnExit As System.Windows.Forms.Button
        Private btnSolve As System.Windows.Forms.Button
        Private tmrBeginner As System.Windows.Forms.Timer
    End Class
End Namespace
