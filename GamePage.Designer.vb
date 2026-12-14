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
        Button1 = New Button()
        lblRedPlayer = New Label()
        lblBluePlayer = New Label()
        lblOrangePlayer = New Label()
        lblWhitePlayer = New Label()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(694, 409)
        Button1.Name = "Button1"
        Button1.Size = New Size(94, 29)
        Button1.TabIndex = 0
        Button1.Text = "Button1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' lblRedPlayer
        ' 
        lblRedPlayer.AutoSize = True
        lblRedPlayer.Location = New Point(124, 63)
        lblRedPlayer.Name = "lblRedPlayer"
        lblRedPlayer.Size = New Size(53, 20)
        lblRedPlayer.TabIndex = 5
        lblRedPlayer.Text = "Label1"
        ' 
        ' lblBluePlayer
        ' 
        lblBluePlayer.AutoSize = True
        lblBluePlayer.Location = New Point(252, 63)
        lblBluePlayer.Name = "lblBluePlayer"
        lblBluePlayer.Size = New Size(53, 20)
        lblBluePlayer.TabIndex = 6
        lblBluePlayer.Text = "Label2"
        ' 
        ' lblOrangePlayer
        ' 
        lblOrangePlayer.AutoSize = True
        lblOrangePlayer.Location = New Point(388, 63)
        lblOrangePlayer.Name = "lblOrangePlayer"
        lblOrangePlayer.Size = New Size(53, 20)
        lblOrangePlayer.TabIndex = 7
        lblOrangePlayer.Text = "Label3"
        ' 
        ' lblWhitePlayer
        ' 
        lblWhitePlayer.AutoSize = True
        lblWhitePlayer.Location = New Point(515, 63)
        lblWhitePlayer.Name = "lblWhitePlayer"
        lblWhitePlayer.Size = New Size(53, 20)
        lblWhitePlayer.TabIndex = 8
        lblWhitePlayer.Text = "Label4"
        ' 
        ' GamePage
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1273, 770)
        Controls.Add(lblWhitePlayer)
        Controls.Add(lblOrangePlayer)
        Controls.Add(lblBluePlayer)
        Controls.Add(lblRedPlayer)
        Controls.Add(Button1)
        Name = "GamePage"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents lblRedPlayer As Label
    Friend WithEvents lblBluePlayer As Label
    Friend WithEvents lblOrangePlayer As Label
    Friend WithEvents lblWhitePlayer As Label

End Class
