Imports System.Xml.Serialization
Imports System.Drawing
'El atributo <Serializable()> es usado para la serialización binaria; para XML suele usarse <XmlRoot()> y otros atributos específicos.

'El namespace System.Xml.Serialization es necesario cuando usas el XmlSerializer, pero no para el atributo Serializable.

<Serializable()>
Public Class Profesor
    Public Property ID As Integer ' <--- AÑADIR ESTA LÍNEA para el ID
    Public Property Nombre As String
    Public Property Ocupacion As String
    Public Property ConocidoPor As String
    Public Property DatoCurioso As List(Of String)
    Public Property ErrorVida As List(Of String)
    'Public Property ImagenPath As String
    Public Property RecursoImagenNombre As String
    Public Property CustomImagePath As String ' <--- NUEVA PROPIEDAD

    <XmlIgnore()>
    Public Property Foto As Image




    Public Sub New()
        DatoCurioso = New List(Of String)()
        ErrorVida = New List(Of String)()
    End Sub

    ' Constructor
    Public Sub New(ByVal id As Integer, ByVal nombre As String, ByVal conocidopor As String, ByVal ocupacion As String, ByVal datocurioso As List(Of String), ByVal EV As List(Of String), ByVal foto As Image, ByVal recursoImagenNombre As String, ByVal customImagePath As String)
        Me.ID = id
        Me.Nombre = nombre
        Me.ConocidoPor = conocidopor
        Me.Ocupacion = ocupacion
        Me.DatoCurioso = datocurioso
        Me.ErrorVida = EV
        Me.Foto = foto
        Me.RecursoImagenNombre = recursoImagenNombre
        Me.CustomImagePath = customImagePath ' <--- Asignar la ruta personalizada

        'Me.ImagenPath = rutaImagen
    End Sub

    ' Sobreescribir ToString para que el ListBox muestre el nombre por defecto
    Public Overrides Function ToString() As String
        Return Me.Nombre
    End Function
End Class
