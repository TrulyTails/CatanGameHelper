Public Class GamePage
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        HexTest.Show()
    End Sub



    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.DoubleBuffered = True

        lblRedPlayer.Text = Home.redPlayer
        lblBluePlayer.Text = Home.bluePlayer
        lblOrangePlayer.Text = Home.orangePlayer
        lblWhitePlayer.Text = Home.whitePlayer
    End Sub



End Class
