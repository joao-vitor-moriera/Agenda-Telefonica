<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fmCadastro
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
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

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        tbTelefone1 = New TextBox()
        tbEmail = New TextBox()
        dtNascimento = New DateTimePicker()
        SqlCommand1 = New SqlCommand()
        Telefone3 = New Label()
        Telefone2 = New Label()
        Telefone1 = New Label()
        desTelefone1 = New Label()
        tbNome = New TextBox()
        tbTelefone2 = New TextBox()
        tbTelefone3 = New TextBox()
        OpenFileDialog1 = New OpenFileDialog()
        cbDescricao1 = New ComboBox()
        desTelefone2 = New Label()
        desTelefone3 = New Label()
        cbDescricao2 = New ComboBox()
        cbDescricao3 = New ComboBox()
        Telefone4 = New Label()
        tbTelefone4 = New TextBox()
        cbDescricao4 = New ComboBox()
        desTelefone4 = New Label()
        btnSalvar = New Button()
        btCancelar = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(40, 15)
        Label1.TabIndex = 0
        Label1.Text = "Nome"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(238, 9)
        Label2.Name = "Label2"
        Label2.Size = New Size(36, 15)
        Label2.TabIndex = 1
        Label2.Text = "email"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(464, 9)
        Label3.Name = "Label3"
        Label3.Size = New Size(114, 15)
        Label3.TabIndex = 2
        Label3.Text = "Data de Nascimento"
        ' 
        ' tbTelefone1
        ' 
        tbTelefone1.Location = New Point(12, 85)
        tbTelefone1.MaxLength = 20
        tbTelefone1.Name = "tbTelefone1"
        tbTelefone1.Size = New Size(167, 23)
        tbTelefone1.TabIndex = 6
        ' 
        ' tbEmail
        ' 
        tbEmail.Location = New Point(238, 27)
        tbEmail.MaxLength = 80
        tbEmail.Name = "tbEmail"
        tbEmail.Size = New Size(220, 23)
        tbEmail.TabIndex = 7
        ' 
        ' dtNascimento
        ' 
        dtNascimento.Format = DateTimePickerFormat.Custom
        dtNascimento.Location = New Point(464, 27)
        dtNascimento.Name = "dtNascimento"
        dtNascimento.Size = New Size(114, 23)
        dtNascimento.TabIndex = 9
        dtNascimento.Value = New Date(2025, 12, 17, 17, 16, 0, 0)
        ' 
        ' SqlCommand1
        ' 
        SqlCommand1.CommandTimeout = 30
        SqlCommand1.EnableOptimizedParameterBinding = False
        ' 
        ' Telefone3
        ' 
        Telefone3.AutoSize = True
        Telefone3.Location = New Point(12, 185)
        Telefone3.Name = "Telefone3"
        Telefone3.Size = New Size(61, 15)
        Telefone3.TabIndex = 11
        Telefone3.Text = "Telefone 3"
        ' 
        ' Telefone2
        ' 
        Telefone2.AutoSize = True
        Telefone2.Location = New Point(12, 126)
        Telefone2.Name = "Telefone2"
        Telefone2.Size = New Size(61, 15)
        Telefone2.TabIndex = 12
        Telefone2.Text = "Telefone 2"
        ' 
        ' Telefone1
        ' 
        Telefone1.AutoSize = True
        Telefone1.Location = New Point(12, 67)
        Telefone1.Name = "Telefone1"
        Telefone1.Size = New Size(61, 15)
        Telefone1.TabIndex = 14
        Telefone1.Text = "Telefone 1"
        ' 
        ' desTelefone1
        ' 
        desTelefone1.AutoSize = True
        desTelefone1.Location = New Point(185, 67)
        desTelefone1.Name = "desTelefone1"
        desTelefone1.Size = New Size(58, 15)
        desTelefone1.TabIndex = 18
        desTelefone1.Text = "Descrição"
        ' 
        ' tbNome
        ' 
        tbNome.Location = New Point(12, 27)
        tbNome.MaxLength = 80
        tbNome.Name = "tbNome"
        tbNome.Size = New Size(220, 23)
        tbNome.TabIndex = 0
        ' 
        ' tbTelefone2
        ' 
        tbTelefone2.Location = New Point(12, 144)
        tbTelefone2.MaxLength = 20
        tbTelefone2.Name = "tbTelefone2"
        tbTelefone2.Size = New Size(167, 23)
        tbTelefone2.TabIndex = 20
        ' 
        ' tbTelefone3
        ' 
        tbTelefone3.Location = New Point(12, 203)
        tbTelefone3.MaxLength = 20
        tbTelefone3.Name = "tbTelefone3"
        tbTelefone3.Size = New Size(167, 23)
        tbTelefone3.TabIndex = 21
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        ' 
        ' cbDescricao1
        ' 
        cbDescricao1.FormattingEnabled = True
        cbDescricao1.Items.AddRange(New Object() {"CELULAR", "CASA", "TRABALHO"})
        cbDescricao1.Location = New Point(185, 85)
        cbDescricao1.Name = "cbDescricao1"
        cbDescricao1.Size = New Size(121, 23)
        cbDescricao1.TabIndex = 22
        cbDescricao1.Tag = ""
        cbDescricao1.Text = "CELULAR"
        ' 
        ' desTelefone2
        ' 
        desTelefone2.AutoSize = True
        desTelefone2.Location = New Point(185, 126)
        desTelefone2.Name = "desTelefone2"
        desTelefone2.Size = New Size(58, 15)
        desTelefone2.TabIndex = 26
        desTelefone2.Text = "Descrição"
        ' 
        ' desTelefone3
        ' 
        desTelefone3.AutoSize = True
        desTelefone3.Location = New Point(185, 185)
        desTelefone3.Name = "desTelefone3"
        desTelefone3.Size = New Size(58, 15)
        desTelefone3.TabIndex = 27
        desTelefone3.Text = "Descrição"
        ' 
        ' cbDescricao2
        ' 
        cbDescricao2.FormattingEnabled = True
        cbDescricao2.Items.AddRange(New Object() {"CELULAR", "CASA", "TRABALHO"})
        cbDescricao2.Location = New Point(185, 144)
        cbDescricao2.Name = "cbDescricao2"
        cbDescricao2.Size = New Size(121, 23)
        cbDescricao2.TabIndex = 28
        cbDescricao2.Tag = ""
        cbDescricao2.Text = "CELULAR"
        ' 
        ' cbDescricao3
        ' 
        cbDescricao3.FormattingEnabled = True
        cbDescricao3.Items.AddRange(New Object() {"CELULAR", "CASA", "TRABALHO"})
        cbDescricao3.Location = New Point(185, 203)
        cbDescricao3.Name = "cbDescricao3"
        cbDescricao3.Size = New Size(121, 23)
        cbDescricao3.TabIndex = 29
        cbDescricao3.Tag = ""
        cbDescricao3.Text = "CELULAR"
        ' 
        ' Telefone4
        ' 
        Telefone4.AutoSize = True
        Telefone4.Location = New Point(12, 244)
        Telefone4.Name = "Telefone4"
        Telefone4.Size = New Size(61, 15)
        Telefone4.TabIndex = 35
        Telefone4.Text = "Telefone 4"
        ' 
        ' tbTelefone4
        ' 
        tbTelefone4.Location = New Point(12, 262)
        tbTelefone4.MaxLength = 20
        tbTelefone4.Name = "tbTelefone4"
        tbTelefone4.Size = New Size(167, 23)
        tbTelefone4.TabIndex = 36
        ' 
        ' cbDescricao4
        ' 
        cbDescricao4.FormattingEnabled = True
        cbDescricao4.Items.AddRange(New Object() {"CELULAR", "CASA", "TRABALHO"})
        cbDescricao4.Location = New Point(185, 262)
        cbDescricao4.Name = "cbDescricao4"
        cbDescricao4.Size = New Size(121, 23)
        cbDescricao4.TabIndex = 37
        cbDescricao4.Tag = ""
        cbDescricao4.Text = "CELULAR"
        ' 
        ' desTelefone4
        ' 
        desTelefone4.AutoSize = True
        desTelefone4.Location = New Point(185, 244)
        desTelefone4.Name = "desTelefone4"
        desTelefone4.Size = New Size(58, 15)
        desTelefone4.TabIndex = 38
        desTelefone4.Text = "Descrição"
        ' 
        ' btnSalvar
        ' 
        btnSalvar.Location = New Point(12, 294)
        btnSalvar.Name = "btnSalvar"
        btnSalvar.Size = New Size(104, 46)
        btnSalvar.TabIndex = 39
        btnSalvar.Text = "Salvar"
        btnSalvar.UseVisualStyleBackColor = True
        ' 
        ' btCancelar
        ' 
        btCancelar.Location = New Point(202, 294)
        btCancelar.Name = "btCancelar"
        btCancelar.Size = New Size(104, 46)
        btCancelar.TabIndex = 40
        btCancelar.Text = "Cancelar"
        btCancelar.UseVisualStyleBackColor = True
        ' 
        ' fmCadastro
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(601, 352)
        Controls.Add(btCancelar)
        Controls.Add(btnSalvar)
        Controls.Add(desTelefone4)
        Controls.Add(cbDescricao4)
        Controls.Add(tbTelefone4)
        Controls.Add(Telefone4)
        Controls.Add(cbDescricao3)
        Controls.Add(cbDescricao2)
        Controls.Add(desTelefone3)
        Controls.Add(desTelefone2)
        Controls.Add(cbDescricao1)
        Controls.Add(tbTelefone3)
        Controls.Add(tbTelefone2)
        Controls.Add(tbNome)
        Controls.Add(desTelefone1)
        Controls.Add(Telefone1)
        Controls.Add(Telefone2)
        Controls.Add(Telefone3)
        Controls.Add(dtNascimento)
        Controls.Add(tbEmail)
        Controls.Add(tbTelefone1)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "fmCadastro"
        Text = "Cadastrar"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents tbTelefone1 As TextBox
    Friend WithEvents tbEmail As TextBox
    Friend WithEvents dtNascimento As DateTimePicker
    Friend WithEvents SqlCommand1 As SqlCommand
    Friend WithEvents Telefone3 As Label
    Friend WithEvents Telefone2 As Label
    Friend WithEvents Telefone1 As Label
    Friend WithEvents desTelefone1 As Label
    Friend WithEvents tbNome As TextBox
    Friend WithEvents tbTelefone2 As TextBox
    Friend WithEvents tbTelefone3 As TextBox
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents cbDescricao1 As ComboBox
    Friend WithEvents desTelefone2 As Label
    Friend WithEvents desTelefone3 As Label
    Friend WithEvents cbDescricao2 As ComboBox
    Friend WithEvents cbDescricao3 As ComboBox
    Friend WithEvents Telefone4 As Label
    Friend WithEvents tbTelefone4 As TextBox
    Friend WithEvents cbDescricao4 As ComboBox
    Friend WithEvents desTelefone4 As Label
    Friend WithEvents btnSalvar As Button
    Friend WithEvents btCancelar As Button
End Class
