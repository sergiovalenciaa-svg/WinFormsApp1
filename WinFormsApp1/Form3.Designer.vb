<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form3))
        DataGridView1 = New DataGridView()
        Nombre = New DataGridViewTextBoxColumn()
        Apellido = New DataGridViewTextBoxColumn()
        Edad = New DataGridViewTextBoxColumn()
        Artes = New DataGridViewCheckBoxColumn()
        Deportes = New DataGridViewCheckBoxColumn()
        Musica = New DataGridViewCheckBoxColumn()
        btnCargar = New Button()
        Label2 = New Label()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Nombre, Apellido, Edad, Artes, Deportes, Musica})
        DataGridView1.Location = New Point(42, 166)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(716, 81)
        DataGridView1.TabIndex = 11
        ' 
        ' Nombre
        ' 
        Nombre.HeaderText = "Nombre"
        Nombre.MinimumWidth = 6
        Nombre.Name = "Nombre"
        Nombre.Width = 125
        ' 
        ' Apellido
        ' 
        Apellido.HeaderText = "Apellido"
        Apellido.MinimumWidth = 6
        Apellido.Name = "Apellido"
        Apellido.Width = 125
        ' 
        ' Edad
        ' 
        Edad.HeaderText = "Edad"
        Edad.MinimumWidth = 6
        Edad.Name = "Edad"
        Edad.Width = 125
        ' 
        ' Artes
        ' 
        Artes.HeaderText = "Artes"
        Artes.MinimumWidth = 6
        Artes.Name = "Artes"
        Artes.Width = 125
        ' 
        ' Deportes
        ' 
        Deportes.HeaderText = "Deportes"
        Deportes.MinimumWidth = 6
        Deportes.Name = "Deportes"
        Deportes.Width = 125
        ' 
        ' Musica
        ' 
        Musica.HeaderText = "Musica"
        Musica.MinimumWidth = 6
        Musica.Name = "Musica"
        Musica.Width = 125
        ' 
        ' btnCargar
        ' 
        btnCargar.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCargar.Location = New Point(306, 340)
        btnCargar.Name = "btnCargar"
        btnCargar.Size = New Size(191, 58)
        btnCargar.TabIndex = 10
        btnCargar.Text = "Cargar"
        btnCargar.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(240, 52)
        Label2.Name = "Label2"
        Label2.Size = New Size(330, 41)
        Label2.TabIndex = 9
        Label2.Text = "Visualizacion de datos"
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(DataGridView1)
        Controls.Add(btnCargar)
        Controls.Add(Label2)
        Name = "Form3"
        Text = "Form3"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Nombre As DataGridViewTextBoxColumn
    Friend WithEvents Apellido As DataGridViewTextBoxColumn
    Friend WithEvents Edad As DataGridViewTextBoxColumn
    Friend WithEvents Artes As DataGridViewCheckBoxColumn
    Friend WithEvents Deportes As DataGridViewCheckBoxColumn
    Friend WithEvents Musica As DataGridViewCheckBoxColumn
    Friend WithEvents btnCargar As Button
    Friend WithEvents Label2 As Label
End Class
