<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class GamePage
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(GamePage))
        Button1 = New Button()
        lblRedPlayer = New Label()
        lblBluePlayer = New Label()
        lblOrangePlayer = New Label()
        lblWhitePlayer = New Label()
        picBrick = New PictureBox()
        picOre = New PictureBox()
        picSheep = New PictureBox()
        picWood = New PictureBox()
        picGrain = New PictureBox()
        txtRoll = New TextBox()
        lblRolledPrompt = New Label()
        btnRoll = New Button()
        lstRolls = New ListBox()
        Button2 = New Button()
        CType(picBrick, ComponentModel.ISupportInitialize).BeginInit()
        CType(picOre, ComponentModel.ISupportInitialize).BeginInit()
        CType(picSheep, ComponentModel.ISupportInitialize).BeginInit()
        CType(picWood, ComponentModel.ISupportInitialize).BeginInit()
        CType(picGrain, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(1167, 12)
        Button1.Name = "Button1"
        Button1.Size = New Size(94, 29)
        Button1.TabIndex = 0
        Button1.Text = "Button1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' lblRedPlayer
        ' 
        lblRedPlayer.Anchor = AnchorStyles.None
        lblRedPlayer.AutoSize = True
        lblRedPlayer.BackColor = Color.IndianRed
        lblRedPlayer.Font = New Font("Garamond", 18F)
        lblRedPlayer.Location = New Point(117, 63)
        lblRedPlayer.Name = "lblRedPlayer"
        lblRedPlayer.Size = New Size(92, 34)
        lblRedPlayer.TabIndex = 5
        lblRedPlayer.Text = "Label1"
        ' 
        ' lblBluePlayer
        ' 
        lblBluePlayer.Anchor = AnchorStyles.None
        lblBluePlayer.AutoSize = True
        lblBluePlayer.BackColor = Color.SteelBlue
        lblBluePlayer.Font = New Font("Garamond", 18F)
        lblBluePlayer.Location = New Point(278, 63)
        lblBluePlayer.Name = "lblBluePlayer"
        lblBluePlayer.Size = New Size(92, 34)
        lblBluePlayer.TabIndex = 6
        lblBluePlayer.Text = "Label2"
        ' 
        ' lblOrangePlayer
        ' 
        lblOrangePlayer.Anchor = AnchorStyles.None
        lblOrangePlayer.AutoSize = True
        lblOrangePlayer.BackColor = Color.SandyBrown
        lblOrangePlayer.Font = New Font("Garamond", 18F)
        lblOrangePlayer.Location = New Point(442, 63)
        lblOrangePlayer.Name = "lblOrangePlayer"
        lblOrangePlayer.Size = New Size(92, 34)
        lblOrangePlayer.TabIndex = 7
        lblOrangePlayer.Text = "Label3"
        ' 
        ' lblWhitePlayer
        ' 
        lblWhitePlayer.Anchor = AnchorStyles.None
        lblWhitePlayer.AutoSize = True
        lblWhitePlayer.BackColor = Color.Snow
        lblWhitePlayer.Font = New Font("Garamond", 18F)
        lblWhitePlayer.Location = New Point(593, 63)
        lblWhitePlayer.Name = "lblWhitePlayer"
        lblWhitePlayer.Size = New Size(92, 34)
        lblWhitePlayer.TabIndex = 8
        lblWhitePlayer.Text = "Label4"
        ' 
        ' picBrick
        ' 
        picBrick.Image = CType(resources.GetObject("picBrick.Image"), Image)
        picBrick.Location = New Point(309, 360)
        picBrick.Name = "picBrick"
        picBrick.Size = New Size(145, 181)
        picBrick.SizeMode = PictureBoxSizeMode.StretchImage
        picBrick.TabIndex = 9
        picBrick.TabStop = False
        ' 
        ' picOre
        ' 
        picOre.Image = CType(resources.GetObject("picOre.Image"), Image)
        picOre.Location = New Point(1054, 360)
        picOre.Name = "picOre"
        picOre.Size = New Size(145, 181)
        picOre.SizeMode = PictureBoxSizeMode.StretchImage
        picOre.TabIndex = 10
        picOre.TabStop = False
        ' 
        ' picSheep
        ' 
        picSheep.Image = CType(resources.GetObject("picSheep.Image"), Image)
        picSheep.Location = New Point(806, 360)
        picSheep.Name = "picSheep"
        picSheep.Size = New Size(145, 181)
        picSheep.SizeMode = PictureBoxSizeMode.StretchImage
        picSheep.TabIndex = 11
        picSheep.TabStop = False
        ' 
        ' picWood
        ' 
        picWood.Image = CType(resources.GetObject("picWood.Image"), Image)
        picWood.Location = New Point(64, 360)
        picWood.Name = "picWood"
        picWood.Size = New Size(145, 181)
        picWood.SizeMode = PictureBoxSizeMode.StretchImage
        picWood.TabIndex = 12
        picWood.TabStop = False
        ' 
        ' picGrain
        ' 
        picGrain.Image = CType(resources.GetObject("picGrain.Image"), Image)
        picGrain.Location = New Point(552, 360)
        picGrain.Name = "picGrain"
        picGrain.Size = New Size(145, 181)
        picGrain.SizeMode = PictureBoxSizeMode.StretchImage
        picGrain.TabIndex = 13
        picGrain.TabStop = False
        ' 
        ' txtRoll
        ' 
        txtRoll.AccessibleRole = AccessibleRole.None
        txtRoll.Anchor = AnchorStyles.None
        txtRoll.Font = New Font("Garamond", 18F)
        txtRoll.Location = New Point(602, 312)
        txtRoll.MaxLength = 2
        txtRoll.Name = "txtRoll"
        txtRoll.Size = New Size(48, 41)
        txtRoll.TabIndex = 14
        ' 
        ' lblRolledPrompt
        ' 
        lblRolledPrompt.Anchor = AnchorStyles.None
        lblRolledPrompt.AutoSize = True
        lblRolledPrompt.Font = New Font("Garamond", 18F)
        lblRolledPrompt.Location = New Point(579, 275)
        lblRolledPrompt.Name = "lblRolledPrompt"
        lblRolledPrompt.Size = New Size(90, 34)
        lblRolledPrompt.TabIndex = 15
        lblRolledPrompt.Text = "Rolled"
        ' 
        ' btnRoll
        ' 
        btnRoll.BackColor = Color.WhiteSmoke
        btnRoll.Font = New Font("Garamond", 18F)
        btnRoll.Location = New Point(579, 194)
        btnRoll.Name = "btnRoll"
        btnRoll.Size = New Size(90, 62)
        btnRoll.TabIndex = 16
        btnRoll.Text = "Roll"
        btnRoll.UseVisualStyleBackColor = False
        ' 
        ' lstRolls
        ' 
        lstRolls.FormattingEnabled = True
        lstRolls.Location = New Point(535, 596)
        lstRolls.Name = "lstRolls"
        lstRolls.Size = New Size(150, 104)
        lstRolls.TabIndex = 17
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(747, 596)
        Button2.Name = "Button2"
        Button2.Size = New Size(94, 50)
        Button2.TabIndex = 18
        Button2.Text = "see rolls"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' GamePage
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Silver
        ClientSize = New Size(1273, 770)
        Controls.Add(Button2)
        Controls.Add(lstRolls)
        Controls.Add(btnRoll)
        Controls.Add(lblRolledPrompt)
        Controls.Add(txtRoll)
        Controls.Add(picGrain)
        Controls.Add(picWood)
        Controls.Add(picSheep)
        Controls.Add(picOre)
        Controls.Add(picBrick)
        Controls.Add(lblWhitePlayer)
        Controls.Add(lblOrangePlayer)
        Controls.Add(lblBluePlayer)
        Controls.Add(lblRedPlayer)
        Controls.Add(Button1)
        Name = "GamePage"
        StartPosition = FormStartPosition.CenterScreen
        Text = "GamePage"
        CType(picBrick, ComponentModel.ISupportInitialize).EndInit()
        CType(picOre, ComponentModel.ISupportInitialize).EndInit()
        CType(picSheep, ComponentModel.ISupportInitialize).EndInit()
        CType(picWood, ComponentModel.ISupportInitialize).EndInit()
        CType(picGrain, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents lblRedPlayer As Label
    Friend WithEvents lblBluePlayer As Label
    Friend WithEvents lblOrangePlayer As Label
    Friend WithEvents lblWhitePlayer As Label
    Friend WithEvents picBrick As PictureBox
    Friend WithEvents picOre As PictureBox
    Friend WithEvents picSheep As PictureBox
    Friend WithEvents picWood As PictureBox
    Friend WithEvents picGrain As PictureBox
    Friend WithEvents txtRoll As TextBox
    Friend WithEvents lblRolledPrompt As Label
    Friend WithEvents btnRoll As Button
    Friend WithEvents lstRolls As ListBox
    Friend WithEvents Button2 As Button

End Class
