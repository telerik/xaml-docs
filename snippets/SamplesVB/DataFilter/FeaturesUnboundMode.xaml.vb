Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Linq
Imports System.Collections.Specialized
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.Data.DataFilter
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.DataFilter
    Public Partial Class FeaturesUnboundMode
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

End Namespace

Namespace WpfApplication.SamplesCS.DataFilter.FeaturesUnboundModeSample

    Public Class UnboundModeSample
        Private radDataFilter As RadDataFilter = New RadDataFilter()
        Private radGridView As RadGridView = New RadGridView()

        Private Sub InitializeComponent()
        End Sub

        ' >> raddatafilter-features-unbound-mode-block_2-vb

        Public Sub New()
            InitializeComponent()
            Dim nameDefinition As ItemPropertyDefinition = New ItemPropertyDefinition("Name", GetType(String), "Employee's Name")
            radDataFilter.ItemPropertyDefinitions.Add(nameDefinition)
            AddHandler radDataFilter.FilterDescriptors.CollectionChanged, AddressOf FilterDescriptors_CollectionChanged
            radGridView.ItemsSource = GetEmployees()
        End Sub
        Private Sub FilterDescriptors_CollectionChanged(sender As Object, e As NotifyCollectionChangedEventArgs)
            If e.Action = NotifyCollectionChangedAction.Add Then
                radGridView.FilterDescriptors.AddRange(e.NewItems.OfType(Of IFilterDescriptor)())
            ElseIf e.Action = NotifyCollectionChangedAction.Remove Then
                For Each item In e.OldItems.OfType(Of IFilterDescriptor)()
                    radGridView.FilterDescriptors.Remove(item)
                Next
            End If
        End Sub
        ' << raddatafilter-features-unbound-mode-block_2-vb
    End Class

    ' >> raddatafilter-features-unbound-mode-block_3-vb

    Public Class Employee
        Public Sub New(name As String, companyName As String, title As String)
            Me.Name = name
            Me.CompanyName = companyName
            Me.Title = title
        End Sub
        Public Property Name As String
        Public Property CompanyName As String
        Public Property Title As String
    End Class
    ' << raddatafilter-features-unbound-mode-block_3-vb

    Public Module RadGridViewSampleData
        Public Function GetEmployees() As ObservableCollection(Of Employee)
            Return New ObservableCollection(Of Employee)()
        End Function
    End Module
End Namespace
