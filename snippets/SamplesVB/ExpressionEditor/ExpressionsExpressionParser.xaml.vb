Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Linq
Imports System.Linq.Expressions
Imports Telerik.Expressions

Namespace WpfApplication.SamplesCS.ExpressionEditor
    Public Partial Class ExpressionsExpressionParser
        Inherits Window
        Private expressionParser As RadExpressionParser = New RadExpressionParser()
        Private expression As String = String.Empty
        Private ProductsGridView As RadGridView = New RadGridView()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub UseParseMethod()
            ' >> radexpressioneditor-expressions-expression-parser-example_1_using_the_parse_method-vb
            Try
                Dim lambdaExpression = expressionParser.Parse(expression)
                Dim result = lambdaExpression.Compile().DynamicInvoke().ToString()
            Catch ex As ExpressionParserException
                Dim errorMessages = String.Join(vbLf, ex.Errors.[Select](Function(er) er.Message))
            End Try
            ' << radexpressioneditor-expressions-expression-parser-example_1_using_the_parse_method-vb
        End Sub

        Private Sub UseTryParseMethod()
            ' >> radexpressioneditor-expressions-expression-parser-example_2_using_the_tryparse_method-vb
            Dim lambdaExpression As LambdaExpression
            Dim isExpressionValid = expressionParser.TryParse(expression, lambdaExpression)
            If isExpressionValid Then
                Dim result = lambdaExpression.Compile().DynamicInvoke().ToString()
            Else
                ' display an error message
            End If
            ' << radexpressioneditor-expressions-expression-parser-example_2_using_the_tryparse_method-vb
        End Sub

        Private Sub SetItemProperty()
            ' >> radexpressioneditor-expressions-expression-parser-example_3_setting_the_item_property-vb
            expressionParser.Item = ProductsGridView.SelectedItem
            ' << radexpressioneditor-expressions-expression-parser-example_3_setting_the_item_property-vb
        End Sub

        Private Sub PassItemAsParameter()
            ' >> radexpressioneditor-expressions-expression-parser-example_4_passing_the_item_as_a_parameter_of_the_expression-vb
            Dim lambdaExpression = expressionParser.Parse(expression)
            Dim result As String
            If lambdaExpression.Parameters.Count = 1 Then
                result = lambdaExpression.Compile().DynamicInvoke(expressionParser.Item).ToString()
            Else
                result = lambdaExpression.Compile().DynamicInvoke().ToString()
            End If
            ' << radexpressioneditor-expressions-expression-parser-example_4_passing_the_item_as_a_parameter_of_the_expression-vb
        End Sub
    End Class
End Namespace
