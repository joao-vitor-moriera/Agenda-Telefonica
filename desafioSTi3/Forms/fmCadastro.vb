Imports System.Data
Imports System.Data.SqlClient
Imports System.Xml
Imports Microsoft.Data
Imports System.Net.Mail
Public Class fmCadastro
    Dim conn As New SqlConnection("Data Source=.;Database=desafioSTi3;Integrated Security=True;Encrypt=False")
    Private _idCliente As Integer
    Private tbTelefones() As TextBox
    Private cbDescricoes() As ComboBox
    Public Sub New(idCliente As Integer)
        InitializeComponent()
        _idCliente = idCliente
    End Sub
    Private Function EmailValido(email As String) As Boolean
        Try
            Dim addr As New MailAddress(email)
            Return addr.Address = email
        Catch
            Return False
        End Try
    End Function
    Private Sub cadastrarCliente()
        Dim sqlCliente As String = "
        INSERT INTO Cliente (nome, email, dataNascimento)
        VALUES (@nome, @email, @dataNascimento);
        SELECT SCOPE_IDENTITY();
    "

        Using cmd As New SqlCommand(sqlCliente, conn)
            cmd.Parameters.AddWithValue("@nome", tbNome.Text)
            cmd.Parameters.AddWithValue("@email", tbEmail.Text)

            If dtNascimento.CustomFormat = " " Then
                cmd.Parameters.AddWithValue("@dataNascimento", DBNull.Value)
            Else
                cmd.Parameters.AddWithValue("@dataNascimento", dtNascimento.Value)
            End If

            conn.Open()
            _idCliente = Convert.ToInt32(cmd.ExecuteScalar())
            conn.Close()
        End Using

        SalvarTelefones()
    End Sub

    Private Sub editarCliente()
        Dim sql As String = "UPDATE Cliente
        SET 
        nome = @nome,
        email = @email,
        dataNascimento = @dataNascimento,
        dataAlteracao = GETDATE()
            WHERE idCliente = @idCliente;"
        Using cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@idCliente", _idCliente)
            cmd.Parameters.AddWithValue("@nome", tbNome.Text)
            cmd.Parameters.AddWithValue("@email", tbEmail.Text)
            If dtNascimento.CustomFormat = " " Then
                cmd.Parameters.AddWithValue("@dataNascimento", DBNull.Value)
            Else
                cmd.Parameters.AddWithValue("@dataNascimento", dtNascimento.Value)
            End If

            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
        End Using
        editarTelefones()
    End Sub

    Private Sub editarTelefones()
        Using cmdDel As New SqlCommand("
        DELETE FROM ClienteTelefone 
        WHERE cliente_idCliente = @idCliente", conn)

            cmdDel.Parameters.AddWithValue("@idCliente", _idCliente)
            conn.Open()
            cmdDel.ExecuteNonQuery()
            conn.Close()
        End Using
        SalvarTelefones()
    End Sub
    Private Sub SalvarTelefones()
        tbTelefones = New TextBox() {tbTelefone1, tbTelefone2, tbTelefone3, tbTelefone4}
        cbDescricoes = New ComboBox() {cbDescricao1, cbDescricao2, cbDescricao3, cbDescricao4}

        Dim sql As String = "
        INSERT INTO ClienteTelefone (Cliente_idCliente, Descricao, Numero)
        VALUES (@Cliente_idCliente, @Descricao, @Numero);"
        For i As Integer = 0 To tbTelefones.Length - 1
            If Not String.IsNullOrWhiteSpace(tbTelefones(i).Text) Then
                Using cmd As New SqlCommand(Sql, conn)
                    cmd.Parameters.AddWithValue("@Cliente_idCliente", _idCliente)
                    cmd.Parameters.AddWithValue("@Descricao", cbDescricoes(i).Text)
                    cmd.Parameters.AddWithValue("@Numero", tbTelefones(i).Text)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                    conn.Close()
                End Using
            End If
        Next
        If _idCliente > 0 Then
            MessageBox.Show("Usuário atualizado com sucesso!")
        Else
            MessageBox.Show("Cadastro salvo com sucesso!")
        End If



        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub
    Private Sub CarregarCadastroCliente()


        Dim query As String = "SELECT c.nome,c.email,c.dataNascimento,ct.idClienteTelefone, ISNULL(NULLIF(ct.descricao, ''), 'CELULAR') AS descricao,ct.numero FROM Cliente c left join ClienteTelefone ct on( c.idCliente = ct.cliente_idCliente) where c.idCliente = @idCliente"


        Using cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@idCliente", _idCliente)
            Try
                Dim adapter As New SqlDataAdapter(cmd)
                Dim table As New DataTable()
                adapter.Fill(table)
                If table.Rows.Count > 0 Then
                    tbNome.Text = table.Rows(0)("nome").ToString()
                    tbEmail.Text = table.Rows(0)("email").ToString()

                    If Not IsDBNull(table.Rows(0)("dataNascimento")) Then
                        dtNascimento.Value = Convert.ToDateTime(table.Rows(0)("dataNascimento"))
                    End If
                End If
                For i As Integer = 0 To Math.Min(3, table.Rows.Count - 1)
                    Dim descricao As String = table.Rows(i)("descricao").ToString()
                    Dim numero As String = table.Rows(i)("numero").ToString()

                    Select Case i
                        Case 0
                            cbDescricao1.Text = descricao
                            tbTelefone1.Text = numero
                        Case 1
                            cbDescricao2.Text = descricao
                            tbTelefone2.Text = numero
                        Case 2
                            cbDescricao3.Text = descricao
                            tbTelefone3.Text = numero
                        Case 3
                            cbDescricao4.Text = descricao
                            tbTelefone4.Text = numero
                    End Select
                Next

            Catch ex As Exception
                MessageBox.Show("Erro ao carregar dados: " & ex.Message)
            End Try


        End Using

    End Sub

    Private Sub fmCadastro_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtNascimento.Format = DateTimePickerFormat.Custom
        dtNascimento.CustomFormat = " "

        If _idCliente > 0 Then
            btnSalvar.Text = "Atualizar"
            CarregarCadastroCliente()
        End If
    End Sub
    Private Sub dtNascimento_ValueChanged(sender As Object, e As EventArgs) _
    Handles dtNascimento.ValueChanged

        dtNascimento.CustomFormat = "dd/MM/yyyy"
    End Sub
    Private Sub btnSalvar_Click(sender As Object, e As EventArgs) Handles btnSalvar.Click

        If String.IsNullOrWhiteSpace(tbNome.Text) Then
            MessageBox.Show("O campo Nome é obrigatório.")
            tbNome.Focus()
            Exit Sub
        ElseIf String.IsNullOrWhiteSpace(tbEmail.Text) Then
            MessageBox.Show("O campo Email é obrigatório.")
            tbNome.Focus()
            Exit Sub
        ElseIf Not EmailValido(tbEmail.Text) Then
            MessageBox.Show("Email inválido.")
            tbEmail.Focus()
            Exit Sub
        End If
        If _idCliente = 0 Then
            cadastrarCliente()
        Else
            editarCliente()
        End If
    End Sub

    Private Sub btCancelar_Click(sender As Object, e As EventArgs) Handles btCancelar.Click
        Me.Close()
    End Sub
End Class