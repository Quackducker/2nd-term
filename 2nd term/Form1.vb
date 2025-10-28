Public Class Form1

    Dim artworkList As New List(Of ArtworkDetail)


    Public Class ArtworkDetail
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


    Private Sub btnAddArtwork_Click(sender As Object, e As EventArgs) Handles btnAddArtwork.Click

        Dim title As String = Me.lable.Text
        Dim artist As String = txtArtistName.Text
        Dim price As Double = Convert.ToDouble(txtArtworkPrice.Text)
        Dim category As String = cmbArtworkCategory.SelectedItem.ToString()


        Dim newArtwork As New ArtworkDetail(title, artist, price, category)

        artworkList.Add(newArtwork)


        RefreshDataGridView()
    End Sub

    Private Sub RefreshDataGridView()
        dgvArtworkList.Rows.Clear()


        For Each artwork As ArtworkDetail In artworkList
            dgvArtworkList.Rows.Add(artwork.Title, artwork.Artist, artwork.Category, artwork.Price)
        Next
    End Sub


    Private Sub btnAnalyzeArtwork_Click(sender As Object, e As EventArgs) Handles btnAnalyzeArtwork.Click
        If artworkList.Count > 0 Then

            Dim avgPrice = artworkList.Average(Function(a) a.Price)


            Dim highestPriceArtwork = artworkList.OrderByDescending(Function(a) a.Price).First()
            Dim lowestPriceArtwork = artworkList.OrderBy(Function(a) a.Price).First()

            Dim categoryStats = artworkList.GroupBy(Function(a) a.Category).
                                            Select(Function(g) New With {.Category = g.Key, .Count = g.Count()}).ToList()
            lblTotalArtworks.Text = "Total Artworks: " & artworkList.Count
            lblAvgArtworkPrice.Text = "Average Price: " & avgPrice.ToString("C")
            lblHighestArtwork.Text = "Highest Priced Artwork: " & highestPriceArtwork.Title & " by " & highestPriceArtwork.Artist
            lblLowestArtwork.Text = "Lowest Priced Artwork: " & lowestPriceArtwork.Title & " by " & lowestPriceArtwork.Artist

            lblCategoryBreakdown.Text = "Category Breakdown: "
            For Each stat In categoryStats
                lblCategoryBreakdown.Text &= vbCrLf & stat.Category & ": " & stat.Count
            Next
        Else
            MessageBox.Show("No artworks to analyze!")
        End If
    End Sub
    Private Sub btnClearAll_Click(sender As Object, e As EventArgs) Handles btnClearAll.Click
        artworkList.Clear()

        dgvArtworkList.Rows.Clear()
        txtArtworkTitle.Clear()
        txtArtistName.Clear()
        txtArtworkPrice.Clear()
        cmbArtworkCategory.SelectedIndex = -1
        lblTotalArtworks.Text = "Total Artworks: "
        lblAvgArtworkPrice.Text = "Average Price: "
        lblHighestArtwork.Text = "Highest Priced Artwork: "
        lblLowestArtwork.Text = "Lowest Priced Artwork: "
        lblCategoryBreakdown.Text = "Category Breakdown: "
    End Sub
End Class
