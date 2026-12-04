Imports System
Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Collections.Generic
Imports System.Windows.Controls
Imports System.Windows.Media.Imaging

Namespace WpfApplication.SamplesCS.Carousel
    Public Partial Class CarouselGettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radcarousel-carousel-getting-started-example_4_setting_radcarousel_s_itemssource-vb
            Me.MyCarousel.ItemsSource = EmployeeService.GetEmployees()
            ' << radcarousel-carousel-getting-started-example_4_setting_radcarousel_s_itemssource-vb

            ' >> radcarousel-carousel-getting-started-example_5_setting_radcarousel_s_itemssource_to_a_list_of_images-vb
            Dim myImages As List(Of Image) = New List(Of Image)()
            Dim myImage As Image = New Image()
            myImage.Source = New BitmapImage(New Uri("/Images/nature1.jpg", UriKind.Relative))
            myImage.Height = 200
            myImage.Width = 200
            myImages.Add(myImage)
            Dim myImage1 As Image = New Image()
            myImage1.Source = New BitmapImage(New Uri("/Images/nature2.jpg", UriKind.Relative))
            myImage1.Height = 200
            myImage1.Height = 200
            myImages.Add(myImage1)
            Dim myImage2 As Image = New Image()
            myImage2.Source = New BitmapImage(New Uri("/Images/nature15.jpg", UriKind.Relative))
            myImage2.Width = 200
            myImage.Height = 200
            myImages.Add(myImage2)
            Dim myImage3 As Image = New Image()
            myImage3.Source = New BitmapImage(New Uri("/Images/nature19.jpg", UriKind.Relative))
            myImage3.Height = 200
            myImage3.Width = 200
            myImages.Add(myImage3)
            Dim myImage4 As Image = New Image()
            myImage4.Source = New BitmapImage(New Uri("/Images/nature26.jpg", UriKind.Relative))
            myImage4.Height = 200
            myImage4.Width = 200
            myImages.Add(myImage4)
            Me.MyCarousel.ItemsSource = myImages
            ' << radcarousel-carousel-getting-started-example_5_setting_radcarousel_s_itemssource_to_a_list_of_images-vb
        End Sub

        ' >> radcarousel-carousel-getting-started-example_2_the_employee_class-vb
        Public Class Employee
            Public Property FirstName As String
            Public Property LastName As String
            Public Property Age As Integer
            Public Property Position As String
        End Class
        ' << radcarousel-carousel-getting-started-example_2_the_employee_class-vb

        ' >> radcarousel-carousel-getting-started-example_3_the_employeeservice_class-vb
        Public Class EmployeeService
            Public Shared Function GetEmployees() As ObservableCollection(Of Employee)
                Dim employees As ObservableCollection(Of Employee) = New ObservableCollection(Of Employee)()
                Dim employee As Employee = New Employee()
                employee.FirstName = "Margaret"
                employee.LastName = "Peacock"
                employee.Position = "Sales Representative"
                employee.Age = 24
                employees.Add(employee)
                employee = New Employee()
                employee.FirstName = "Steven"
                employee.LastName = "Buchanan"
                employee.Position = "Sales Manager"
                employee.Age = 44
                employees.Add(employee)
                employee = New Employee()
                employee.FirstName = "Michael"
                employee.LastName = "Suyama"
                employee.Position = "Sales Representative"
                employee.Age = 33
                employees.Add(employee)
                employee = New Employee()
                employee.FirstName = "Robert"
                employee.LastName = "King"
                employee.Position = "Sales Representative"
                employee.Age = 28
                employees.Add(employee)
                employee = New Employee()
                employee.FirstName = "Laura"
                employee.LastName = "Callahan"
                employee.Position = "Inside Sales Coordinator"
                employee.Age = 26
                employees.Add(employee)
                employee = New Employee()
                employee.FirstName = "Anne"
                employee.LastName = "Dodsworth"
                employee.Position = "Sales Representative"
                employee.Age = 30
                employees.Add(employee)

                Return employees
            End Function
        End Class
        ' << radcarousel-carousel-getting-started-example_3_the_employeeservice_class-vb


    End Class
End Namespace
