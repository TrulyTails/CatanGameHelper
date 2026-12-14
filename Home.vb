Public Class Home

    Public redPlayer As String
    Public bluePlayer As String
    Public orangePlayer As String
    Public whitePlayer As String


    Public Sub Name_Selection(sender As Object, e As EventArgs) Handles txtRedPlayer.TextChanged, txtBluePlayer.TextChanged, txtRedPlayer.TextChanged, txtWhitePlayer.TextChanged
        redPlayer = txtRedPlayer.Text
        bluePlayer = txtBluePlayer.Text
        orangePlayer = txtOrangePlayer.Text
        whitePlayer = txtWhitePlayer.Text
    End Sub


    Private Sub Home_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnContinue_Click(sender As Object, e As EventArgs) Handles btnContinue.Click
        GamePage.Show()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub
End Class