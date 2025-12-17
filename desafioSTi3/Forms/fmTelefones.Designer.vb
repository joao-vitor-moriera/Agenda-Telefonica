<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fmTelefones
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
        dgvTelefones = New DataGridView()
        CType(dgvTelefones, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvTelefones
        ' 
        dgvTelefones.AllowUserToAddRows = False
        dgvTelefones.AllowUserToDeleteRows = False
        dgvTelefones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTelefones.Location = New Point(12, 12)
        dgvTelefones.Name = "dgvTelefones"
        dgvTelefones.ReadOnly = True
        dgvTelefones.Size = New Size(446, 150)
        dgvTelefones.TabIndex = 0
        ' 
        ' fmTelefones
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(474, 177)
        Controls.Add(dgvTelefones)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "fmTelefones"
        Text = "Telefones"
        CType(dgvTelefones, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvTelefones As DataGridView
End Class
