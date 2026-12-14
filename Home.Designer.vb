<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Home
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Home))
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        txtWhitePlayer = New TextBox()
        txtOrangePlayer = New TextBox()
        txtBluePlayer = New TextBox()
        txtRedPlayer = New TextBox()
        btnContinue = New Button()
        btnRules = New Button()
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.None
        Label4.AutoSize = True
        Label4.BackColor = Color.Snow
        Label4.BorderStyle = BorderStyle.FixedSingle
        Label4.Font = New Font("Garamond", 18F)
        Label4.Location = New Point(458, 445)
        Label4.Name = "Label4"
        Label4.Size = New Size(165, 36)
        Label4.TabIndex = 16
        Label4.Text = "Player White"
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.None
        Label3.AutoSize = True
        Label3.BackColor = Color.SandyBrown
        Label3.BorderStyle = BorderStyle.FixedSingle
        Label3.Font = New Font("Garamond", 18F)
        Label3.Location = New Point(458, 372)
        Label3.Name = "Label3"
        Label3.Size = New Size(180, 36)
        Label3.TabIndex = 15
        Label3.Text = "Player Orange"
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.None
        Label2.AutoSize = True
        Label2.BackColor = Color.SteelBlue
        Label2.BorderStyle = BorderStyle.FixedSingle
        Label2.Font = New Font("Garamond", 18F)
        Label2.Location = New Point(458, 312)
        Label2.Name = "Label2"
        Label2.Size = New Size(147, 36)
        Label2.TabIndex = 14
        Label2.Text = "Player Blue"
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.None
        Label1.AutoSize = True
        Label1.BackColor = Color.IndianRed
        Label1.BorderStyle = BorderStyle.FixedSingle
        Label1.Font = New Font("Garamond", 18F)
        Label1.Location = New Point(458, 250)
        Label1.Name = "Label1"
        Label1.Size = New Size(141, 36)
        Label1.TabIndex = 13
        Label1.Text = "Player Red"
        ' 
        ' txtWhitePlayer
        ' 
        txtWhitePlayer.Anchor = AnchorStyles.None
        txtWhitePlayer.BackColor = Color.Snow
        txtWhitePlayer.BorderStyle = BorderStyle.FixedSingle
        txtWhitePlayer.Font = New Font("Segoe UI", 12F)
        txtWhitePlayer.Location = New Point(678, 445)
        txtWhitePlayer.Name = "txtWhitePlayer"
        txtWhitePlayer.Size = New Size(125, 34)
        txtWhitePlayer.TabIndex = 12
        ' 
        ' txtOrangePlayer
        ' 
        txtOrangePlayer.Anchor = AnchorStyles.None
        txtOrangePlayer.BackColor = Color.SandyBrown
        txtOrangePlayer.BorderStyle = BorderStyle.FixedSingle
        txtOrangePlayer.Font = New Font("Segoe UI", 12F)
        txtOrangePlayer.Location = New Point(678, 372)
        txtOrangePlayer.Name = "txtOrangePlayer"
        txtOrangePlayer.Size = New Size(125, 34)
        txtOrangePlayer.TabIndex = 11
        ' 
        ' txtBluePlayer
        ' 
        txtBluePlayer.Anchor = AnchorStyles.None
        txtBluePlayer.BackColor = Color.SteelBlue
        txtBluePlayer.BorderStyle = BorderStyle.FixedSingle
        txtBluePlayer.Font = New Font("Segoe UI", 12F)
        txtBluePlayer.Location = New Point(678, 312)
        txtBluePlayer.Name = "txtBluePlayer"
        txtBluePlayer.Size = New Size(125, 34)
        txtBluePlayer.TabIndex = 10
        ' 
        ' txtRedPlayer
        ' 
        txtRedPlayer.Anchor = AnchorStyles.None
        txtRedPlayer.BackColor = Color.IndianRed
        txtRedPlayer.BorderStyle = BorderStyle.FixedSingle
        txtRedPlayer.Font = New Font("Segoe UI", 12F)
        txtRedPlayer.Location = New Point(678, 250)
        txtRedPlayer.Name = "txtRedPlayer"
        txtRedPlayer.Size = New Size(125, 34)
        txtRedPlayer.TabIndex = 9
        ' 
        ' btnContinue
        ' 
        btnContinue.Anchor = AnchorStyles.None
        btnContinue.BackColor = Color.WhiteSmoke
        btnContinue.Font = New Font("Garamond", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnContinue.Location = New Point(562, 519)
        btnContinue.Name = "btnContinue"
        btnContinue.Size = New Size(165, 54)
        btnContinue.TabIndex = 19
        btnContinue.Text = "Continue"
        btnContinue.UseVisualStyleBackColor = False
        ' 
        ' btnRules
        ' 
        btnRules.Anchor = AnchorStyles.None
        btnRules.BackColor = Color.WhiteSmoke
        btnRules.Font = New Font("Garamond", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnRules.Location = New Point(733, 531)
        btnRules.Name = "btnRules"
        btnRules.Size = New Size(105, 42)
        btnRules.TabIndex = 20
        btnRules.Text = "Rules"
        btnRules.UseVisualStyleBackColor = False
        ' 
        ' btnExit
        ' 
        btnExit.Anchor = AnchorStyles.None
        btnExit.BackColor = Color.WhiteSmoke
        btnExit.Font = New Font("Garamond", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnExit.Location = New Point(451, 531)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(105, 42)
        btnExit.TabIndex = 21
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' Home
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1273, 770)
        Controls.Add(btnExit)
        Controls.Add(btnRules)
        Controls.Add(btnContinue)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtWhitePlayer)
        Controls.Add(txtOrangePlayer)
        Controls.Add(txtBluePlayer)
        Controls.Add(txtRedPlayer)
        Name = "Home"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Home"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtWhitePlayer As TextBox
    Friend WithEvents txtOrangePlayer As TextBox
    Friend WithEvents txtBluePlayer As TextBox
    Friend WithEvents txtRedPlayer As TextBox
    Friend WithEvents btnContinue As Button
    Friend WithEvents btnRules As Button
    Friend WithEvents btnExit As Button
End Class
