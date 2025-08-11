Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Linq


Public Class Inf_Profesores
    <DllImport("user32.DLL", EntryPoint:="ReleaseCapture")>
    Private Shared Sub ReleaseCapture()
    End Sub
    <DllImport("user32.DLL", EntryPoint:="SendMessage")>
    Private Shared Sub SendMessage(ByVal hWnd As System.IntPtr, ByVal wMsg As Integer, ByVal wParam As Integer, ByVal lParam As Integer)
    End Sub

    Private db As New DatosProf



    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim respuesta As Integer

        respuesta = MsgBox("Esto cerrara mi libreria" & Chr(10) & Chr(10) & "Desea cerrar la aplicacion?", _
                                        vbYesNo + vbQuestion, "Cerrar aplicacion")
        If respuesta = 6 Then

            Application.Exit()
        End If

    End Sub


    Private Sub Btn_Alumno_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Alumno.Click
        Base_de_Datos.Show()
        Me.Close()
    End Sub



    Private Sub Form1_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load

    End Sub

    Public Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim textoBusqueda As String = TextBox4.Text.Trim() ' Obtener el texto del TextBox de búsqueda

        If String.IsNullOrEmpty(textoBusqueda) Then
            MessageBox.Show("Por favor, ingrese un nombre o ID para buscar.", "Búsqueda Vacía", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LimpiarCamposProfesor()
            Return
        End If

        Dim profesorEncontrado As Profesor = Nothing
        Dim idBuscado As Integer

        ' Intentar convertir el texto a un ID (número)
        If Integer.TryParse(textoBusqueda, idBuscado) Then
            ' Si es un número, intentar buscar por ID
            profesorEncontrado = GestorXML.CargarProfesor().FirstOrDefault(Function(p) p.ID = idBuscado)
        End If

        ' Si no se encontró por ID o no era un número, intentar buscar por nombre
        If profesorEncontrado Is Nothing Then
            profesorEncontrado = GestorXML.CargarProfesor().FirstOrDefault(Function(p) p.Nombre.ToLower() = textoBusqueda.ToLower())
        End If

        ' Mostrar resultados
        If profesorEncontrado IsNot Nothing Then
            ' Actualiza el TextBox4 con el nombre encontrado
            TextBox4.Text = profesorEncontrado.Nombre
            CargarProfesorPorID(profesorEncontrado.ID) ' Cargar el resto de la información
        Else
            LimpiarCamposProfesor()
            MessageBox.Show("Científico (Profesor) no encontrado por nombre o ID.", "No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Public Sub CargarProfesorPorID(ByVal profesorID As Integer)
        Dim profesor As Profesor = GestorXML.CargarProfesor().FirstOrDefault(Function(p) p.ID = profesorID)

        If profesor IsNot Nothing Then
            
            TextBox4.Text = profesor.Nombre

            Label3.Text = profesor.Ocupacion
            TextBox3.Text = profesor.ConocidoPor
            TextBox1.Text = String.Join(", ", profesor.DatoCurioso) ' Asumo que es DatoCurioso
            TextBox2.Text = String.Join(",", profesor.ErrorVida) ' Asumo que es ErrorVida

            ' *** Lógica para cargar la imagen: Prioriza CustomImagePath, luego RecursoImagenNombre ***
            Dim imagenParaMostrar As Image = Nothing

            If Not String.IsNullOrEmpty(profesor.CustomImagePath) Then
                Dim fullPath As String = Path.Combine(Application.StartupPath, profesor.CustomImagePath)
                If File.Exists(fullPath) Then
                    Try
                        imagenParaMostrar = Image.FromFile(fullPath)
                    Catch ex As Exception
                        MessageBox.Show("Error al cargar imagen personalizada de científico: " & ex.Message, "Error de Imagen", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End Try
                End If
            End If

            If imagenParaMostrar Is Nothing AndAlso Not String.IsNullOrEmpty(profesor.RecursoImagenNombre) Then
                imagenParaMostrar = GestorXML.GetImageResourceByName(profesor.RecursoImagenNombre)
            End If
            ' Fin de la lógica de carga de imagen

            If imagenParaMostrar IsNot Nothing Then
                PictureBox1.Image = imagenParaMostrar
                PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
            Else
                PictureBox1.Image = Nothing
            End If
        Else
            LimpiarCamposProfesor()
            MessageBox.Show("Científico (Profesor) con ID " & profesorID.ToString() & " no encontrado.")
        End If
        
    End Sub
    ' Método para limpiar los campos de la interfaz del profesor (¡AÑADIR ESTE MÉTODO!)
    Private Sub LimpiarCamposProfesor()
        Label3.Text = ""
        TextBox3.Clear()
        TextBox1.Clear()
        TextBox2.Clear()
        PictureBox1.Image = Nothing ' Limpiar la imagen
    End Sub
   


   

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        AddAlumno.Show()
        Me.Close()
    End Sub

    Private Sub BtnExitProf_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnExitProf.Click
        Dim respuesta As Integer

        respuesta = MsgBox("Esto cerrara mi libreria" & Chr(10) & Chr(10) & "Desea cerrar la aplicacion?", _
                                        vbYesNo + vbQuestion, "Cerrar aplicacion")
        If respuesta = 6 Then

            Application.Exit()
        End If
    End Sub

    Private Sub BtnMinProf_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnMinProf.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub PanelProf_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PanelProf.MouseMove
        'Aqui llamamos el evento para arrastar Formulario
        ReleaseCapture()
        SendMessage(Me.Handle, &H112&, &HF012&, 0)
    End Sub

    Private Sub BtnCientMostrarListado_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCientMostrarListado.Click
        Dim listadoForm As New FormListado()
        listadoForm.Show()
        Me.Close() ' Opcional: cerrar el formulario actual
    End Sub
End Class