Imports System.IO
Imports System.Text

Public Class Form3
    Private Sub btnCargar_Click(sender As Object, e As EventArgs) Handles btnCargar.Click
        Dim openFileDialog As New OpenFileDialog()
        openFileDialog.Filter = "CSV Files (*.csv)|*.csv"
        openFileDialog.Title = "Abrir archivo CSV"

        If openFileDialog.ShowDialog() = DialogResult.OK Then
            CargarCSV(DataGridView1, openFileDialog.FileName)
            MessageBox.Show("Datos cargados correctamente desde: " & openFileDialog.FileName)
        End If
    End Sub

    ' Función para cargar un CSV al DataGridView
    Private Sub CargarCSV(dgv As DataGridView, rutaArchivo As String)
        Try
            dgv.Columns.Clear()
            dgv.Rows.Clear()

            Dim lineas As String() = File.ReadAllLines(rutaArchivo, Encoding.UTF8)

            If lineas.Length > 0 Then
                ' --- Encabezados ---
                Dim encabezados As String() = lineas(0).Split(";"c)
                For Each encabezado In encabezados
                    dgv.Columns.Add(encabezado, encabezado)
                Next

                ' --- Filas ---
                For i As Integer = 1 To lineas.Length - 1
                    Dim celdas As String() = lineas(i).Split(";"c)
                    dgv.Rows.Add(celdas)
                Next
            End If

        Catch ex As Exception
            MessageBox.Show("Error al cargar el archivo: " & ex.Message)
        End Try
    End Sub

End Class