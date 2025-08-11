<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormListado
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
        Me.lblAlumnos = New System.Windows.Forms.Label()
        Me.lblProfesores = New System.Windows.Forms.Label()
        Me.lstAlumnos = New System.Windows.Forms.ListBox()
        Me.lstProfesores = New System.Windows.Forms.ListBox()
        Me.btnVolver = New System.Windows.Forms.Button()
        Me.lblCantidadAlumnos = New System.Windows.Forms.Label()
        Me.lblCantidadProfesores = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblAlumnos
        '
        Me.lblAlumnos.AutoSize = True
        Me.lblAlumnos.BackColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(93, Byte), Integer))
        Me.lblAlumnos.Font = New System.Drawing.Font("Bradley Hand ITC", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblAlumnos.Location = New System.Drawing.Point(48, 52)
        Me.lblAlumnos.Name = "lblAlumnos"
        Me.lblAlumnos.Size = New System.Drawing.Size(165, 20)
        Me.lblAlumnos.TabIndex = 0
        Me.lblAlumnos.Text = "Listado de Alumnos"
        '
        'lblProfesores
        '
        Me.lblProfesores.AutoSize = True
        Me.lblProfesores.BackColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(93, Byte), Integer))
        Me.lblProfesores.Font = New System.Drawing.Font("Bradley Hand ITC", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblProfesores.Location = New System.Drawing.Point(481, 52)
        Me.lblProfesores.Name = "lblProfesores"
        Me.lblProfesores.Size = New System.Drawing.Size(180, 20)
        Me.lblProfesores.TabIndex = 1
        Me.lblProfesores.Text = "Listado de Científicos"
        '
        'lstAlumnos
        '
        Me.lstAlumnos.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lstAlumnos.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lstAlumnos.Font = New System.Drawing.Font("Bradley Hand ITC", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstAlumnos.FormattingEnabled = True
        Me.lstAlumnos.ItemHeight = 20
        Me.lstAlumnos.Location = New System.Drawing.Point(38, 81)
        Me.lstAlumnos.Name = "lstAlumnos"
        Me.lstAlumnos.Size = New System.Drawing.Size(306, 100)
        Me.lstAlumnos.TabIndex = 2
        '
        'lstProfesores
        '
        Me.lstProfesores.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lstProfesores.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lstProfesores.Font = New System.Drawing.Font("Bradley Hand ITC", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstProfesores.FormattingEnabled = True
        Me.lstProfesores.ItemHeight = 20
        Me.lstProfesores.Location = New System.Drawing.Point(467, 81)
        Me.lstProfesores.Name = "lstProfesores"
        Me.lstProfesores.Size = New System.Drawing.Size(306, 100)
        Me.lstProfesores.TabIndex = 3
        '
        'btnVolver
        '
        Me.btnVolver.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(71, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.btnVolver.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnVolver.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnVolver.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVolver.Font = New System.Drawing.Font("Bradley Hand ITC", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnVolver.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnVolver.Location = New System.Drawing.Point(-1, 450)
        Me.btnVolver.Name = "btnVolver"
        Me.btnVolver.Size = New System.Drawing.Size(96, 46)
        Me.btnVolver.TabIndex = 9
        Me.btnVolver.Text = "Salir"
        Me.btnVolver.UseVisualStyleBackColor = False
        '
        'lblCantidadAlumnos
        '
        Me.lblCantidadAlumnos.AutoSize = True
        Me.lblCantidadAlumnos.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblCantidadAlumnos.Font = New System.Drawing.Font("Bradley Hand ITC", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCantidadAlumnos.Location = New System.Drawing.Point(35, 195)
        Me.lblCantidadAlumnos.Name = "lblCantidadAlumnos"
        Me.lblCantidadAlumnos.Size = New System.Drawing.Size(59, 20)
        Me.lblCantidadAlumnos.TabIndex = 10
        Me.lblCantidadAlumnos.Text = "Label1"
        '
        'lblCantidadProfesores
        '
        Me.lblCantidadProfesores.AutoSize = True
        Me.lblCantidadProfesores.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblCantidadProfesores.Font = New System.Drawing.Font("Bradley Hand ITC", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCantidadProfesores.Location = New System.Drawing.Point(464, 195)
        Me.lblCantidadProfesores.Name = "lblCantidadProfesores"
        Me.lblCantidadProfesores.Size = New System.Drawing.Size(59, 20)
        Me.lblCantidadProfesores.TabIndex = 11
        Me.lblCantidadProfesores.Text = "Label1"
        '
        'FormListado
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.Juego.My.Resources.Resources.pizarra2
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(920, 495)
        Me.Controls.Add(Me.lblCantidadProfesores)
        Me.Controls.Add(Me.lblCantidadAlumnos)
        Me.Controls.Add(Me.btnVolver)
        Me.Controls.Add(Me.lstProfesores)
        Me.Controls.Add(Me.lstAlumnos)
        Me.Controls.Add(Me.lblProfesores)
        Me.Controls.Add(Me.lblAlumnos)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormListado"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormListado"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblAlumnos As System.Windows.Forms.Label
    Friend WithEvents lblProfesores As System.Windows.Forms.Label
    Friend WithEvents lstAlumnos As System.Windows.Forms.ListBox
    Friend WithEvents lstProfesores As System.Windows.Forms.ListBox
    Friend WithEvents btnVolver As System.Windows.Forms.Button
    Friend WithEvents lblCantidadAlumnos As System.Windows.Forms.Label
    Friend WithEvents lblCantidadProfesores As System.Windows.Forms.Label
End Class
