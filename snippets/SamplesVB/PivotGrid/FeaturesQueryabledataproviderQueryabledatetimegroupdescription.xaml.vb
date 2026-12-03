Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports Telerik.Pivot.Core
Imports Telerik.Pivot.Core.Fields
Imports Telerik.Pivot.Queryable
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesQueryabledataproviderQueryabledatetimegroupdescription
        Inherits Window
        Private PivotGrid As RadPivotGrid = New RadPivotGrid()
        Public Sub New()
            Me.InitializeComponent()



            ' >> radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_8-vb
            TryCast(PivotGrid.DataProvider, QueryableDataProvider).FieldDescriptionsProvider = New CustomQueryableFieldDescriptionsProvider()
            ' << radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_8-vb

            ' >> radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_2-vb
            Dim dateTimeGroupDescription1 As QueryableDateTimeGroupDescription = New QueryableDateTimeGroupDescription()
            dateTimeGroupDescription1.PropertyName = "Date"
            dateTimeGroupDescription1.Step = DateTimeStep.Quarter
            Dim dateTimeGroupDescription2 As QueryableDateTimeGroupDescription = New QueryableDateTimeGroupDescription()
            dateTimeGroupDescription2.PropertyName = "Date"
            dateTimeGroupDescription2.Step = DateTimeStep.Month
            Dim propertyGroupDescription As QueryablePropertyGroupDescription = New QueryablePropertyGroupDescription()
            propertyGroupDescription.PropertyName = "Date"

            Dim dataProvider = New QueryableDataProvider()
            dataProvider.RowGroupDescriptions.Add(dateTimeGroupDescription1)
            dataProvider.RowGroupDescriptions.Add(dateTimeGroupDescription2)
            dataProvider.RowGroupDescriptions.Add(propertyGroupDescription)
            ' << radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_2-vb
            ' >> radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_4-vb
            AddHandler TryCast(PivotGrid.DataProvider, QueryableDataProvider).FieldDescriptionsProvider.GetDescriptionsDataAsyncCompleted, AddressOf FieldDescriptionsProvider_GetDescriptionsDataAsyncCompleted
            ' << radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_4-vb
        End Sub





        ' >> radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_5-vb
        Private Sub FieldDescriptionsProvider_GetDescriptionsDataAsyncCompleted(sender As Object, e As GetDescriptionsDataCompletedEventArgs)
            ' The code below assumes that there is a DateTime property called "Date"
            Dim dateTimeNodes = Enumerable.FirstOrDefault(Enumerable.Where(e.DescriptionsData.RootFieldInfo.Children, Function(n) Equals(n.Caption, "Date"))).Children

            For Each dateTimeNode In dateTimeNodes
                Dim fieldInfoNode = TryCast(dateTimeNode, FieldInfoNode)

                If Equals(fieldInfoNode.FieldInfo.DisplayName, "Date - Week") Then
                    TryCast(fieldInfoNode.FieldInfo, PropertyFieldInfo).AutoGenerateField = True
                End If
                If Equals(fieldInfoNode.FieldInfo.DisplayName, "Date - Hour") Then
                    TryCast(fieldInfoNode.FieldInfo, PropertyFieldInfo).AutoGenerateField = True
                End If
                If Equals(fieldInfoNode.FieldInfo.DisplayName, "Date - Minute") Then
                    TryCast(fieldInfoNode.FieldInfo, PropertyFieldInfo).AutoGenerateField = True
                End If
                If Equals(fieldInfoNode.FieldInfo.DisplayName, "Date - Second") Then
                    TryCast(fieldInfoNode.FieldInfo, PropertyFieldInfo).AutoGenerateField = True
                End If
            Next
        End Sub
        ' << radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_5-vb
    End Class
    ' >> radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_6-vb
    Public Class CustomQueryableFieldDescriptionsProvider
        Inherits QueryableFieldDescriptionsProvider
        Protected Overrides Function GetFieldDescriptionHierarchy(fieldInfos As IEnumerable(Of IPivotFieldInfo)) As ContainerNode
            Dim hierarchy = MyBase.GetFieldDescriptionHierarchy(fieldInfos)
            ' The code below assumes that there is a DateTime property called "Date"
            Dim dateTimeNodes = Enumerable.FirstOrDefault(Enumerable.Where(hierarchy.Children, Function(n) Equals(n.Caption, "Date"))).Children

            For Each dateTimeNode In dateTimeNodes
                Dim fieldInfoNode = TryCast(dateTimeNode, FieldInfoNode)

                If Equals(fieldInfoNode.FieldInfo.DisplayName, "Date - Week") Then
                    TryCast(fieldInfoNode.FieldInfo, PropertyFieldInfo).AutoGenerateField = True
                End If
                If Equals(fieldInfoNode.FieldInfo.DisplayName, "Date - Hour") Then
                    TryCast(fieldInfoNode.FieldInfo, PropertyFieldInfo).AutoGenerateField = True
                End If
                If Equals(fieldInfoNode.FieldInfo.DisplayName, "Date - Minute") Then
                    TryCast(fieldInfoNode.FieldInfo, PropertyFieldInfo).AutoGenerateField = True
                End If
                If Equals(fieldInfoNode.FieldInfo.DisplayName, "Date - Second") Then
                    TryCast(fieldInfoNode.FieldInfo, PropertyFieldInfo).AutoGenerateField = True
                End If
            Next

            Return hierarchy
        End Function
    End Class
    ' << radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_6-vb
End Namespace
