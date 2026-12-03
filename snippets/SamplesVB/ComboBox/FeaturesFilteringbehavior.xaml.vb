Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Linq

Namespace WpfApplication.SamplesCS.ComboBox
    Public Partial Class FeaturesFilteringbehavior
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcombobox-features-filteringbehavior-block_1-vb
        Public Class StringLengthFilteringBehavior
            Inherits ComboBoxFilteringBehavior

        End Class
        ' << radcombobox-features-filteringbehavior-block_1-vb

        Private Class StringLengthFilteringBehaviorImpl
            Inherits ComboBoxFilteringBehavior
            ' >> radcombobox-features-filteringbehavior-block_3-vb
            Private charLength As Integer
            Public Overrides Function FindMatchingIndexes(text As String) As List(Of Integer)
                If Integer.TryParse(text, charLength) Then
                    Return ComboBox.Items.OfType(Of DataItem)().Where(Function(i) i.Title.Length >= charLength).[Select](Function(i) ComboBox.Items.IndexOf(i)).ToList()
                End If
                Return New List(Of Integer)()
            End Function
            ' << radcombobox-features-filteringbehavior-block_3-vb

            ' >> radcombobox-features-filteringbehavior-block_5-vb
            Public Overrides Function FindFullMatchIndex(matchIndexes As ReadOnlyCollection(Of Integer)) As Integer
                Dim fullMatch = ComboBox.Items.OfType(Of DataItem)().FirstOrDefault(Function(i) i.Title.Length = charLength)
                If fullMatch Is Nothing Then
                    Return -1
                End If
                Dim fullMatchIndex = ComboBox.Items.IndexOf(fullMatch)
                If matchIndexes.Contains(fullMatchIndex) Then
                    Return fullMatchIndex
                End If
                Return -1
            End Function
            ' << radcombobox-features-filteringbehavior-block_5-vb
        End Class
    End Class

    Public Class DataItem
        Public Property Title As String
    End Class

    Public Class StringLenghtFilteringBehavior
        Inherits ComboBoxFilteringBehavior
    End Class
End Namespace
