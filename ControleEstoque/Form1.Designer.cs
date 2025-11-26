namespace ControleEstoque
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            cboProdutos = new ComboBox();
            numQuantidade = new NumericUpDown();
            cboTipo = new ComboBox();
            txtMotivo = new TextBox();
            btnSalvar = new Button();
            gridProdutos = new DataGridView();
            gridHistorico = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)numQuantidade).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridProdutos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridHistorico).BeginInit();
            SuspendLayout();
            // 
            // cboProdutos
            // 
            cboProdutos.FormattingEnabled = true;
            cboProdutos.Location = new Point(247, 36);
            cboProdutos.Name = "cboProdutos";
            cboProdutos.Size = new Size(470, 28);
            cboProdutos.TabIndex = 0;
            cboProdutos.Text = "Produto";
            // 
            // numQuantidade
            // 
            numQuantidade.Location = new Point(924, 36);
            numQuantidade.Name = "numQuantidade";
            numQuantidade.Size = new Size(79, 27);
            numQuantidade.TabIndex = 1;
            // 
            // cboTipo
            // 
            cboTipo.FormattingEnabled = true;
            cboTipo.Location = new Point(723, 36);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(133, 28);
            cboTipo.TabIndex = 2;
            cboTipo.Text = "Entrada/Saida";
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(12, 36);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.PlaceholderText = "Motivo da movimentação";
            txtMotivo.Size = new Size(229, 27);
            txtMotivo.TabIndex = 3;
            txtMotivo.UseWaitCursor = true;
            // 
            // btnSalvar
            // 
            btnSalvar.Image = Properties.Resources.Save_as_80_icon_icons1;
            btnSalvar.ImageAlign = ContentAlignment.MiddleLeft;
            btnSalvar.Location = new Point(924, 630);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(92, 47);
            btnSalvar.TabIndex = 4;
            btnSalvar.Text = "Salvar";
            btnSalvar.TextAlign = ContentAlignment.MiddleRight;
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click_1;
            // 
            // gridProdutos
            // 
            gridProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridProdutos.Location = new Point(12, 92);
            gridProdutos.Name = "gridProdutos";
            gridProdutos.RowHeadersWidth = 51;
            gridProdutos.Size = new Size(1004, 302);
            gridProdutos.TabIndex = 5;
            // 
            // gridHistorico
            // 
            gridHistorico.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridHistorico.Location = new Point(12, 436);
            gridHistorico.Name = "gridHistorico";
            gridHistorico.RowHeadersWidth = 51;
            gridHistorico.Size = new Size(1004, 188);
            gridHistorico.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(862, 39);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 7;
            label1.Text = "Quant :";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1028, 689);
            Controls.Add(label1);
            Controls.Add(gridHistorico);
            Controls.Add(gridProdutos);
            Controls.Add(btnSalvar);
            Controls.Add(txtMotivo);
            Controls.Add(cboTipo);
            Controls.Add(numQuantidade);
            Controls.Add(cboProdutos);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            RightToLeft = RightToLeft.No;
            Text = "Gestão - Controle Estoque";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numQuantidade).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridProdutos).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridHistorico).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboProdutos;
        private NumericUpDown numQuantidade;
        private ComboBox cboTipo;
        private TextBox txtMotivo;
        private Button btnSalvar;
        private DataGridView gridProdutos;
        private DataGridView gridHistorico;
        private Label label1;
    }
}
