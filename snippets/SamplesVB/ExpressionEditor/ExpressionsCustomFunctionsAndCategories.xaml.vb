Imports System.Windows
Imports System
Imports System.Linq
Imports System.Collections.Generic
Imports System.Reflection
Imports System.ComponentModel
Imports Telerik.Windows.Controls.Expressions
Imports Telerik.Expressions

Namespace WpfApplication.SamplesCS.ExpressionEditor
    Public Partial Class ExpressionsCustomFunctionsAndCategories
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radexpressioneditor-expressions-custom-functions-and-categories-block_1-vb

        Public Class CustomExpressionEditorViewModel
            Inherits ExpressionEditorViewModel
            Protected Overrides Function GenerateCategories() As IEnumerable(Of EditorCategoryModel)
                Return MyBase.GenerateCategories()
            End Function

            Protected Overrides Function GetFunctionsItemModels() As IEnumerable(Of EditorModelBase)
                Return MyBase.GetFunctionsItemModels()
            End Function

            Protected Overrides Function GetFieldsItemModels(currentItem As Object) As IEnumerable(Of EditorModelBase)
                Return MyBase.GetFieldsItemModels(currentItem)
            End Function

            Protected Overrides Function GetOperatorsItemModels() As IEnumerable(Of EditorModelBase)
                Return MyBase.GetOperatorsItemModels()
            End Function

            Protected Overrides Function GetConstantsItemModels() As IEnumerable(Of EditorModelBase)
                Return MyBase.GetConstantsItemModels()
            End Function

            Protected Overrides Function GetFieldsCategory() As EditorCategoryModel
                Return MyBase.GetFieldsCategory()
            End Function
        End Class
        ' << radexpressioneditor-expressions-custom-functions-and-categories-block_1-vb

        Private Sub SetViewModel()
            ' >> radexpressioneditor-expressions-custom-functions-and-categories-block_2-vb

            Me.ExpressionEditor.ViewModel = New CustomExpressionEditorViewModel()
            ' << radexpressioneditor-expressions-custom-functions-and-categories-block_2-vb
        End Sub

        Public Class CustomExpressionEditorViewModelExtended
            Inherits ExpressionEditorViewModel
            ' >> radexpressioneditor-expressions-custom-functions-and-categories-block_3-vb

            Protected Overrides Function GenerateCategories() As IEnumerable(Of EditorCategoryModel)
                Dim list As List(Of EditorCategoryModel) = New List(Of EditorCategoryModel)(MyBase.GenerateCategories())

                Dim favorites As EditorCategoryModel = New EditorCategoryModel("Favorites")
                Dim math As EditorCategoryModel = New EditorCategoryModel("Math")
                Dim dateTime As EditorCategoryModel = New EditorCategoryModel("DateTime")

                math.Children.Add(New FunctionEditorItemModel(GetType(Math).GetMethod("Abs", BindingFlags.Public Or BindingFlags.Static, Nothing, New Type() {GetType(Double)}, Nothing), favorites.Name))
                math.Children.Add(New FunctionEditorItemModel(GetType(Math).GetMethod("Acos", BindingFlags.Public Or BindingFlags.Static), favorites.Name))
                math.Children.Add(New FunctionEditorItemModel(GetType(Math).GetMethod("Atan", BindingFlags.Public Or BindingFlags.Static), favorites.Name))
                math.Children.Add(New FunctionEditorItemModel(GetType(Math).GetMethod("Sqrt", BindingFlags.Public Or BindingFlags.Static), favorites.Name))
                dateTime.Children.Add(New FunctionEditorItemModel(GetType(Date).GetMethod("IsLeapYear", BindingFlags.Public Or BindingFlags.Static), favorites.Name))

                favorites.Children.Add(math)
                favorites.Children.Add(dateTime)

                list.Add(favorites)

                Return list
            End Function
            ' << radexpressioneditor-expressions-custom-functions-and-categories-block_3-vb

            ' >> radexpressioneditor-expressions-custom-functions-and-categories-custom_functions_context_class-vb

            Public Class CustomExpressionFunctionContext
                Inherits ExpressionFunctionContext

                Public Sub New()
                    MyBase.New(CreateRegistry())
                End Sub

                Private Shared Function CreateRegistry() As ExpressionFunctionRegistry
                    Dim registry As ExpressionFunctionRegistry =
            ExpressionFunctionRegistry.CreateWithBuiltInFunctions()

                    registry.AddGlobalFunction(
            GetType(CustomExpressionFunctionContext),
            NameOf(Discount),
            New Type() {GetType(Double), GetType(Double)})

                    registry.AddGlobalFunction(
            GetType(CustomExpressionFunctionContext),
            NameOf(Surcharge),
            New Type() {GetType(Double), GetType(Double)})

                    Return registry
                End Function

                Public Function Discount(price As Double, rate As Double) As Double
                    Return price * (1.0R - rate)
                End Function

                Public Function Surcharge(price As Double, rate As Double) As Double
                    Return price * (1.0R + rate)
                End Function
            End Class
            ' << radexpressioneditor-expressions-custom-functions-and-categories-custom_functions_context_class-vb

            Private Sub SetExpressionFunctionContext()
                ' >> radexpressioneditor-expressions-custom-functions-and-categories-custom_functions_set_context-vb

                ExpressionFunctionContext.Context = New CustomExpressionFunctionContext()
                ' << radexpressioneditor-expressions-custom-functions-and-categories-custom_functions_set_context-vb
            End Sub

            ' >> radexpressioneditor-expressions-custom-functions-and-categories-custom_functions_get_functions_item_models-vb

            Protected Overrides Function GetFunctionsItemModels() As IEnumerable(Of EditorModelBase)
                Dim list As List(Of EditorModelBase) = New List(Of EditorModelBase)(MyBase.GetFunctionsItemModels())

                Dim other = TryCast(list.First(Function(x) Equals(x.Name, "Other")), EditorCategoryModel)
                other.Children.Insert(5, New FunctionEditorItemModel(GetType(CustomExpressionFunctionContext).GetMethod("OnePlus", BindingFlags.Public Or BindingFlags.Instance), other.Name))
                other.Children.Add(New FunctionEditorItemModel(GetType(CustomExpressionFunctionContext).GetMethod("TwoPlus", BindingFlags.Public Or BindingFlags.Instance), other.Name))

                Return list
            End Function
            ' << radexpressioneditor-expressions-custom-functions-and-categories-custom_functions_get_functions_item_models-vb

            ' >> radexpressioneditor-expressions-custom-functions-and-categories-custom_functions-vb

            Protected Overrides Function GetOperatorsItemModels() As IEnumerable(Of EditorModelBase)
                Dim list As List(Of EditorModelBase) = New List(Of EditorModelBase)(MyBase.GetOperatorsItemModels())

                list.RemoveAll(Function(m) m.Name.StartsWith("/", StringComparison.CurrentCultureIgnoreCase))
                list.RemoveAll(Function(m) m.Name.StartsWith("Or", StringComparison.CurrentCultureIgnoreCase))
                list.RemoveAll(Function(m) m.Name.StartsWith("And", StringComparison.CurrentCultureIgnoreCase))
                list.RemoveAll(Function(m) m.Name.StartsWith("Not", StringComparison.CurrentCultureIgnoreCase))

                Return list
            End Function

            Protected Overrides Function GetConstantsItemModels() As IEnumerable(Of EditorModelBase)
                Dim list As List(Of EditorModelBase) = New List(Of EditorModelBase)(MyBase.GetConstantsItemModels())

                list.RemoveAll(Function(m) m.Name.StartsWith("null", StringComparison.CurrentCultureIgnoreCase))

                Return list
            End Function

            Protected Overrides Function GetFieldsItemModels(currentItem As Object) As IEnumerable(Of EditorModelBase)
                Dim list As List(Of EditorModelBase) = New List(Of EditorModelBase)(MyBase.GetFieldsItemModels(currentItem))

                list.RemoveAll(Function(m) m.Name.StartsWith("Discontinued", StringComparison.CurrentCultureIgnoreCase))

                Return list
            End Function

            Protected Overrides Function GetFieldsCategory() As EditorCategoryModel
                Dim fields = MyBase.GetFieldsCategory()
                If fields.Children.Any() Then
                    Dim subcategory = New EditorCategoryModel("Subcategory")
                    subcategory.Children.Add(fields.Children.First(Function(x) Equals(x.Name, "Car")))
                    fields.Children.Add(subcategory)
                End If

                Return fields
            End Function
            ' << radexpressioneditor-expressions-custom-functions-and-categories-custom_functions-vb
        End Class
    End Class
End Namespace
