Imports System.Runtime.InteropServices

Public Class Form1
    <DllImport("user32.DLL", EntryPoint:="ReleaseCapture")>
    Private Shared Sub ReleaseCapture()
    End Sub
    <DllImport("user32.DLL", EntryPoint:="SendMessage")>
    Private Shared Sub SendMessage(ByVal hWnd As System.IntPtr, ByVal wMsg As Integer, ByVal wParam As Integer, ByVal lParam As Integer)
    End Sub


    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        ' Aseguramos que los archivos XML existan con los datos iniciales si no lo hacen
        If Not System.IO.File.Exists(GestorXML.rutaArchivo) Then ' Ahora puede acceder a GestorXML.rutaArchivo
            Dim datosInicialesAlumnos As New Datos() ' Esto inicializa Datos.Alumnos
            GestorXML.GuardarAlumnos(Datos.Alumnos)

            MessageBox.Show("Datos iniciales de Científicos Jóvenes guardados en alumnos.xml.", "Inicialización", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

        If Not System.IO.File.Exists(GestorXML.rutaArchivoP) Then ' Ahora puede acceder a GestorXML.rutaArchivoP
            Dim datosInicialesProfesores As New DatosProf() ' Esto inicializa DatosProf.Profesores
            GestorXML.Guardarprofesor(DatosProf.Profesores)
            ' Opcional: Mensaje de confirmación
            ' MessageBox.Show("Datos iniciales de Científicos Adultos guardados en Profesor.xml.", "Inicialización", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        ' Configurar el reproductor de Windows Media
        With Mi_Fondo
            .settings.autoStart = True ' Inicia la reproducción automáticamente
            .settings.playCount = 999999
            .stretchToFit = True ' Ajusta el video al tamaño del control

            .SendToBack()
        End With


    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Base_de_Datos.Show()

        Me.WindowState = FormWindowState.Minimized
    End Sub

    

    


    Private Sub BMinimizarInicio_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BMinimizarInicio.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub Form1_FormClosing(ByVal sender As Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing
        If Mi_Fondo.playState = WMPLib.WMPPlayState.wmppsPlaying Then
            Mi_Fondo.Ctlcontrols.stop()
        End If
    End Sub

    Private Sub Panel1_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Panel1.MouseMove
        'Aqui llamamos el evento para arrastar Formulario
        ReleaseCapture()
        SendMessage(Me.Handle, &H112&, &HF012&, 0)
    End Sub

    
    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim respuesta As Integer

        respuesta = MsgBox("Esto cerrara mi libreria" & Chr(10) & Chr(10) & "Desea cerrar la aplicacion?", _
                                        vbYesNo + vbQuestion, "Cerrar aplicacion")
        If respuesta = 6 Then
            ' Detener el video antes de salir para liberar recursos
            If Mi_Fondo.playState = WMPLib.WMPPlayState.wmppsPlaying Then
                Mi_Fondo.Ctlcontrols.stop()
            End If
            Application.Exit()
        End If
    End Sub

    Private Sub CerrarInicio_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CerrarInicio.Click
        Dim respuesta As Integer

        respuesta = MsgBox("Esto cerrara mi libreria" & Chr(10) & Chr(10) & "Desea cerrar la aplicacion?", _
                                        vbYesNo + vbQuestion, "Cerrar aplicacion")
        If respuesta = 6 Then
            ' Detener el video antes de salir para liberar recursos
            If Mi_Fondo.playState = WMPLib.WMPPlayState.wmppsPlaying Then
                Mi_Fondo.Ctlcontrols.stop()
            End If
            Application.Exit()
        End If
    End Sub

    Private Sub Label2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label2.Click

    End Sub

   
End Class
