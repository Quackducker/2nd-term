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
        Me.txtTitle = New System.Windows.Forms.TextBox()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.txtAdd = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtAnalyze = New System.Windows.Forms.Button()
        Me.txtClear = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblTotalArtworks = New System.Windows.Forms.Label()
        Me.lblAvgPrice = New System.Windows.Forms.Label()
        Me.lblHighestPrice = New System.Windows.Forms.Label()
        Me.lblLowestPrice = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtTitle
        '
        Me.txtTitle.Location = New System.Drawing.Point(179, 55)
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New System.Drawing.Size(125, 20)
        Me.txtTitle.TabIndex = 0
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(179, 81)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(125, 20)
        Me.txtName.TabIndex = 1
        '
        'txtPrice
        '
        Me.txtPrice.Location = New System.Drawing.Point(179, 111)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(125, 20)
        Me.txtPrice.TabIndex = 2
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"Paintiing ", "Sculpture", "Digital Arts ", "Photography", "Crafts"})
        Me.ComboBox1.Location = New System.Drawing.Point(466, 60)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(171, 21)
        Me.ComboBox1.TabIndex = 3
        '
        'txtAdd
        '
        Me.txtAdd.Location = New System.Drawing.Point(83, 150)
        Me.txtAdd.Name = "txtAdd"
        Me.txtAdd.Size = New System.Drawing.Size(88, 40)
        Me.txtAdd.TabIndex = 4
        Me.txtAdd.Text = "Add Artwork"
        Me.txtAdd.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(95, 55)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(66, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Artwork Title"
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
        'txtAnalyze
        '
        Me.txtAnalyze.Location = New System.Drawing.Point(193, 150)
        Me.txtAnalyze.Name = "txtAnalyze"
        Me.txtAnalyze.Size = New System.Drawing.Size(88, 40)
        Me.txtAnalyze.TabIndex = 9
        Me.txtAnalyze.Text = "Analyze Exhibit"
        Me.txtAnalyze.UseVisualStyleBackColor = True
        '
        'txtClear
        '
        Me.txtClear.Location = New System.Drawing.Point(300, 150)
        Me.txtClear.Name = "txtClear"
        Me.txtClear.Size = New System.Drawing.Size(85, 38)
        Me.txtClear.TabIndex = 10
        Me.txtClear.Text = "Clear"
        Me.txtClear.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToOrderColumns = True
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4})
        Me.DataGridView1.Location = New System.Drawing.Point(38, 210)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(443, 170)
        Me.DataGridView1.TabIndex = 11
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
        'lblAvgPrice
        '
        Me.lblAvgPrice.AutoSize = True
        Me.lblAvgPrice.Location = New System.Drawing.Point(540, 210)
        Me.lblAvgPrice.Name = "lblAvgPrice"
        Me.lblAvgPrice.Size = New System.Drawing.Size(114, 13)
        Me.lblAvgPrice.TabIndex = 14
        Me.lblAvgPrice.Text = "Average artwork price:"
        '
        'lblHighestPrice
        '
        Me.lblHighestPrice.AutoSize = True
        Me.lblHighestPrice.Location = New System.Drawing.Point(540, 232)
        Me.lblHighestPrice.Name = "lblHighestPrice"
        Me.lblHighestPrice.Size = New System.Drawing.Size(117, 13)
        Me.lblHighestPrice.TabIndex = 15
        Me.lblHighestPrice.Text = "HIghest-priced artwork:"
        '
        'lblLowestPrice
        '
        Me.lblLowestPrice.AutoSize = True
        Me.lblLowestPrice.Location = New System.Drawing.Point(540, 254)
        Me.lblLowestPrice.Name = "lblLowestPrice"
        Me.lblLowestPrice.Size = New System.Drawing.Size(114, 13)
        Me.lblLowestPrice.TabIndex = 16
        Me.lblLowestPrice.Text = "Lowest-priced artwork:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(540, 276)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(106, 13)
        Me.Label9.TabIndex = 17
        Me.Label9.Text = "Categort breakdown:"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.lblLowestPrice)
        Me.Controls.Add(Me.lblHighestPrice)
        Me.Controls.Add(Me.lblAvgPrice)
        Me.Controls.Add(Me.lblTotalArtworks)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.txtClear)
        Me.Controls.Add(Me.txtAnalyze)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtAdd)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.txtPrice)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.txtTitle)
        Me.Name = "Form1"
        Me.Text = "                      "
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtTitle As TextBox
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents txtAdd As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtAnalyze As Button
    Friend WithEvents txtClear As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Label4 As Label
    Friend WithEvents lblTotalArtworks As Label
    Friend WithEvents lblAvgPrice As Label
    Friend WithEvents lblHighestPrice As Label
    Friend WithEvents lblLowestPrice As Label
    Friend WithEvents Label9 As Label
End Class
