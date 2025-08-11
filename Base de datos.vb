Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Linq




Public Class Base_de_Datos
    <DllImport("user32.DLL", EntryPoint:="ReleaseCapture")>
    Private Shared Sub ReleaseCapture()
    End Sub
    <DllImport("user32.DLL", EntryPoint:="SendMessage")>
    Private Shared Sub SendMessage(ByVal hWnd As System.IntPtr, ByVal wMsg As Integer, ByVal wParam As Integer, ByVal lParam As Integer)
    End Sub



    Private db As New Datos()
    ' Método para cargar un Alumno por ID
    Public Sub CargarAlumnoPorID(ByVal alumnoID As Integer)
        Dim alumno As Alumno = GestorXML.CargarAlumnos().FirstOrDefault(Function(a) a.ID = alumnoID)

        If alumno IsNot Nothing Then
            TextBox1.Text = alumno.Nombre ' Mostrar el nombre en el textbox de búsqueda
            Label12.Text = alumno.Universidad
            Label1.Text = alumno.Nacionalidad ' Asumo que Label1 es para Nacionalidad
            TextBox2.Text = String.Join(", ", alumno.MateriasAprobadas)
            TextBox3.Text = String.Join(",", alumno.MateriasNulas)
            ' *** Lógica para cargar la imagen: Prioriza CustomImagePath, luego RecursoImagenNombre ***
            Dim imagenParaMostrar As Image = Nothing

            If Not String.IsNullOrEmpty(alumno.CustomImagePath) Then
                ' Si hay una CustomImagePath, intenta cargar desde el archivo
                Dim fullPath As String = Path.Combine(Application.StartupPath, alumno.CustomImagePath)
                If File.Exists(fullPath) Then
                    Try
                        imagenParaMostrar = Image.FromFile(fullPath)
                    Catch ex As Exception
                        MessageBox.Show("Error al cargar imagen personalizada de alumno: " & ex.Message, "Error de Imagen", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End Try
                End If
            End If

            If imagenParaMostrar Is Nothing AndAlso Not String.IsNullOrEmpty(alumno.RecursoImagenNombre) Then
                ' Si no se cargó una imagen personalizada, intenta cargar desde My.Resources
                imagenParaMostrar = GestorXML.GetImageResourceByName(alumno.RecursoImagenNombre)
            End If
            ' Fin de la lógica de carga de imagen

            If imagenParaMostrar IsNot Nothing Then
                PictureBox1.Image = imagenParaMostrar
                PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage

            Else
                PictureBox1.Image = Nothing ' Limpiar si no hay imagen
            End If
        Else
            LimpiarCamposAlumno()
            MessageBox.Show("Científico joven (Alumno) con ID " & alumnoID.ToString() & " no encontrado.")
        End If
        '    If Not String.IsNullOrEmpty(alumno.RecursoImagenNombre) Then
        '        alumno.Foto = GestorXML.GetImageResourceByName(alumno.RecursoImagenNombre)
        '    Else
        '        alumno.Foto = Nothing ' Si no hay nombre de recurso, la foto será Nothing
        '    End If

        '    If alumno.Foto IsNot Nothing Then
        '        PictureBox1.Image = alumno.Foto
        '        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        '        ' Si "Fotografia" es otro PictureBox o Panel, y quieres que también muestre la imagen:


        '    Else
        '        PictureBox1.Image = Nothing ' Limpiar si no hay imagen

        '    End If
        'Else
        '    LimpiarCamposAlumno()
        '    MessageBox.Show("Científico joven (Alumno) con ID " & alumnoID.ToString() & " no encontrado.")
        'End If
        '    ' Cargar la imagen directamente desde la propiedad Foto (que ya contiene el recurso)
        '    If alumno.Foto IsNot Nothing Then
        '        PictureBox1.Image = alumno.Foto
        '        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        '        Fotografia.BackgroundImage = alumno.Foto
        '    Else
        '        PictureBox1.Image = Nothing ' O una imagen por defecto
        '    End If
        'Else
        '    LimpiarCamposAlumno()
        '    MessageBox.Show("Científico joven (Alumno) con ID " & alumnoID.ToString() & " no encontrado.")
        'End If
    End Sub

    ' Método para limpiar los campos de la interfaz del alumno (¡AÑADIR ESTE MÉTODO!)
    Private Sub LimpiarCamposAlumno()
        Label12.Text = ""
        Label1.Text = ""
        TextBox2.Clear()
        TextBox3.Clear()
        PictureBox1.Image = Nothing ' Limpiar la imagen
    End Sub

    Public Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim textoBusqueda As String = TextBox1.Text.Trim() ' Obtener el texto del TextBox de búsqueda

        If String.IsNullOrEmpty(textoBusqueda) Then
            MessageBox.Show("Por favor, ingrese un nombre o ID para buscar.", "Búsqueda Vacía", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LimpiarCamposAlumno()
            Return
        End If

        Dim alumnoEncontrado As Alumno = Nothing
        Dim idBuscado As Integer

        ' Intentar convertir el texto a un ID (número)
        If Integer.TryParse(textoBusqueda, idBuscado) Then
            ' Si es un número, intentar buscar por ID
            alumnoEncontrado = GestorXML.CargarAlumnos().FirstOrDefault(Function(a) a.ID = idBuscado)
        End If

        ' Si no se encontró por ID o no era un número, intentar buscar por nombre
        If alumnoEncontrado Is Nothing Then
            alumnoEncontrado = GestorXML.CargarAlumnos().FirstOrDefault(Function(a) a.Nombre.ToLower() = textoBusqueda.ToLower())
        End If

        ' Mostrar resultados
        If alumnoEncontrado IsNot Nothing Then
            ' Si se encontró, cargar los detalles del alumno usando su ID
            ' Limpiamos TextBox1.Text aquí antes de cargarlo, para que no muestre el ID si se buscó por ID
            ' y el usuario vea solo el nombre del científico. O déjalo como está.
            ' Para tu interfaz actual, donde TextBox1 muestra el nombre después de la búsqueda:
            TextBox1.Text = alumnoEncontrado.Nombre ' Actualiza el TextBox1 con el nombre encontrado
            CargarAlumnoPorID(alumnoEncontrado.ID) ' Cargar el resto de la información
        Else
            LimpiarCamposAlumno()
            MessageBox.Show("Científico joven (Alumno) no encontrado por nombre o ID.", "No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

    End Sub
    'Public Sub CargarAlumnoPorObjeto(ByVal alumnoASeleccionar As Alumno)
    '    If alumnoASeleccionar IsNot Nothing Then
    '        TextBox1.Text = alumnoASeleccionar.Nombre ' Establece el nombre
    '        Button1_Click(Button1, New EventArgs()) ' Llama al evento click del botón de búsqueda (Button1)
    '    End If
    'End Sub


    Private Sub Btom_Prof_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btom_Prof.Click
        Inf_Profesores.Show()
        Me.Close()

    End Sub



    Private Sub TextBox2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub


    Private Sub Btm_Salir_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btm_Salir.Click
        Dim respuesta As Integer

        respuesta = MsgBox("Esto cerrara mi libreria" & Chr(10) & Chr(10) & "Desea cerrar la aplicacion?", _
                                        vbYesNo + vbQuestion, "Cerrar aplicacion")
        If respuesta = 6 Then

            Application.Exit()
        End If

    End Sub

    

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        AddAlumno.Show()
        Me.Close()
    End Sub

    Private Sub BtnBaseDatoExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnBaseDatoExit.Click
        Dim respuesta As Integer

        respuesta = MsgBox("Esto cerrara mi libreria" & Chr(10) & Chr(10) & "Desea cerrar la aplicacion?", _
                                        vbYesNo + vbQuestion, "Cerrar aplicacion")
        If respuesta = 6 Then

            Application.Exit()
        End If
    End Sub

    Private Sub BtnBaseDatosMin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnBaseDatosMin.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub Panel1_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Panel1.MouseMove
        'Aqui llamamos el evento para arrastar Formulario
        ReleaseCapture()
        SendMessage(Me.Handle, &H112&, &HF012&, 0)
    End Sub

    Private Sub BtnMostrarListado_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnMostrarListado.Click
        ' Dentro de la clase Base_de_Datos

        Dim listadoForm As New FormListado()
        listadoForm.Show()
        Me.Close() ' Opcional: cerrar el formulario actual

    End Sub

    
End Class