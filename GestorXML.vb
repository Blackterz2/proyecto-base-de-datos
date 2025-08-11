Imports System.IO
Imports System.Xml.Serialization
'System.IO: Contiene clases para manejar archivos y flujos de datos.
Imports System.Xml.Linq ' Añadir para facilitar la lectura de XML simple
Imports System.Drawing
'System.Xml.Serialization: Contiene clases para serializar y deserializar objetos a XML.

Public Class GestorXML
    Public Shared rutaArchivo As String = "alumnos.xml"
    Public Shared rutaArchivoP As String = "Profesor.xml"
    ' Nuevas rutas para los archivos de solo nombres
    Public Shared rutaNombresAlumnos As String = "nombres_alumnos.xml"
    Public Shared rutaNombresProfesores As String = "nombres_profesores.xml"

    ' Se define una clase llamada GestorXML para manejar la persistencia.
    'rutaArchivo es una variable privada y estática que guarda la ruta del archivo XML donde se almacenarán los datos.
    'Está estática (Shared), así que es compartida por todas las instancias (en este caso no se crean instancias, pues todos los métodos también son Shared)

    Public Shared Sub GuardarAlumnos(ByVal alumnos As List(Of Alumno))
        Try
            Dim serializer As New XmlSerializer(GetType(List(Of Alumno)))

            Using writer As New StreamWriter("alumnos.xml")
                serializer.Serialize(writer, alumnos)
            End Using
            Console.WriteLine("Serialización completada correctamente.")
        Catch ex As InvalidOperationException
            Console.WriteLine("Error al serializar: " & ex.InnerException.Message)
        End Try

    End Sub

    '    Propósito: Recibe una lista de objetos Alumno y la guarda serializada en XML en el archivo alumnos.xml.
    'Se crea un objeto XmlSerializer para serializar una lista de objetos del tipo Alumno.
    'StreamWriter abre el archivo en la ruta indicada para escribir.
    'serializer.Serialize(writer, alumnos) convierte la lista de Alumno en XML y la escribe en el archivo.
    'El bloque Using garantiza que el archivo se cierre correctamente al finalizar, incluso si hay errores.

    Public Shared Function CargarAlumnos() As List(Of Alumno)
        If Not File.Exists(rutaArchivo) OrElse New FileInfo(rutaArchivo).Length = 0 Then
            Return New List(Of Alumno)()
        End If

        'If Not File.Exists("alumnos.xml") OrElse New FileInfo("alumnos.xml").Length = 0 Then
        '    Return New List(Of Alumno)()
        'End If

        'Dim serializer As New XmlSerializer(GetType(List(Of Alumno)))
        'Using reader As New StreamReader("alumnos.xml")
        '    Return CType(serializer.Deserialize(reader), List(Of Alumno))
        'End Using
        Try
            Dim serializer As New XmlSerializer(GetType(List(Of Alumno)))
            Using reader As New StreamReader("alumnos.xml")
                Return CType(serializer.Deserialize(reader), List(Of Alumno))
            End Using
        Catch ex As Exception
            Console.WriteLine("Error al deserializar alumnos: " & ex.Message)
            Return New List(Of Alumno)()
        End Try
    End Function







    Public Shared Sub Guardarprofesor(ByVal profe As List(Of Profesor))
        Dim serializer As New XmlSerializer(GetType(List(Of Profesor)))
        Using writer As New StreamWriter(rutaArchivoP)
            serializer.Serialize(writer, profe)
        End Using
    End Sub

    Public Shared Function CargarProfesor() As List(Of Profesor)
        If Not File.Exists(rutaArchivoP) OrElse New FileInfo(rutaArchivoP).Length = 0 Then
            Return New List(Of Profesor)()
        End If

        Dim serializer As New XmlSerializer(GetType(List(Of Profesor)))
        Using reader As New StreamReader(rutaArchivoP)
            Return CType(serializer.Deserialize(reader), List(Of Profesor))
        End Using
    End Function


    ' NUEVO MÉTODO: Cargar solo nombres de Alumnos
    Public Shared Function CargarNombresAlumnos() As List(Of String)
        Dim nombres As New List(Of String)()
        If File.Exists(rutaNombresAlumnos) Then
            Try
                Dim doc As XDocument = XDocument.Load(rutaNombresAlumnos)
                For Each elementoNombre As XElement In doc.Descendants("Nombre")
                    nombres.Add(elementoNombre.Value)
                Next
            Catch ex As Exception
                Console.WriteLine("ERROR al cargar nombres de alumnos desde XML: " & ex.Message)
                MessageBox.Show("ERROR al cargar nombres de alumnos desde XML: " & ex.Message, "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
        Return nombres.OrderBy(Function(n) n).ToList() ' Devolver ya ordenado alfabéticamente
    End Function

    ' NUEVO MÉTODO: Cargar solo nombres de Profesores
    Public Shared Function CargarNombresProfesores() As List(Of String)
        Dim nombres As New List(Of String)()
        If File.Exists(rutaNombresProfesores) Then
            Try
                Dim doc As XDocument = XDocument.Load(rutaNombresProfesores)
                For Each elementoNombre As XElement In doc.Descendants("Nombre")
                    nombres.Add(elementoNombre.Value)
                Next
            Catch ex As Exception
                Console.WriteLine("ERROR al cargar nombres de profesores desde XML: " & ex.Message)
                MessageBox.Show("ERROR al cargar nombres de profesores desde XML: " & ex.Message, "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
        Return nombres.OrderBy(Function(n) n).ToList() ' Devolver ya ordenado alfabéticamente
    End Function

    ' Función para obtener la imagen de My.Resources dado su nombre (string)
    Public Shared Function GetImageResourceByName(ByVal resourceName As String) As Image
        If String.IsNullOrEmpty(resourceName) Then
            Return Nothing ' O un recurso de imagen por defecto (ej. My.Resources.NoImageAvailable)
        End If

        Select Case resourceName
            ' Alumnos (Científicos Jóvenes)
            Case "Dmitri_Mendeléyev" : Return My.Resources.Dmitri_Mendeléyev
            Case "Albert_Einstein" : Return My.Resources.Albert_Einstein
            Case "Isaac_Newton" : Return My.Resources.Isaac_Newton
            Case "Nikolas_Tesla" : Return My.Resources.Nikolas_Tesla
            Case "Charles_Darwin" : Return My.Resources.Charles_Darwin
            Case "Marie_Curie" : Return My.Resources.Marie_Curie
            Case "Alan_Turing" : Return My.Resources.Alan_Turing
            Case "Stephen_Hawking" : Return My.Resources.Stephen_Hawking
            Case "Richard_Feynman" : Return My.Resources.Richard_Feynman
            Case "Robert_Oppenheimer" : Return My.Resources.Robert_Oppenheimer
            Case "Carl_Sagan" : Return My.Resources.Carl_Sagan
            Case "Gregor_Mendel" : Return My.Resources.Gregor_Mendel
            Case "Werner_Heisenberg" : Return My.Resources.Werner_Heisenberg
            Case "Niels_Bohr" : Return My.Resources.Niels_Bohr
            Case "Enrico_Fermi" : Return My.Resources.Enrico_Fermi
            Case "Georg_Simon_Ohm" : Return My.Resources.Georg_Simon_Ohm
            Case "Benjamín_Franklin" : Return My.Resources.Benjamín_Franklin
            Case "Galileo_Galilei" : Return My.Resources.Galileo_Galilei

                ' Profesores (Científicos Adultos)
            Case "dmitri_mendeléyev2" : Return My.Resources.dmitri_mendeléyev2
            Case "Albert_Einstein2" : Return My.Resources.Albert_Einstein2
            Case "IsaacNewton2" : Return My.Resources.IsaacNewton2
            Case "Nikolas_Tesla2" : Return My.Resources.Nikolas_Tesla2
            Case "Charles_Darwin2" : Return My.Resources.Charles_Darwin2
            Case "Marie_Curie2" : Return My.Resources.Marie_Curie2
            Case "Alan_Turing2" : Return My.Resources.Alan_Turing2
            Case "Stephen_Hawking2" : Return My.Resources.Stephen_Hawking2
            Case "Richard_Feynman2" : Return My.Resources.Richard_Feynman2
            Case "Oppenheimer2" : Return My.Resources.Oppenheimer2
            Case "carl_sagan2" : Return My.Resources.carl_sagan2
            Case "gregor_mendel2" : Return My.Resources.gregor_mendel2
            Case "Werner_Heisenberg2" : Return My.Resources.Werner_Heisenberg2
            Case "Niels_Bohr2" : Return My.Resources.Niels_Bohr2
            Case "Enrico_Fermi2" : Return My.Resources.Enrico_Fermi2
            Case "Georg_Ohm2" : Return My.Resources.Georg_Ohm2

            Case Else
                Return Nothing
        End Select
    End Function
    ' NUEVO MÉTODO (Opcional): Guardar nombres (si quieres que se actualicen desde AddAlumno)
    ' Puedes crear un método para guardar los nombres si los agregas directamente a estos XML.
    ' Sin embargo, si la idea es que AddAlumno siga guardando los objetos Alumno/Profesor completos,
    ' y luego el listado de nombres se autogenere a partir de esos objetos, entonces no necesitarías este GuardarNombres.
    ' Por ahora, asumo que los XML de nombres son "manuales" o se generan una vez.

End Class

'    Propósito: Carga la lista de Alumno desde el archivo XML.

'Primero verifica si el archivo existe, si no, devuelve una lista vacía para evitar errores.

'Si existe, crea un XmlSerializer igual que en GuardarAlumnos.

'Usa un StreamReader para leer el contenido del archivo.

'serializer.Deserialize(reader) lee el XML y reconstruye la lista de Alumno.

'CType(..., List(Of Alumno)) convierte el resultado a una lista de Alumno.

'El archivo se cierra automáticamente gracias al Using.

