Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Rating
    Public Partial Class PopulatingWithDataPopulatingInCodeBehind
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2Method()
            ' >> radrating-populating-with-data-populating-in-code-behind-block_3-vb
            Dim ratingItem As RadRatingItem = New RadRatingItem()
            Me.radRating.Items.Add(ratingItem)
            ' << radrating-populating-with-data-populating-in-code-behind-block_3-vb
        End Sub

        Private Sub Block4Method()
            ' >> radrating-populating-with-data-populating-in-code-behind-block_5-vb
            Me.radRating.Items.Clear()
            Dim ratingItem As RadRatingItem = New RadRatingItem()
            ratingItem.Content = "1"
            Me.radRating.Items.Add(ratingItem)
            ratingItem = New RadRatingItem()
            ratingItem.Content = "2"
            Me.radRating.Items.Add(ratingItem)
            ' << radrating-populating-with-data-populating-in-code-behind-block_5-vb
        End Sub

        ' >> radrating-populating-with-data-populating-in-code-behind-block_7-vb
        Private Sub RemoveRatingItem(itemToRemove As RadRatingItem)
            Me.radRating.Items.Remove(itemToRemove)
        End Sub
        ' << radrating-populating-with-data-populating-in-code-behind-block_7-vb

    End Class
End Namespace
