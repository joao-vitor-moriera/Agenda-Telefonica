Imports System.Data
Imports System.Data.SqlClient
Imports System.Runtime.Intrinsics
Imports System.Xml

Public Class Form1
    Dim idCliente As Integer = 0
    Dim conn As New SqlConnection("Data Source=.;Database=desafioSTi3;Integrated Security=True;Encrypt=False")

    Private Sub CarregarClientes()
        Dim query As String = "SELECT idCliente, nome, email, dataNascimento, dataCadastro, dataAlteracao FROM Cliente"

        Using cmd As New SqlCommand(query, conn)
            Try
                Dim adapter As New SqlDataAdapter(cmd)
                Dim table As New DataTable()
                adapter.Fill(table)
                dgvClientes.DataSource = table
            Catch ex As Exception
                MessageBox.Show("Erro ao carregar dados: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        CarregarClientes()
    End Sub

    Private Sub dgvClientes_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvClientes.CellDoubleClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvClientes.Rows(e.RowIndex)

            Dim fmTelefones As New fmTelefones(idCliente)
            fmTelefones.ShowDialog()
        End If

    End Sub

    Private Sub dgvClientes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvClientes.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvClientes.Rows(e.RowIndex)
            idCliente = Convert.ToInt32(row.Cells("idCliente").Value)



        End If

    End Sub

    Private Sub btnCadastrar_Click(sender As Object, e As EventArgs) Handles btnCadastrar.Click
        Dim fmCadastro As New fmCadastro(0)
        If fmCadastro.ShowDialog() = DialogResult.OK Then
            CarregarClientes()
        End If

    End Sub

    Private Sub btnEditar_Click(sender As Object, e As EventArgs) Handles btnEditar.Click
        If idCliente = 0 Then
            MessageBox.Show("Selecione um cliente.")
            Return
        End If
        Dim fmCadastro As New fmCadastro(idCliente)
        If fmCadastro.ShowDialog() = DialogResult.OK Then
            CarregarClientes()
        End If

    End Sub

    Private Sub btnExcluir_Click(sender As Object, e As EventArgs) Handles btnExcluir.Click
        If idCliente = 0 Then
            MessageBox.Show("Selecione um cliente.")
            Return
        End If
        Dim resp As DialogResult = MessageBox.Show("Deseja realmente excluir este registro?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If resp = DialogResult.Yes Then
            ExcluirCliente()
            CarregarClientes()
            MessageBox.Show("Cliente excluído com sucesso.")
        End If

    End Sub

    Private Sub ExcluirCliente()
        Using cmdDel As New SqlCommand("
        DELETE FROM Cliente 
        WHERE idCliente = @idCliente", conn)

            cmdDel.Parameters.AddWithValue("@idCliente", idCliente)
            conn.Open()
            cmdDel.ExecuteNonQuery()
            conn.Close()
        End Using
    End Sub
End Class
