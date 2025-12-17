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
        dgvClientes = New DataGridView()
        btnCadastrar = New Button()
        btnEditar = New Button()
        btnExcluir = New Button()
        CType(dgvClientes, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvClientes
        ' 
        dgvClientes.AllowUserToAddRows = False
        dgvClientes.AllowUserToDeleteRows = False
        dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvClientes.Location = New Point(12, 12)
        dgvClientes.Name = "dgvClientes"
        dgvClientes.ReadOnly = True
        dgvClientes.Size = New Size(776, 227)
        dgvClientes.TabIndex = 0
        ' 
        ' btnCadastrar
        ' 
        btnCadastrar.Location = New Point(12, 245)
        btnCadastrar.Name = "btnCadastrar"
        btnCadastrar.Size = New Size(104, 46)
        btnCadastrar.TabIndex = 1
        btnCadastrar.Text = "Cadastrar"
        btnCadastrar.UseVisualStyleBackColor = True
        ' 
        ' btnEditar
        ' 
        btnEditar.Location = New Point(122, 245)
        btnEditar.Name = "btnEditar"
        btnEditar.Size = New Size(104, 46)
        btnEditar.TabIndex = 2
        btnEditar.Text = "Editar"
        btnEditar.UseVisualStyleBackColor = True
        ' 
        ' btnExcluir
        ' 
        btnExcluir.Location = New Point(232, 245)
        btnExcluir.Name = "btnExcluir"
        btnExcluir.Size = New Size(104, 46)
        btnExcluir.TabIndex = 3
        btnExcluir.Text = "Excluir"
        btnExcluir.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 331)
        Controls.Add(btnExcluir)
        Controls.Add(btnEditar)
        Controls.Add(btnCadastrar)
        Controls.Add(dgvClientes)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form1"
        Text = "Agenda"
        CType(dgvClientes, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvClientes As DataGridView
    Friend WithEvents btnCadastrar As Button
    Friend WithEvents btnEditar As Button
    Friend WithEvents btnExcluir As Button

End Class
