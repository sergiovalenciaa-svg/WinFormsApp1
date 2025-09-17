Imports Microsoft.VisualBasic.ApplicationServices

Public Class Form1
    Private Sub AyudaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AyudaToolStripMenuItem.Click

    End Sub

    Private Sub MenuStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles MenuStrip1.ItemClicked

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub RegistroDeEstudiantesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegistroDeEstudiantesToolStripMenuItem.Click
        Form2.Show()
    End Sub

    Private Sub VisualizacionDeDatosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VisualizacionDeDatosToolStripMenuItem.Click
        Form3.Show()
    End Sub
End Class
