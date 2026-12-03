Imports System.Linq
Imports System.Windows
Imports Telerik.Pivot.Core
Imports Telerik.Pivot.Core.Fields

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesLocaldatasourceproviderDatetimegroupdescription
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub DateTimeGroupDescriptionExample()
            ' >> radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_2-vb
            Dim dateTimeGroupDescription1 As DateTimeGroupDescription = New DateTimeGroupDescription()
            dateTimeGroupDescription1.PropertyName = "Date"
            dateTimeGroupDescription1.Step = DateTimeStep.Quarter
            Dim dateTimeGroupDescription2 As DateTimeGroupDescription = New DateTimeGroupDescription()
            dateTimeGroupDescription2.PropertyName = "Date"
            dateTimeGroupDescription2.Step = DateTimeStep.Month
            Dim propertyGroupDescription As PropertyGroupDescription = New PropertyGroupDescription()
            propertyGroupDescription.PropertyName = "Date"

            Dim dataProvider = New LocalDataSourceProvider()
            dataProvider.RowGroupDescriptions.Add(dateTimeGroupDescription1)
            dataProvider.RowGroupDescriptions.Add(dateTimeGroupDescription2)
            dataProvider.RowGroupDescriptions.Add(propertyGroupDescription)
            ' << radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_2-vb
        End Sub

        Private Sub FieldDescriptionsProviderExample()
            ' >> radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_4-vb
            Dim dataProvider = New LocalDataSourceProvider()
            dataProvider.ItemsSource = New Source()
            Dim descriptionProvider = New LocalDataSourceFieldDescriptionsProvider()
            AddHandler descriptionProvider.AddingContainerNode, AddressOf LocalDataSourceFieldDescriptionsProvider_ContainerNodeAdded
            dataProvider.FieldDescriptionsProvider = descriptionProvider
            ' << radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_4-vb
        End Sub



        ' >> radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_5-vb
        Private Sub LocalDataSourceFieldDescriptionsProvider_ContainerNodeAdded(sender As Object, e As ContainerNodeEventArgs)
            'Use the name of the DateTime property, in our case it is Date
            If Equals(e.ContainerNode.Name, "Date") Then
                For Each containerNode In e.ContainerNode.Children
                    Dim fin As FieldInfoNode = TryCast(containerNode, FieldInfoNode)
                    If Equals(containerNode.Name, "Date.Hour") Then
                        'Show Hour from the DateTime tree
                        TryCast(fin.FieldInfo, PropertyFieldInfo).AutoGenerateField = True
                    End If
                Next
            End If
        End Sub
        ' << radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_5-vb

        ' >> radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_6-vb
        Private Sub LocalDataSourceFieldDescriptionsProvider_ContainerNodeAdded2(sender As Object, e As ContainerNodeEventArgs)
            'Use the name of the DateTime property, in our case it is Date
            If Equals(e.ContainerNode.Name, "Date") Then
                For Each containerNode In e.ContainerNode.Children
                    Dim fin As FieldInfoNode = TryCast(containerNode, FieldInfoNode)
                    If Equals(containerNode.Name, "Date.Year") Then
                        'Remove Year from the DateTime tree
                        TryCast(fin.FieldInfo, PropertyFieldInfo).AutoGenerateField = False
                    End If
                Next
            End If
        End Sub
        ' << radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_6-vb

        ' >> radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_7-vb
        Private Sub LocalDataSourceFieldDescriptionsProvider_ContainerNodeAdded3(sender As Object, e As ContainerNodeEventArgs)
            'Use the name of the DateTime property, in our case it is Date
            If Equals(e.ContainerNode.Name, "Date") Then
                e.Cancel = True
            End If
        End Sub
        ' << radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_7-vb

        ' >> radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_8-vb
        Private Sub LocalDataSourceFieldDescriptionsProvider_ContainerNodeAdded4(sender As Object, e As ContainerNodeEventArgs)
            'Use the name of the DateTime property, in our case it is Date
            If Equals(e.ContainerNode.Name, "Date") Then
                'Find the children Date.Month and show it.
                Dim fin As FieldInfoNode = TryCast(e.ContainerNode.Children.First(Function(cn) Equals(cn.Name, "Date.Month")), FieldInfoNode)
                e.ContainerNode = fin
            End If
        End Sub

        ' << radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_8-vb
        Private Class Source
            Public Sub New()
            End Sub
        End Class

        Private Sub LocalDataSourceFieldDescriptionsProvider_ContainerNodeAdded_1(sender As Object, e As ContainerNodeEventArgs)

        End Sub
    End Class

End Namespace
