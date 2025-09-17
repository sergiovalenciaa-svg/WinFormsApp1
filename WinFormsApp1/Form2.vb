Imports System.IO
Imports System.Text

Public Class Form2
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    ' Evento del botón Guardar
    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        ' Mostrar cuadro de diálogo para elegir dónde guardar el archivo
        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "CSV Files (*.csv)|*.csv"
        saveFileDialog.Title = "Guardar datos como CSV"
        saveFileDialog.FileName = "datos.csv"

        If saveFileDialog.ShowDialog() = DialogResult.OK Then
            GuardarCSV(DataGridView1, saveFileDialog.FileName)
            MessageBox.Show("Datos guardados correctamente en: " & saveFileDialog.FileName)
        End If
    End Sub

    ' Función para guardar el DataGridView en CSV
    Private Sub GuardarCSV(dgv As DataGridView, rutaArchivo As String)
        Try
            Using writer As New StreamWriter(rutaArchivo, False, Encoding.UTF8)
                ' --- Encabezados ---
                Dim encabezados As New List(Of String)
                For Each columna As DataGridViewColumn In dgv.Columns
                    encabezados.Add(columna.HeaderText)
                Next
                writer.WriteLine(String.Join(";", encabezados))

                ' --- Filas ---
                For Each fila As DataGridViewRow In dgv.Rows
                    If Not fila.IsNewRow Then
                        Dim celdas As New List(Of String)
                        For Each celda As DataGridViewCell In fila.Cells
                            If celda.Value IsNot Nothing Then
                                celdas.Add(celda.Value.ToString())
                            Else
                                celdas.Add("")
                            End If
                        Next
                        writer.WriteLine(String.Join(";", celdas))
                    End If
                Next
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al guardar el archivo: " & ex.Message)
        End Try
    End Sub

End Class
