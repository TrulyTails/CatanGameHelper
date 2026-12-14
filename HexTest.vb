Imports System.Drawing
Imports System.Drawing.Drawing2D
Public Class HexTest
    Private Const HexRadius As Single = 45.0F

    ' Represents a single Catan tile
    Private Class CatanTile
        Public Property Terrain As String
        Public Property TileColor As Color
        Public Property NumberToken As Integer
    End Class

    Private BoardTiles As New List(Of CatanTile)
    Private Rng As New Random()

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.Text = "CATAN Board Generator (Click to Shuffle)"
        Me.Size = New Size(650, 600)
        GenerateBoard()
    End Sub

    ' Click anywhere on the form to generate a new random board
    Private Sub Form1_Click(sender As Object, e As EventArgs) Handles Me.Click
        GenerateBoard()
        Me.Invalidate() ' Triggers Form1_Paint to redraw
    End Sub

    Private Sub GenerateBoard()
        BoardTiles.Clear()

        ' 1. Official 19 terrain tiles
        Dim terrains As New List(Of (Name As String, Col As Color)) From {
            ("Forest", Color.ForestGreen), ("Forest", Color.ForestGreen), ("Forest", Color.ForestGreen), ("Forest", Color.ForestGreen),
            ("Pasture", Color.LawnGreen), ("Pasture", Color.LawnGreen), ("Pasture", Color.LawnGreen), ("Pasture", Color.LawnGreen),
            ("Fields", Color.Gold), ("Fields", Color.Gold), ("Fields", Color.Gold), ("Fields", Color.Gold),
            ("Hills", Color.Sienna), ("Hills", Color.Sienna), ("Hills", Color.Sienna),
            ("Mountains", Color.SlateGray), ("Mountains", Color.SlateGray), ("Mountains", Color.SlateGray),
            ("Desert", Color.Wheat)
        }

        ' 2. Official 18 number tokens (excludes 7)
        Dim numbers As New List(Of Integer) From {
            2, 3, 3, 4, 4, 5, 5, 6, 6, 8, 8, 9, 9, 10, 10, 11, 11, 12
        }

        ' Shuffle both lists
        terrains = terrains.OrderBy(Function(x) Rng.Next()).ToList()
        numbers = numbers.OrderBy(Function(x) Rng.Next()).ToList()

        ' Pair terrains with number tokens (Desert gets 0)
        Dim numIndex As Integer = 0
        For Each t In terrains
            Dim token As Integer = 0
            If t.Name <> "Desert" Then
                token = numbers(numIndex)
                numIndex += 1
            End If
            BoardTiles.Add(New CatanTile With {.Terrain = t.Name, .TileColor = t.Col, .NumberToken = token})
        Next
    End Sub

    Private Sub Form1_Paint(sender As Object, e As PaintEventArgs) Handles Me.Paint
        If BoardTiles.Count < 19 Then Return
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        ' Pointy-topped hexagon dimensions
        Dim hexWidth As Single = CSng(Math.Sqrt(3) * HexRadius)
        Dim hexHeight As Single = 2 * HexRadius
        Dim vertSpacing As Single = hexHeight * 0.75F

        ' Row structure for standard Catan: 3, 4, 5, 4, 3
        Dim rowCounts() As Integer = {3, 4, 5, 4, 3}
        Dim boardCenterX As Single = Me.ClientSize.Width / 2.0F
        Dim startY As Single = 100.0F

        Dim tileIndex As Integer = 0

        For r As Integer = 0 To rowCounts.Length - 1
            Dim colsInRow As Integer = rowCounts(r)
            ' Center each row horizontally relative to the form's center
            Dim rowWidth As Single = (colsInRow - 1) * hexWidth
            Dim startX As Single = boardCenterX - (rowWidth / 2.0F)
            Dim centerY As Single = startY + (r * vertSpacing)

            For c As Integer = 0 To colsInRow - 1
                Dim centerX As Single = startX + (c * hexWidth)
                Dim tile As CatanTile = BoardTiles(tileIndex)
                Dim hexPoints() As PointF = GetPointyHexCorners(centerX, centerY, HexRadius)

                ' Fill terrain color and draw border
                Using tileBrush As New SolidBrush(tile.TileColor), borderPen As New Pen(Color.SandyBrown, 3.0F)
                    e.Graphics.FillPolygon(tileBrush, hexPoints)
                    e.Graphics.DrawPolygon(borderPen, hexPoints)
                End Using

                ' Draw circular number token (skip for Desert)
                If tile.NumberToken > 0 Then
                    DrawNumberToken(e.Graphics, centerX, centerY, tile.NumberToken)
                End If

                tileIndex += 1
            Next
        Next
    End Sub

    Private Sub DrawNumberToken(g As Graphics, x As Single, y As Single, number As Integer)
        Dim tokenRadius As Single = 16.0F
        Dim rect As New RectangleF(x - tokenRadius, y - tokenRadius, tokenRadius * 2, tokenRadius * 2)

        g.FillEllipse(Brushes.Cornsilk, rect)
        g.DrawEllipse(Pens.Black, rect)

        ' Highlight 6 and 8 in red
        Dim textBrush As Brush = If(number = 6 OrElse number = 8, Brushes.Red, Brushes.Black)
        Using tokenFont As New Font("Arial", 11, FontStyle.Bold), sf As New StringFormat()
            sf.Alignment = StringAlignment.Center
            sf.LineAlignment = StringAlignment.Center
            g.DrawString(number.ToString(), tokenFont, textBrush, rect, sf)
        End Using
    End Sub

    Private Function GetPointyHexCorners(centerX As Single, centerY As Single, radius As Single) As PointF()
        Dim points(5) As PointF
        For i As Integer = 0 To 5
            ' Pointy-topped angles: -30, 30, 90, 150, 210, 270 degrees
            Dim angleRad As Double = (Math.PI / 180.0) * (60 * i - 30)
            points(i) = New PointF(
                CSng(centerX + radius * Math.Cos(angleRad)),
                CSng(centerY + radius * Math.Sin(angleRad))
            )
        Next
        Return points
    End Function
End Class