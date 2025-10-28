Public Class Form1
    Dim artworks As New List(Of Artwork)

    Public Class Artwork
        Public Property Title As String
        Public Property Artist As String
        Public Property Price As Double
        Public Property Category As String

        Public Sub New(title As String, artist As String, price As Double, category As String)
            Me.Title = title
            Me.Artist = artist
            Me.Price = price
            Me.Category = category
        End Sub
    End Class

    Private Sub txtAdd_Click(sender As Object, e As EventArgs) Handles txtAdd.Click
        Dim title As String = txtTitle.Text
        Dim artist As String = txtName.Text
        Dim price As Double = Convert.ToDouble(txtPrice.Text)
        Dim category As String = ComboBox1.SelectedItem.ToString()

        Dim newArtwork As New Artwork(title, artist, price, category)
        artworks.Add(newArtwork)

        UpdateDataGridView()
    End Sub

    Private Sub UpdateDataGridView()
        DataGridView1.Rows.Clear()

        For Each artwork As Artwork In artworks
            DataGridView1.Rows.Add(artwork.Title, artwork.Artist, artwork.Category, artwork.Price)
        Next
    End Sub

    Private Sub txtAnalyze_Click(sender As Object, e As EventArgs) Handles txtAnalyze.Click
        If artworks.Count > 0 Then
            Dim averagePrice = artworks.Average(Function(a) a.Price)
            Dim highestPriceArtwork = artworks.OrderByDescending(Function(a) a.Price).First()
            Dim lowestPriceArtwork = artworks.OrderBy(Function(a) a.Price).First()
            Dim categoryBreakdown = artworks.GroupBy(Function(a) a.Category).
                                            Select(Function(g) New With {.Category = g.Key, .Count = g.Count()}).ToList()
            lblTotalArtworks.Text = "Total # of artworks: " & artworks.Count
            lblAvgPrice.Text = "Average artwork price: " & averagePrice.ToString("C")
            lblHighestPrice.Text = "Highest-priced artwork: " & highestPriceArtwork.Title & " by " & highestPriceArtwork.Artist
            lblLowestPrice.Text = "Lowest-priced artwork: " & lowestPriceArtwork.Title & " by " & lowestPriceArtwork.Artist


            Label9.Text = "Category breakdown:"
            For Each category In categoryBreakdown
                Label9.Text &= vbCrLf & category.Category & ": " & category.Count
            Next
        Else
            MessageBox.Show("No artworks to analyze!")
        End If
    End Sub


    Private Sub txtClear_Click(sender As Object, e As EventArgs) Handles txtClear.Click
        artworks.Clear()

        DataGridView1.Rows.Clear()

        txtTitle.Clear()
        txtName.Clear()
        txtPrice.Clear()
        ComboBox1.SelectedIndex = -1
    End Sub
End Class
