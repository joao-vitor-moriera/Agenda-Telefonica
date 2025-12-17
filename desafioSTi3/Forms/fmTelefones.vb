Imports System.Data
Imports System.Data.SqlClient
Imports System.Xml
Public Class fmTelefones

    Dim conn As New SqlConnection("Data Source=.;Database=desafioSTi3;Integrated Security=True;Encrypt=False")
    Private _idCliente As Integer

    Public Sub New(idCliente As Integer)
        InitializeComponent()
        _idCliente = idCliente
    End Sub

    Private Sub CarregarTelefonesCliente()
        Dim query As String = "SELECT idClienteTelefone, cliente_idCliente as idCliente, descricao, numero FROM ClienteTelefone where cliente_idCliente = @idCliente"

        Using cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@idCliente", _idCliente)
            Try
                Dim adapter As New SqlDataAdapter(cmd)
                Dim table As New DataTable()
                adapter.Fill(table)
                dgvTelefones.DataSource = table
            Catch ex As Exception
                MessageBox.Show("Erro ao carregar dados: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub fmTelefones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvTelefones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        CarregarTelefonesCliente()
    End Sub
End Class