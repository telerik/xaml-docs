Imports Telerik.Windows.Controls.VirtualKeyboard
Imports System.Collections.Generic
Imports System.Windows.Media
Imports System

Namespace WpfApplication.SamplesCS.Virtualkeyboard
    Public Partial Class AppearanceCustomizeKeys
        Inherits System.Windows.Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



    End Class

    ' >> radvirtualkeyboard-appearance-customize-keys-block_2-vb
    Public Class CustomLockKeyViewModel
        Inherits LockKeyViewModel
        Public Sub New(virtualKey As Integer, keyWidth As Double, keyHeight As Double, displayText As String)
            MyBase.New(virtualKey, keyWidth, keyHeight, displayText)
        End Sub

        Public Property Background As Brush
        Public Property Foreground As Brush
    End Class

    Public Class CustomModifierKeyViewModel
        Inherits ModifierKeyViewModel
        Public Sub New(virtualKey As Integer, keyWidth As Double, keyHeight As Double, displayText As String)
            MyBase.New(virtualKey, keyWidth, keyHeight, displayText)
        End Sub

        Public Property Background As Brush
        Public Property Foreground As Brush
    End Class

    Public Class CustomNumpadKeyViewModel
        Inherits NumpadKeyViewModel
        Public Sub New(virtualKey As Integer, keyWidth As Double, keyHeight As Double, displayText As String, alternateVirtualKey As Integer, alternateText As String)
            MyBase.New(virtualKey, keyWidth, keyHeight, displayText, alternateVirtualKey, alternateText)
        End Sub

        Public Property Background As Brush
        Public Property Foreground As Brush
    End Class

    Public Class CustomRegularKeyViewModel
        Inherits RegularKeyViewModel
        Public Sub New(virtualKey As Integer, keyWidth As Double, keyHeight As Double, showSecondaryText As Boolean, Optional displayText As String = Nothing)
            MyBase.New(virtualKey, keyWidth, keyHeight, showSecondaryText, displayText)
        End Sub

        Public Property Background As Brush
        Public Property Foreground As Brush
    End Class

    Public Class CustomSpecialKeyViewModel
        Inherits SpecialKeyViewModel
        Public Sub New(virtualKey As Integer, keyWidth As Double, keyHeight As Double, displayText As String)
            MyBase.New(virtualKey, keyWidth, keyHeight, displayText)
        End Sub

        Public Property Background As Brush
        Public Property Foreground As Brush
    End Class
    ' << radvirtualkeyboard-appearance-customize-keys-block_2-vb

    ' >> radvirtualkeyboard-appearance-customize-keys-block_3-vb
    Public Class CustomKeyFactory
        Inherits DefaultKeyFactory
        Private Shared ReadOnly specialColorKeyCodes As List(Of Integer) = New List(Of Integer)() From {
    20,
    9,
    192,
    160, ' Shift
    161,
    8,
    226,
    162, ' Ctrl
    91,
    164,
    165,
    93, ' Menu
    163,
    45,
    33,
    36, ' Home
    34,
    35,
    46, ' Del
    116,
    117,
    118,
    119 ' F5 to F8
}

        Public Property SpecialBrush As Brush
        Public Property EscapeBrush As Brush
        Public Property DefaultBrush As Brush
        Public Property EnterBrush As Brush
        Public Property SpaceBrush As Brush
        Public Property DefaultForeground As Brush

        Public Sub New()
            DefaultBrush = New SolidColorBrush(ColorConverter.ConvertFromString("#FCFCFC"))
            SpecialBrush = New SolidColorBrush(ColorConverter.ConvertFromString("#A64BAB"))
            SpaceBrush = New SolidColorBrush(ColorConverter.ConvertFromString("#FD4792"))
            EscapeBrush = New SolidColorBrush(ColorConverter.ConvertFromString("#1EAFC2"))
            EnterBrush = New SolidColorBrush(ColorConverter.ConvertFromString("#F0AAAC"))
            DefaultForeground = New SolidColorBrush(ColorConverter.ConvertFromString("#903C96"))
        End Sub

        Public Overrides Function CreateKey(virtualKey As Integer, Optional keyType As KeyType = KeyType.Normal, Optional displayText As String = Nothing, Optional width As Double = 1, Optional height As Double = 1, Optional alternateVirtualKey As Integer = -1, Optional alternateText As String = Nothing, Optional showSecondaryText As Boolean = False) As BaseKeyViewModel
            Dim keyModel = CreateCustomKey(virtualKey, keyType, displayText, width, height, alternateVirtualKey, alternateText, showSecondaryText)
            If virtualKey = 27 Then ' Esc
                SetCustomViewModelProperty(keyModel, "Background", EscapeBrush)
                SetCustomViewModelProperty(keyModel, "Foreground", Brushes.White)
            ElseIf virtualKey = 13 Then ' Enter
                SetCustomViewModelProperty(keyModel, "Background", EnterBrush)
                SetCustomViewModelProperty(keyModel, "Foreground", Brushes.White)
            ElseIf virtualKey = 32 Then ' Space
                SetCustomViewModelProperty(keyModel, "Background", SpaceBrush)
            ElseIf virtualKey = 144 Then ' NmLk
                SetCustomViewModelProperty(keyModel, "Foreground", Brushes.White)
            ElseIf specialColorKeyCodes.Contains(virtualKey) Then
                SetCustomViewModelProperty(keyModel, "Background", SpecialBrush)
                SetCustomViewModelProperty(keyModel, "Foreground", Brushes.White)
            End If
            Return keyModel
        End Function

        Private Function CreateCustomKey(virtualKey As Integer, keyType As KeyType, displayText As String, width As Double, height As Double, alternateVirtualKey As Integer, alternateText As String, showSecondaryText As Boolean) As BaseKeyViewModel
            Select Case keyType
                Case KeyType.Normal
                    Return New CustomRegularKeyViewModel(virtualKey, width, height, showSecondaryText, displayText) With {
                        .Background = DefaultBrush,
                        .Foreground = DefaultForeground
                    }
                Case KeyType.Special
                    Return New CustomSpecialKeyViewModel(virtualKey, width, height, displayText) With {
                        .Background = DefaultBrush,
                        .Foreground = DefaultForeground
                    }
                Case KeyType.Modifier
                    Return New CustomLockKeyViewModel(virtualKey, width, height, displayText) With {
                        .Background = DefaultBrush,
                        .Foreground = DefaultForeground
                    }
                Case KeyType.Lock
                    Return New CustomLockKeyViewModel(virtualKey, width, height, displayText) With {
                        .Background = DefaultBrush,
                        .Foreground = DefaultForeground
                    }
                Case KeyType.Numpad
                    Return New CustomNumpadKeyViewModel(virtualKey, width, height, displayText, alternateVirtualKey, alternateText) With {
                        .Background = DefaultBrush,
                        .Foreground = DefaultForeground
                    }
                Case Else
                    Throw New ArgumentException("Unknown key type")
            End Select
        End Function

        Private Shared Sub SetCustomViewModelProperty(viewModel As BaseKeyViewModel, propertyName As String, value As Object)
            Dim propertyInfo = viewModel.GetType().GetProperty(propertyName)
            If propertyInfo IsNot Nothing Then
                propertyInfo.SetValue(viewModel, value)
            End If
        End Sub
    End Class
    ' << radvirtualkeyboard-appearance-customize-keys-block_3-vb
End Namespace
