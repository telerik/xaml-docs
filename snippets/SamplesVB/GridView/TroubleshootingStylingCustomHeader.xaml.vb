Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class TroubleshootingStylingCustomHeader
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radgridview-troubleshooting-styling-custom-header-example_2_the_custom_attached_behavior-vb
    Public Module HeaderInheritForegroundBehavior
        Public Function GetIsEnabled(obj As DependencyObject) As Boolean
            Return obj.GetValue(IsEnabledProperty)
        End Function

        Public Sub SetIsEnabled(obj As DependencyObject, value As Boolean)
            obj.SetValue(IsEnabledProperty, value)
        End Sub

        Public ReadOnly IsEnabledProperty As DependencyProperty = DependencyProperty.RegisterAttached("IsEnabled", GetType(Boolean), GetType(HeaderInheritForegroundBehavior), New PropertyMetadata(AddressOf OnAttachedChanged))

        Private Sub OnAttachedChanged(d As DependencyObject, e As DependencyPropertyChangedEventArgs)
            Dim textBlock = TryCast(d, TextBlock)
            AddHandler textBlock.Loaded, Sub(s, a)
                                             Dim parent = textBlock.ParentOfType(Of ContentControl)()
                                             Dim binding = New Binding() With {
                                                                              .Source = parent,
                                                                              .Path = New PropertyPath("Foreground")
                                                                          }

                                             textBlock.SetBinding(TextBlock.ForegroundProperty, binding)
                                         End Sub
        End Sub
    End Module
    ' << radgridview-troubleshooting-styling-custom-header-example_2_the_custom_attached_behavior-vb
End Namespace
