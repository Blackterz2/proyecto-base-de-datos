Imports System.Linq
Imports System.Runtime.InteropServices

Public Class FormListado

    ' Métodos para arrastrar el formulario (copiados de tus otros formularios)
    <DllImport("user32.DLL", EntryPoint:="ReleaseCapture")>
    Private Shared Sub ReleaseCapture()
    End Sub
    <DllImport("user32.DLL", EntryPoint:="SendMessage")>
    Private Shared Sub SendMessage(ByVal hWnd As System.IntPtr, ByVal wMsg As Integer, ByVal wParam As Integer, ByVal lParam As Integer)
    End Sub

    ' Manejador para arrastrar el formulario (puedes ajustar el Handles a un Panel si tienes uno)
    Private Sub FormListado_MouseMove(ByVal sender As Object, ByVal e As MouseEventArgs) Handles Me.MouseMove
        ReleaseCapture()
        SendMessage(Me.Handle, &H112&, &HF012&, 0)
    End Sub

    Private Sub FormListado_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        CargarListas()
    End Sub

    ' Método para cargar y ordenar las listas
    Public Sub CargarListas()
        ' Limpiar ListBox antes de recargar
        lstAlumnos.Items.Clear()
        lstProfesores.Items.Clear()

        ' 1. Cargar Científicos Jóvenes (Alumnos) desde XML
        Dim cientificosJovenes As List(Of Alumno) = GestorXML.CargarAlumnos()
        Dim jovenesOrdenados As List(Of Alumno) = cientificosJovenes.OrderBy(Function(a) a.Nombre).ToList()

        ' Rellenar el ListBox de Científicos Jóvenes
        For Each joven As Alumno In jovenesOrdenados
            Dim item As New ListBoxItem(joven.Nombre, joven.ID) ' Usamos una clase auxiliar ListBoxItem
            lstAlumnos.Items.Add(item)
            'lstAlumnos.Items.Add(joven.Nombre)
        Next
        ' Mostrar la cantidad de elementos
        lblCantidadAlumnos.Text = "Cantidad de Científicos Jóvenes: " & lstAlumnos.Items.Count.ToString()



        ' 2. Cargar Científicos Adultos / con Legado (Profesores) desde XML
        Dim cientificosAdultos As List(Of Profesor) = GestorXML.CargarProfesor()
        Dim adultosOrdenados As List(Of Profesor) = cientificosAdultos.OrderBy(Function(p) p.Nombre).ToList()

        ' Rellenar el ListBox de Científicos Adultos
        For Each adulto As Profesor In adultosOrdenados
            Dim item As New ListBoxItem(adulto.Nombre, adulto.ID) ' Usamos una clase auxiliar ListBoxItem
            lstProfesores.Items.Add(item)
            'lstProfesores.Items.Add(adulto.Nombre)
        Next
        ' Mostrar la cantidad de elementos
        lblCantidadProfesores.Text = "Cantidad de Científicos Adultos: " & lstProfesores.Items.Count.ToString()
    End Sub

    Private Sub btnVolver_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnVolver.Click
        ' Vuelve al formulario principal (Base_de_Datos)
        Dim mainForm As New Base_de_Datos()
        mainForm.Show()
        Me.Close()
    End Sub

    ' Al hacer clic en un Científico Joven (Alumno)
    Private Sub lstAlumnos_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles lstAlumnos.SelectedIndexChanged
        If lstAlumnos.SelectedIndex >= 0 Then
            Dim selectedItem As ListBoxItem = CType(lstAlumnos.SelectedItem, ListBoxItem)
            Dim idSeleccionado As Integer = selectedItem.ID ' Obtenemos el ID del objeto ListBoxItem

            ' No necesitamos cargar la lista completa aquí, el formulario de detalle la cargará
            Dim formularioDetalleAlumno As New Base_de_Datos()
            formularioDetalleAlumno.CargarAlumnoPorID(idSeleccionado) ' Llama al nuevo método que busca por ID
            formularioDetalleAlumno.Show()
            Me.Close()

            'Dim nombreSeleccionado As String = lstAlumnos.SelectedItem.ToString()
            'Dim jovenSeleccionado As Alumno = GestorXML.CargarAlumnos().FirstOrDefault(Function(a) a.Nombre.Equals(nombreSeleccionado, StringComparison.OrdinalIgnoreCase))

            'If jovenSeleccionado IsNot Nothing Then
            '    ' Crear una instancia del formulario de detalles de alumno
            '    Dim formularioDetalleAlumno As New Base_de_Datos()
            '    formularioDetalleAlumno.CargarAlumnoPorObjeto(jovenSeleccionado) ' Llama al nuevo método
            '    formularioDetalleAlumno.Show()
            'Me.Close() ' Cierra el formulario de listado

        End If
    End Sub

    ' Al hacer clic en un Científico Adulto (Profesor)
    Private Sub lstProfesores_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles lstProfesores.SelectedIndexChanged
        If lstProfesores.SelectedIndex >= 0 Then
            Dim selectedItem As ListBoxItem = CType(lstProfesores.SelectedItem, ListBoxItem)
            Dim idSeleccionado As Integer = selectedItem.ID ' Obtenemos el ID del objeto ListBoxItem

            Dim formularioDetalleProfesor As New Inf_Profesores()
            formularioDetalleProfesor.CargarProfesorPorID(idSeleccionado) ' Llama al nuevo método que busca por ID
            formularioDetalleProfesor.Show()
            Me.Close()


            'If lstProfesores.SelectedIndex >= 0 Then
            '    Dim nombreSeleccionado As String = lstProfesores.SelectedItem.ToString()
            '    Dim adultoSeleccionado As Profesor = GestorXML.CargarProfesor().FirstOrDefault(Function(p) p.Nombre.Equals(nombreSeleccionado, StringComparison.OrdinalIgnoreCase))

            '    If adultoSeleccionado IsNot Nothing Then
            '        ' Crear una instancia del formulario de detalles de profesor
            '        Dim formularioDetalleProfesor As New Inf_Profesores()
            '        ' Similar al caso de Alumno, asumo que Inf_Profesores tiene una forma de cargar el profesor
            '        'formularioDetalleProfesor.TextBox4.Text = adultoSeleccionado.Nombre ' Establece el nombre para que el formulario lo busque
            '        ' O, si es posible, pasa el objeto directamente al constructor o propiedad
            '        ' formularioDetalleProfesor.ProfesorActual = adultoSeleccionado ' Si tienes una propiedad pública ProfesorActual en Inf_Profesores
            '        formularioDetalleProfesor.CargarProfesorPorObjeto(adultoSeleccionado) ' Llama al nuevo método

            '        formularioDetalleProfesor.Show()
            '        Me.Close() ' Cierra el formulario de listado

        End If
    End Sub

End Class

' CLASE AUXILIAR para almacenar Nombre e ID en el ListBox
Public Class ListBoxItem
    Public Property Name As String
    Public Property ID As Integer

    Public Sub New(ByVal name As String, ByVal id As Integer)
        Me.Name = name
        Me.ID = id
    End Sub

    Public Overrides Function ToString() As String
        Return Me.Name ' El ListBox mostrará solo el nombre
    End Function
End Class

