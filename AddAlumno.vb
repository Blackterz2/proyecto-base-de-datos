Imports System.Runtime.InteropServices                              'Función de Arrastre del formulario
Imports System.Linq ' Necesario para Max()
Imports System.IO
Public Class AddAlumno

    ' Metodo de Windons
    <DllImport("user32.DLL", EntryPoint:="ReleaseCapture")>
    Private Shared Sub ReleaseCapture()
    End Sub
    <DllImport("user32.DLL", EntryPoint:="SendMessage")>
    Private Shared Sub SendMessage(ByVal hWnd As System.IntPtr, ByVal wMsg As Integer, ByVal wParam As Integer, ByVal lParam As Integer)
    End Sub

    'Private rutaImagenAlumno As String = ""

    'Private rutaImagenProfesor As String = "" ' Nueva variable para la imagen del profesor (para claridad)
    Private rutaImagenAlumnoSeleccionada As String = ""
    Private rutaImagenProfesorSeleccionada As String = ""
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        ' Obtener los datos del formulario
        If ComboBox1.Text = "Alumno" Then
            Dim nombre As String = TextBox1.Text
            Dim universidad As String = TextBox2.Text
            Dim Nacionalidad As String = TextBox3.Text
            Dim materiasD As List(Of String) = TextBox4.Text.Split(",").ToList()
            Dim materiasN As List(Of String) = TextBox5.Text.Split(",").ToList()
            'Dim imagenCargada As Image = Nothing


            Dim imagenParaObjeto As Image = Nothing ' Objeto Image para el constructor
            Dim recursoImagenNombre As String = "" ' Nombre del recurso (si aplica)
            Dim customImagePath As String = "" ' Ruta personalizada (si aplica)

            ' Lógica para manejar la imagen subida por el usuario
            If Not String.IsNullOrEmpty(rutaImagenAlumnoSeleccionada) Then
                Try
                    Dim fileName As String = Path.GetFileName(rutaImagenAlumnoSeleccionada)
                    customImagePath = Path.Combine("ImagenesUsuarios", fileName) ' Ruta RELATIVA para guardar en XML
                    Dim fullDestPath As String = Path.Combine(Application.StartupPath, customImagePath) ' Ruta ABSOLUTA para copiar

                    ' Asegurarse de que la carpeta de destino exista
                    Dim destDirectory As String = Path.GetDirectoryName(fullDestPath)
                    If Not Directory.Exists(destDirectory) Then
                        Directory.CreateDirectory(destDirectory)
                    End If

                    ' Copiar el archivo (Sobrescribir si ya existe)
                    File.Copy(rutaImagenAlumnoSeleccionada, fullDestPath, True)
                    imagenParaObjeto = Image.FromFile(fullDestPath) ' Cargar la imagen copiada para el objeto en memoria

                    recursoImagenNombre = "" ' No es un recurso My.Resources si se subió un archivo
                Catch ex As Exception
                    MessageBox.Show("Error al copiar o cargar la imagen del alumno: " & ex.Message, "Error de Imagen", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End Try
            Else
                ' Si no se seleccionó una imagen del disco, puedes asignar un recurso por defecto o dejarla vacía
                imagenParaObjeto = Nothing
                recursoImagenNombre = ""
                customImagePath = ""
            End If

            ' Cargar la imagen si se seleccionó una
            'If Not String.IsNullOrEmpty(Button5.Text) Then ' Asumo Button5 es para seleccionar imagen del Alumno
            '    Try
            '        imagenCargada = Image.FromFile(Button5.Text) ' Button5.Text ahora contiene la ruta temporal
            '    Catch ex As Exception
            '        MessageBox.Show("Error al cargar imagen para Alumno: " & ex.Message, "Error de Imagen", MessageBoxButtons.OK, MessageBoxIcon.Error)
            '        Return
            '    End Try
            'End If

            ' Generar un nuevo ID único para el Alumno
            Dim listaActualAlumnos As List(Of Alumno) = GestorXML.CargarAlumnos()
            Dim nuevoIDAlumno As Integer = 1
            If listaActualAlumnos.Any() Then
                nuevoIDAlumno = listaActualAlumnos.Max(Function(a) a.ID) + 1
            End If

            ' Crear un nuevo alumno
            Dim nuevoAlumno As New Alumno(nuevoIDAlumno, nombre, Nacionalidad, universidad, materiasD, materiasN, imagenParaObjeto, recursoImagenNombre, customImagePath)

            ' Agregar el nuevo alumno a la lista

            'Dim listaActual As List(Of Alumno) = GestorXML.CargarAlumnos()
            listaActualAlumnos.Add(nuevoAlumno)
            GestorXML.GuardarAlumnos(listaActualAlumnos)


            ' Limpiar los campos del formulario
            TextBox1.Clear() : TextBox2.Clear() : TextBox3.Clear() : TextBox4.Clear() : TextBox5.Clear()
            Button5.Text = "Seleccionar Imagen Alumno" ' Restablecer texto del botón
            rutaImagenAlumnoSeleccionada = "" ' Limpiar la ruta temporal

            MessageBox.Show("Alumno agregado exitosamente.")
            Base_de_Datos.Show()
            Me.Close()
        Else
            MessageBox.Show("Selecciono Cientifico.")
        End If
    End Sub

    'Private Sub btnSeleccionarImagen_Click(ByVal sender As Object, ByVal e As EventArgs)
    '    ' Abrir un cuadro de diálogo para seleccionar una imagen
    '    Dim openFileDialog As New OpenFileDialog()
    '    openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp.gif"

    '    If openFileDialog.ShowDialog() = DialogResult.OK Then
    '        rutaImagenAlumno = openFileDialog.FileName
    '        Button2.Text = rutaImagenAlumno


    '    End If





    'End Sub
    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim openFileDialog As New OpenFileDialog()
        openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp"
        If openFileDialog.ShowDialog() = DialogResult.OK Then
            rutaImagenProfesorSeleccionada = openFileDialog.FileName ' Almacena la ruta completa aquí
            Button4.Text = Path.GetFileName(rutaImagenProfesorSeleccionada) ' Muestra solo el nombre del archivo en el botón
        End If
        'Dim openFileDialog As New OpenFileDialog()
        'openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp"
        'If openFileDialog.ShowDialog() = DialogResult.OK Then
        '    Button4.Text = openFileDialog.FileName ' Almacena la ruta en el texto del botón
        'End If
    End Sub


    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Dim openFileDialog As New OpenFileDialog()
        openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
        If openFileDialog.ShowDialog() = DialogResult.OK Then
            rutaImagenAlumnoSeleccionada = openFileDialog.FileName ' Almacena la ruta completa aquí
            Button5.Text = Path.GetFileName(rutaImagenAlumnoSeleccionada) ' Muestra solo el nombre del archivo en el botón
        End If
        'Dim openFileDialog As New OpenFileDialog()
        'openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
        'If openFileDialog.ShowDialog() = DialogResult.OK Then
        '    Button5.Text = openFileDialog.FileName ' Almacena la ruta en el texto del botón
        'End If

    End Sub
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If ComboBox1.Text = "Cientifico" Then
            Dim cientifico As String = TextBox6.Text
            Dim ocupacion As String = TextBox8.Text
            Dim conocidoPor As String = TextBox9.Text
            Dim datoCurioso As List(Of String) = TextBox10.Text.Split(","c).ToList()
            Dim errorVida As List(Of String) = TextBox7.Text.Split(","c).ToList()
            'Dim imagenCargada As Image = Nothing ' Variable para la imagen
            Dim imagenParaObjeto As Image = Nothing
            Dim recursoImagenNombre As String = ""
            Dim customImagePath As String = ""

            ' Lógica para manejar la imagen subida por el usuario
            If Not String.IsNullOrEmpty(rutaImagenProfesorSeleccionada) Then
                Try
                    Dim fileName As String = Path.GetFileName(rutaImagenProfesorSeleccionada)
                    customImagePath = Path.Combine("ImagenesUsuarios", fileName)
                    Dim fullDestPath As String = Path.Combine(Application.StartupPath, customImagePath)

                    Dim destDirectory As String = Path.GetDirectoryName(fullDestPath)
                    If Not Directory.Exists(destDirectory) Then
                        Directory.CreateDirectory(destDirectory)
                    End If

                    File.Copy(rutaImagenProfesorSeleccionada, fullDestPath, True)
                    imagenParaObjeto = Image.FromFile(fullDestPath)

                    recursoImagenNombre = ""
                Catch ex As Exception
                    MessageBox.Show("Error al copiar o cargar la imagen del científico: " & ex.Message, "Error de Imagen", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End Try
            Else
                imagenParaObjeto = Nothing
                recursoImagenNombre = ""
                customImagePath = ""
            End If
            '' Cargar la imagen si se seleccionó una
            'If Not String.IsNullOrEmpty(Button4.Text) Then ' Asumo Button4 es para seleccionar imagen del Científico
            '    Try
            '        imagenCargada = Image.FromFile(Button4.Text) ' Button4.Text ahora contiene la ruta temporal
            '    Catch ex As Exception
            '        MessageBox.Show("Error al cargar imagen para Científico: " & ex.Message, "Error de Imagen", MessageBoxButtons.OK, MessageBoxIcon.Error)
            '        Return
            '    End Try
            'End If

            Dim listaActualProfesores As List(Of Profesor) = GestorXML.CargarProfesor()
            Dim nuevoIDProfesor As Integer = 1
            If listaActualProfesores.Any() Then
                nuevoIDProfesor = listaActualProfesores.Max(Function(p) p.ID) + 1
            End If

            ' Crear nuevo profesor sin ImagenPath, pasando imagenCargada
            Dim nuevoProfesor As New Profesor(nuevoIDProfesor, cientifico, conocidoPor, ocupacion, datoCurioso, errorVida, imagenParaObjeto, recursoImagenNombre, customImagePath)

            listaActualProfesores.Add(nuevoProfesor)
            GestorXML.Guardarprofesor(listaActualProfesores)

            ' Limpiar campos
            TextBox6.Clear() : TextBox8.Clear() : TextBox9.Clear() : TextBox10.Clear() : TextBox7.Clear()
            Button4.Text = ""

            MessageBox.Show("Cientifico agregado exitosamente con ID: " & nuevoIDProfesor.ToString())
            Inf_Profesores.Show()
            Me.Close()
        Else
            MessageBox.Show("No selecciono Cientifico")
        End If

    End Sub

   

    Private Sub BtnExitAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnExitAdd.Click
        Base_de_Datos.Show()
        Me.Close()

    End Sub

    Private Sub BtnMinAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnMinAdd.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub Panel1add_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Panel1add.MouseMove
        'Aqui llamamos el evento para arrastar Formulario
        ReleaseCapture()
        SendMessage(Me.Handle, &H112&, &HF012&, 0)
    End Sub



    
End Class

