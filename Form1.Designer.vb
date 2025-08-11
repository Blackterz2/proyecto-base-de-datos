<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.BMinimizarInicio = New System.Windows.Forms.Button()
        Me.CerrarInicio = New System.Windows.Forms.Button()
        Me.Mi_Fondo = New AxWMPLib.AxWindowsMediaPlayer()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.Mi_Fondo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Black
        Me.Panel1.Controls.Add(Me.BMinimizarInicio)
        Me.Panel1.Controls.Add(Me.CerrarInicio)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1280, 40)
        Me.Panel1.TabIndex = 3
        '
        'BMinimizarInicio
        '
        Me.BMinimizarInicio.FlatAppearance.BorderSize = 0
        Me.BMinimizarInicio.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver
        Me.BMinimizarInicio.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.ActiveCaption
        Me.BMinimizarInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BMinimizarInicio.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.BMinimizarInicio.Image = Global.Juego.My.Resources.Resources.Icono_Minimizar
        Me.BMinimizarInicio.Location = New System.Drawing.Point(1203, 0)
        Me.BMinimizarInicio.Name = "BMinimizarInicio"
        Me.BMinimizarInicio.Size = New System.Drawing.Size(40, 40)
        Me.BMinimizarInicio.TabIndex = 5
        Me.BMinimizarInicio.UseVisualStyleBackColor = True
        '
        'CerrarInicio
        '
        Me.CerrarInicio.BackColor = System.Drawing.Color.Transparent
        Me.CerrarInicio.FlatAppearance.BorderSize = 0
        Me.CerrarInicio.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver
        Me.CerrarInicio.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red
        Me.CerrarInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CerrarInicio.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.CerrarInicio.Image = Global.Juego.My.Resources.Resources.Icono_cerrar_FN
        Me.CerrarInicio.Location = New System.Drawing.Point(1240, 0)
        Me.CerrarInicio.Name = "CerrarInicio"
        Me.CerrarInicio.Size = New System.Drawing.Size(40, 40)
        Me.CerrarInicio.TabIndex = 4
        Me.CerrarInicio.UseVisualStyleBackColor = False
        '
        'Mi_Fondo
        '
        Me.Mi_Fondo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Mi_Fondo.Enabled = True
        Me.Mi_Fondo.Location = New System.Drawing.Point(0, 0)
        Me.Mi_Fondo.Name = "Mi_Fondo"
        Me.Mi_Fondo.OcxState = CType(resources.GetObject("Mi_Fondo.OcxState"), System.Windows.Forms.AxHost.State)
        Me.Mi_Fondo.Size = New System.Drawing.Size(1280, 720)
        Me.Mi_Fondo.TabIndex = 6
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(184, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label2.Font = New System.Drawing.Font("Bradley Hand ITC", 48.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(67, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(306, 135)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(648, 81)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Destello de Genialidad"
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.BackgroundImage = Global.Juego.My.Resources.Resources.xx
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.Button4.FlatAppearance.BorderSize = 0
        Me.Button4.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.Black
        Me.Button4.Location = New System.Drawing.Point(12, 641)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(77, 67)
        Me.Button4.TabIndex = 2
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.White
        Me.Button3.BackgroundImage = Global.Juego.My.Resources.Resources.login_83dp_3E7CB1
        Me.Button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button3.FlatAppearance.BorderSize = 0
        Me.Button3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(184, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.Black
        Me.Button3.Location = New System.Drawing.Point(1191, 641)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(77, 67)
        Me.Button3.TabIndex = 1
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(67, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1280, 720)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Mi_Fondo)
        Me.DoubleBuffered = True
        Me.ForeColor = System.Drawing.Color.DarkCyan
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Panel1.ResumeLayout(False)
        CType(Me.Mi_Fondo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents entrar As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents BtnCerrar As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents PanelCabecera As System.Windows.Forms.Panel
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents CerrarInicio As System.Windows.Forms.Button
    Friend WithEvents BMinimizarInicio As System.Windows.Forms.Button
    Friend WithEvents Mi_Fondo As AxWMPLib.AxWindowsMediaPlayer
    Friend WithEvents Label2 As System.Windows.Forms.Label

End Class
