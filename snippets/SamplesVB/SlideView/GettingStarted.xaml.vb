Imports System.Collections.ObjectModel
Imports System.Windows
Imports WpfApplication.SamplesCS.SlideView.GettingStarted

Namespace WpfApplication.SamplesCS.SlideView
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radslideview-getting-started-block_3-vb
        Public Class Photo
            Public Property Title As String
            Public Property ImagePath As String
        End Class
        ' << radslideview-getting-started-block_3-vb



    End Class
    ' >> radslideview-getting-started-block_5-vb
    Public Class PhotosViewModel
        Public Sub New()
            Photos = New ObservableCollection(Of Photo)() From {
    New Photo() With {
        .Title = "First Photo",
        .ImagePath = "FirstPhoto.png"
    },
    New Photo() With {
        .Title = "Second Photo",
        .ImagePath = "SecondPhoto.png"
    },
    New Photo() With {
        .Title = "Third Photo",
        .ImagePath = "ThirdPhoto.png"
    }
}
        End Sub
        Public Property Photos As ObservableCollection(Of Photo)
    End Class
    ' << radslideview-getting-started-block_5-vb
End Namespace
