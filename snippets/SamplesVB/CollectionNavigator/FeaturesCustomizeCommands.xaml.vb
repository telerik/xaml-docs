Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Data.CollectionNavigator

Namespace WpfApplication.SamplesCS.CollectionNavigator
    Public Partial Class FeaturesCustomizeCommands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcollectionnavigator-features-customize-commands-example_5_assigning_the_commandprovider-vb
            Me.CollectionNavigator.CommandProvider = New CustomCommandProvider(Me.CollectionNavigator)
            ' << radcollectionnavigator-features-customize-commands-example_5_assigning_the_commandprovider-vb
        End Sub

        ' >> radcollectionnavigator-features-customize-commands-example_1_radcollectionnavigator_s_executable_commands-vb
        Private Sub MoveCurrentToFirst()
        End Sub
        Private Sub MoveCurrentToLast()
        End Sub
        Private Sub MoveCurrentToNext()
        End Sub
        Private Sub MoveCurrentToPrevious()
        End Sub
        Private Sub BeginEdit()
        End Sub
        Private Sub Delete()
        End Sub
        Private Sub AddNew()
        End Sub
        ' << radcollectionnavigator-features-customize-commands-example_1_radcollectionnavigator_s_executable_commands-vb
        Private yourBoolValue As Boolean = True
        ' >> radcollectionnavigator-features-customize-commands-example_2_radcollectionnavigator_can_execute_methods-vb
        Private Function CanMoveCurrentToFirstExecute() As Boolean
            Return yourBoolValue
        End Function
        Private Function CanMoveCurrentToLastExecute() As Boolean
            Return yourBoolValue
        End Function
        Private Function CanMoveCurrentToNextExecute() As Boolean
            Return yourBoolValue
        End Function
        Private Function CanMoveCurrentToPreviousExecute() As Boolean
            Return yourBoolValue
        End Function
        Private Function CanBeginEditExecute() As Boolean
            Return yourBoolValue
        End Function
        Private Function CanDeleteExecute() As Boolean
            Return yourBoolValue
        End Function
        Private Function CanAddNewExecute() As Boolean
            Return yourBoolValue
        End Function
        ' << radcollectionnavigator-features-customize-commands-example_2_radcollectionnavigator_can_execute_methods-vb

        ' >> radcollectionnavigator-features-customize-commands-example_3_creating_a_class_that_provides_the_custom_commands-vb
        Public Class CustomCommandProvider
            Inherits CollectionNavigatorBaseCommandProvider
            Public Sub New()
                MyBase.New(Nothing)
            End Sub
            Public Sub New(collectionNavigator As RadCollectionNavigator)
                MyBase.New(collectionNavigator)
            End Sub
            '. . .
        End Class
        ' << radcollectionnavigator-features-customize-commands-example_3_creating_a_class_that_provides_the_custom_commands-vb
        Friend Class WrapperClass
            Inherits MyBaseClass
            Private CollectionNavigator As RadCollectionNavigator

            ' >> radcollectionnavigator-features-customize-commands-example_4_overriding_the_default_commands-vb
            Public Overrides Sub MoveCurrentToNext()
                Dim result = MessageBox.Show("MoveCurrentToNext ?", "MoveCurrentToNext", MessageBoxButton.OKCancel)
                If result = MessageBoxResult.OK Then
                    CollectionNavigator.MoveCurrentToNext()
                End If
            End Sub
            Public Overrides Sub MoveCurrentToPrevious()
                Dim result = MessageBox.Show("MoveCurrentToPrevious ?", "MoveCurrentToPrevious", MessageBoxButton.OKCancel)
                If result = MessageBoxResult.OK Then
                    CollectionNavigator.MoveCurrentToPrevious()
                End If
            End Sub
            ' << radcollectionnavigator-features-customize-commands-example_4_overriding_the_default_commands-vb
        End Class
        Friend Class MyBaseClass
            Public Overridable Sub MoveCurrentToNext()
            End Sub
            Public Overridable Sub MoveCurrentToPrevious()
            End Sub
        End Class
    End Class
End Namespace
