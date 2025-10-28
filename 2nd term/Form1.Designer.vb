<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.txtArtworkTitle = New System.Windows.Forms.TextBox()
        Me.txtArtistName = New System.Windows.Forms.TextBox()
        Me.txtArtworkPrice = New System.Windows.Forms.TextBox()
        Me.cmbArtworkCategory = New System.Windows.Forms.ComboBox()
        Me.btnAddArtwork = New System.Windows.Forms.Button()
        Me.lable = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnAnalyzeArtwork = New System.Windows.Forms.Button()
        Me.btnClearAll = New System.Windows.Forms.Button()
        Me.dgvArtworkList = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblTotalArtworks = New System.Windows.Forms.Label()
        Me.lblAvgArtworkPrice = New System.Windows.Forms.Label()
        Me.lblHighestArtwork = New System.Windows.Forms.Label()
        Me.lblLowestArtwork = New System.Windows.Forms.Label()
        Me.lblCategoryBreakdown = New System.Windows.Forms.Label()
        CType(Me.dgvArtworkList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtArtworkTitle
        '
        Me.txtArtworkTitle.Location = New System.Drawing.Point(179, 55)
        Me.txtArtworkTitle.Name = "txtArtworkTitle"
        Me.txtArtworkTitle.Size = New System.Drawing.Size(125, 20)
        Me.txtArtworkTitle.TabIndex = 0
        '
        'txtArtistName
        '
        Me.txtArtistName.Location = New System.Drawing.Point(179, 81)
        Me.txtArtistName.Name = "txtArtistName"
        Me.txtArtistName.Size = New System.Drawing.Size(125, 20)
        Me.txtArtistName.TabIndex = 1
        '
        'txtArtworkPrice
        '
        Me.txtArtworkPrice.Location = New System.Drawing.Point(179, 111)
        Me.txtArtworkPrice.Name = "txtArtworkPrice"
        Me.txtArtworkPrice.Size = New System.Drawing.Size(125, 20)
        Me.txtArtworkPrice.TabIndex = 2
        '
        'cmbArtworkCategory
        '
        Me.cmbArtworkCategory.FormattingEnabled = True
        Me.cmbArtworkCategory.Items.AddRange(New Object() {"Paintiing ", "Sculpture", "Digital Arts ", "Photography", "Crafts"})
        Me.cmbArtworkCategory.Location = New System.Drawing.Point(466, 60)
        Me.cmbArtworkCategory.Name = "cmbArtworkCategory"
        Me.cmbArtworkCategory.Size = New System.Drawing.Size(171, 21)
        Me.cmbArtworkCategory.TabIndex = 3
        '
        'btnAddArtwork
        '
        Me.btnAddArtwork.Location = New System.Drawing.Point(83, 150)
        Me.btnAddArtwork.Name = "btnAddArtwork"
        Me.btnAddArtwork.Size = New System.Drawing.Size(88, 40)
        Me.btnAddArtwork.TabIndex = 4
        Me.btnAddArtwork.Text = "Add Artwork"
        Me.btnAddArtwork.UseVisualStyleBackColor = True
        '
        'lable
        '
        Me.lable.AutoSize = True
        Me.lable.Location = New System.Drawing.Point(95, 55)
        Me.lable.Name = "lable"
        Me.lable.Size = New System.Drawing.Size(66, 13)
        Me.lable.TabIndex = 5
        Me.lable.Text = "Artwork Title"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(95, 84)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(61, 13)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Artist Name"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(95, 114)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(70, 13)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Artwork Price"
        '
        'btnAnalyzeArtwork
        '
        Me.btnAnalyzeArtwork.Location = New System.Drawing.Point(193, 150)
        Me.btnAnalyzeArtwork.Name = "btnAnalyzeArtwork"
        Me.btnAnalyzeArtwork.Size = New System.Drawing.Size(88, 40)
        Me.btnAnalyzeArtwork.TabIndex = 9
        Me.btnAnalyzeArtwork.Text = "Analyze Exhibit"
        Me.btnAnalyzeArtwork.UseVisualStyleBackColor = True
        '
        'btnClearAll
        '
        Me.btnClearAll.Location = New System.Drawing.Point(300, 150)
        Me.btnClearAll.Name = "btnClearAll"
        Me.btnClearAll.Size = New System.Drawing.Size(85, 38)
        Me.btnClearAll.TabIndex = 10
        Me.btnClearAll.Text = "Clear"
        Me.btnClearAll.UseVisualStyleBackColor = True
        '
        'dgvArtworkList
        '
        Me.dgvArtworkList.AllowUserToOrderColumns = True
        Me.dgvArtworkList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvArtworkList.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4})
        Me.dgvArtworkList.Location = New System.Drawing.Point(38, 210)
        Me.dgvArtworkList.Name = "dgvArtworkList"
        Me.dgvArtworkList.Size = New System.Drawing.Size(443, 170)
        Me.dgvArtworkList.TabIndex = 11
        '
        'Column1
        '
        Me.Column1.HeaderText = "Artwork Title"
        Me.Column1.Name = "Column1"
        '
        'Column2
        '
        Me.Column2.HeaderText = "Artist Name"
        Me.Column2.Name = "Column2"
        '
        'Column3
        '
        Me.Column3.HeaderText = "Category"
        Me.Column3.Name = "Column3"
        '
        'Column4
        '
        Me.Column4.HeaderText = "Price"
        Me.Column4.Name = "Column4"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(372, 63)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(88, 13)
        Me.Label4.TabIndex = 12
        Me.Label4.Text = "Artwork Category"
        '
        'lblTotalArtworks
        '
        Me.lblTotalArtworks.AutoSize = True
        Me.lblTotalArtworks.Location = New System.Drawing.Point(541, 188)
        Me.lblTotalArtworks.Name = "lblTotalArtworks"
        Me.lblTotalArtworks.Size = New System.Drawing.Size(102, 13)
        Me.lblTotalArtworks.TabIndex = 13
        Me.lblTotalArtworks.Text = "Total # of artworks::"
        '
        'lblAvgArtworkPrice
        '
        Me.lblAvgArtworkPrice.AutoSize = True
        Me.lblAvgArtworkPrice.Location = New System.Drawing.Point(540, 210)
        Me.lblAvgArtworkPrice.Name = "lblAvgArtworkPrice"
        Me.lblAvgArtworkPrice.Size = New System.Drawing.Size(114, 13)
        Me.lblAvgArtworkPrice.TabIndex = 14
        Me.lblAvgArtworkPrice.Text = "Average artwork price:"
        '
        'lblHighestArtwork
        '
        Me.lblHighestArtwork.AutoSize = True
        Me.lblHighestArtwork.Location = New System.Drawing.Point(540, 232)
        Me.lblHighestArtwork.Name = "lblHighestArtwork"
        Me.lblHighestArtwork.Size = New System.Drawing.Size(117, 13)
        Me.lblHighestArtwork.TabIndex = 15
        Me.lblHighestArtwork.Text = "HIghest-priced artwork:"
        '
        'lblLowestArtwork
        '
        Me.lblLowestArtwork.AutoSize = True
        Me.lblLowestArtwork.Location = New System.Drawing.Point(540, 254)
        Me.lblLowestArtwork.Name = "lblLowestArtwork"
        Me.lblLowestArtwork.Size = New System.Drawing.Size(114, 13)
        Me.lblLowestArtwork.TabIndex = 16
        Me.lblLowestArtwork.Text = "Lowest-priced artwork:"
        '
        'lblCategoryBreakdown
        '
        Me.lblCategoryBreakdown.AutoSize = True
        Me.lblCategoryBreakdown.Location = New System.Drawing.Point(540, 276)
        Me.lblCategoryBreakdown.Name = "lblCategoryBreakdown"
        Me.lblCategoryBreakdown.Size = New System.Drawing.Size(106, 13)
        Me.lblCategoryBreakdown.TabIndex = 17
        Me.lblCategoryBreakdown.Text = "Categort breakdown:"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblCategoryBreakdown)
        Me.Controls.Add(Me.lblLowestArtwork)
        Me.Controls.Add(Me.lblHighestArtwork)
        Me.Controls.Add(Me.lblAvgArtworkPrice)
        Me.Controls.Add(Me.lblTotalArtworks)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.dgvArtworkList)
        Me.Controls.Add(Me.btnClearAll)
        Me.Controls.Add(Me.btnAnalyzeArtwork)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lable)
        Me.Controls.Add(Me.btnAddArtwork)
        Me.Controls.Add(Me.cmbArtworkCategory)
        Me.Controls.Add(Me.txtArtworkPrice)
        Me.Controls.Add(Me.txtArtistName)
        Me.Controls.Add(Me.txtArtworkTitle)
        Me.Name = "Form1"
        Me.Text = "                      "
        CType(Me.dgvArtworkList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtArtworkTitle As TextBox
    Friend WithEvents txtArtistName As TextBox
    Friend WithEvents txtArtworkPrice As TextBox
    Friend WithEvents cmbArtworkCategory As ComboBox
    Friend WithEvents btnAddArtwork As Button
    Friend WithEvents lable As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btnAnalyzeArtwork As Button
    Friend WithEvents btnClearAll As Button
    Friend WithEvents dgvArtworkList As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Label4 As Label
    Friend WithEvents lblTotalArtworks As Label
    Friend WithEvents lblAvgArtworkPrice As Label
    Friend WithEvents lblHighestArtwork As Label
    Friend WithEvents lblLowestArtwork As Label
    Friend WithEvents lblCategoryBreakdown As Label
End Class
