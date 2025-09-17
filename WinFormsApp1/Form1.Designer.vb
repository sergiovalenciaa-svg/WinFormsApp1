<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        MenuStrip1 = New MenuStrip()
        RegistroDeEstudiantesToolStripMenuItem = New ToolStripMenuItem()
        VisualizacionDeDatosToolStripMenuItem = New ToolStripMenuItem()
        EnvioDeCorreosToolStripMenuItem = New ToolStripMenuItem()
        RecepcionDeCorreosToolStripMenuItem = New ToolStripMenuItem()
        AyudaToolStripMenuItem = New ToolStripMenuItem()
        ToolStripMenuItem1 = New ToolStripMenuItem()
        ToolStripMenuItem2 = New ToolStripMenuItem()
        ToolStripMenuItem3 = New ToolStripMenuItem()
        ToolStripMenuItem4 = New ToolStripMenuItem()
        ImageList1 = New ImageList(components)
        PictureBox1 = New PictureBox()
        MenuStrip1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {RegistroDeEstudiantesToolStripMenuItem, VisualizacionDeDatosToolStripMenuItem, EnvioDeCorreosToolStripMenuItem, RecepcionDeCorreosToolStripMenuItem, AyudaToolStripMenuItem, ToolStripMenuItem1, ToolStripMenuItem2, ToolStripMenuItem3, ToolStripMenuItem4})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(891, 28)
        MenuStrip1.TabIndex = 0
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' RegistroDeEstudiantesToolStripMenuItem
        ' 
        RegistroDeEstudiantesToolStripMenuItem.Image = CType(resources.GetObject("RegistroDeEstudiantesToolStripMenuItem.Image"), Image)
        RegistroDeEstudiantesToolStripMenuItem.Name = "RegistroDeEstudiantesToolStripMenuItem"
        RegistroDeEstudiantesToolStripMenuItem.Size = New Size(202, 24)
        RegistroDeEstudiantesToolStripMenuItem.Text = "Registro de estudiantes|"
        ' 
        ' VisualizacionDeDatosToolStripMenuItem
        ' 
        VisualizacionDeDatosToolStripMenuItem.Image = CType(resources.GetObject("VisualizacionDeDatosToolStripMenuItem.Image"), Image)
        VisualizacionDeDatosToolStripMenuItem.Name = "VisualizacionDeDatosToolStripMenuItem"
        VisualizacionDeDatosToolStripMenuItem.Size = New Size(195, 24)
        VisualizacionDeDatosToolStripMenuItem.Text = "Visualizacion de datos|"
        ' 
        ' EnvioDeCorreosToolStripMenuItem
        ' 
        EnvioDeCorreosToolStripMenuItem.Image = CType(resources.GetObject("EnvioDeCorreosToolStripMenuItem.Image"), Image)
        EnvioDeCorreosToolStripMenuItem.Name = "EnvioDeCorreosToolStripMenuItem"
        EnvioDeCorreosToolStripMenuItem.Size = New Size(157, 24)
        EnvioDeCorreosToolStripMenuItem.Text = "Envio de correos|"
        ' 
        ' RecepcionDeCorreosToolStripMenuItem
        ' 
        RecepcionDeCorreosToolStripMenuItem.Image = CType(resources.GetObject("RecepcionDeCorreosToolStripMenuItem.Image"), Image)
        RecepcionDeCorreosToolStripMenuItem.Name = "RecepcionDeCorreosToolStripMenuItem"
        RecepcionDeCorreosToolStripMenuItem.Size = New Size(190, 24)
        RecepcionDeCorreosToolStripMenuItem.Text = "Recepcion de correos|"
        ' 
        ' AyudaToolStripMenuItem
        ' 
        AyudaToolStripMenuItem.Image = CType(resources.GetObject("AyudaToolStripMenuItem.Image"), Image)
        AyudaToolStripMenuItem.Name = "AyudaToolStripMenuItem"
        AyudaToolStripMenuItem.Size = New Size(89, 24)
        AyudaToolStripMenuItem.Text = "Ayuda|"
        ' 
        ' ToolStripMenuItem1
        ' 
        ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        ToolStripMenuItem1.Size = New Size(14, 24)
        ' 
        ' ToolStripMenuItem2
        ' 
        ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        ToolStripMenuItem2.Size = New Size(14, 24)
        ' 
        ' ToolStripMenuItem3
        ' 
        ToolStripMenuItem3.Name = "ToolStripMenuItem3"
        ToolStripMenuItem3.Size = New Size(14, 24)
        ' 
        ' ToolStripMenuItem4
        ' 
        ToolStripMenuItem4.Name = "ToolStripMenuItem4"
        ToolStripMenuItem4.Size = New Size(14, 24)
        ' 
        ' ImageList1
        ' 
        ImageList1.ColorDepth = ColorDepth.Depth32Bit
        ImageList1.ImageSize = New Size(16, 16)
        ImageList1.TransparentColor = Color.Transparent
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.Transparent
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(272, 102)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(332, 231)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(891, 450)
        Controls.Add(PictureBox1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form1"
        Text = "Form1"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents RegistroDeEstudiantesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualizacionDeDatosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EnvioDeCorreosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RecepcionDeCorreosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AyudaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem2 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem3 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem4 As ToolStripMenuItem
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents PictureBox1 As PictureBox

End Class
