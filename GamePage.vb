Imports System.Security.Cryptography

Public Class GamePage
    'keep track of the rolls during the game
    Public rolls As New List(Of Integer)

    Public rng As New Random()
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

    Private Sub btnRoll_Click(sender As Object, e As EventArgs) Handles btnRoll.Click
        Dim diceRoll As Integer = rng.Next(2, 13)

        txtRoll.Text = diceRoll
        rolls.Add(txtRoll.Text)
    End Sub

    Private Sub manualRoll(sender As Object, e As EventArgs) Handles txtRoll.TextChanged

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        lstRolls.Items.Clear()
        For Each roll As Integer In rolls
            lstRolls.Items.Add(roll)
        Next
    End Sub
End Class
