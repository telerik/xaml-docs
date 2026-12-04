Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class PopulatingWithTabsPopulatingBindingToCollection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtabcontrol-populating-with-tabs-populating-binding-to-collection-block_2-vb
        Public Class Person
            Public Sub New(name As String, age As Integer)
                Me.Name = name
                Me.Age = age
            End Sub
            Public Property Name As String
            Public Property Age As Integer
        End Class
        ' << radtabcontrol-populating-with-tabs-populating-binding-to-collection-block_2-vb

        ' >> radtabcontrol-populating-with-tabs-populating-binding-to-collection-block_4-vb
        Public Class ViewModel
            Public Sub New()
                Persons = New ObservableCollection(Of Person)()
                Persons.Add(New Person("Ivan", 23))
                Persons.Add(New Person("Stefan", 34))
                Persons.Add(New Person("Maria", 16))
                Persons.Add(New Person("Michael", 78))
            End Sub
            Public Property Persons As ObservableCollection(Of Person)
        End Class
        ' << radtabcontrol-populating-with-tabs-populating-binding-to-collection-block_4-vb

        ' >> radtabcontrol-populating-with-tabs-populating-binding-to-collection-block_5-vb
        Public Sub SetDataContext()
            DataContext = New ViewModel()
        End Sub
        ' << radtabcontrol-populating-with-tabs-populating-binding-to-collection-block_5-vb

    End Class
End Namespace
