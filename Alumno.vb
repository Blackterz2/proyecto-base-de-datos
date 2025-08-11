Imports System.Xml.Serialization
Imports System.Drawing

'El atributo <Serializable()> es usado para la serialización binaria; para XML suele usarse <XmlRoot()> y otros atributos específicos.

'El namespace System.Xml.Serialization es necesario cuando usas el XmlSerializer, pero no para el atributo Serializable.

<Serializable()>
Public Class Alumno
    Public Property ID As Integer ' 
    Public Property Nombre As String

    Public Property Nacionalidad As String

    Public Property Universidad As String
    Public Property MateriasAprobadas As List(Of String)
    Public Property MateriasNulas As List(Of String)
    'Public Property ImagenPath As String
    Public Property RecursoImagenNombre As String
    Public Property CustomImagePath As String ' <--- NUEVA PROPIEDAD para rutas de archivo subidas


    <XmlIgnore()>
    Public Property Foto As Image


    ' Constructor vacío requerido para la serialización XML
    Public Sub New()
        MateriasAprobadas = New List(Of String)()
        MateriasNulas = New List(Of String)()
    End Sub




    ' Constructor
    Public Sub New(ByVal id As Integer, ByVal nombre As String, ByVal nacionalidad As String, ByVal universidad As String, ByVal materiasAprobadas As List(Of String), ByVal materiasnulas As List(Of String), ByVal imagen As Image, ByVal recursoImagenNombre As String, ByVal customImagePath As String)

        Me.ID = id ' <--- Asignar el ID
        Me.Nombre = nombre

        Me.Nacionalidad = nacionalidad
        Me.Universidad = universidad

        Me.MateriasAprobadas = materiasAprobadas
        Me.MateriasNulas = materiasnulas
        Me.Foto = imagen
        'Me.ImagenPath = rutaImagen
        Me.RecursoImagenNombre = recursoImagenNombre
        Me.CustomImagePath = customImagePath ' <--- Asignar la ruta personalizada

    End Sub

    ' Sobreescribir ToString para que el ListBox muestre el nombre por defecto
    Public Overrides Function ToString() As String
        Return Me.Nombre
    End Function

End Class
