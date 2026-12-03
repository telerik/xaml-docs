Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.PipsPager
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.PipsPager.GettingStartedModels
    ' >> radpipspager-getting-started-block_3-vb
    Public Class Person
        Public Property Name As String
    End Class
    ' << radpipspager-getting-started-block_3-vb

    ' >> radpipspager-getting-started-block_4-vb
    Public Class MainViewModel
        Public Sub New()
            People = New ObservableCollection(Of Person) From {
    New Person() With {
        .Name = "Jack"
    },
    New Person() With {
        .Name = "Mike"
    },
    New Person() With {
        .Name = "Nick"
    }
}
        End Sub

        Public Property People As ObservableCollection(Of Person)
    End Class
    ' << radpipspager-getting-started-block_4-vb
End Namespace
