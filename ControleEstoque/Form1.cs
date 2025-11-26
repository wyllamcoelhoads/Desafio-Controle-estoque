using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ControleEstoque
{
    public partial class Form1 : Form
    {
        // JSON Inicial
        string jsonInput = @"
        {
            ""estoque"": [
                { ""codigoProduto"": 101, ""descricaoProduto"": ""Caneta Azul"", ""estoque"": 150 },
                { ""codigoProduto"": 102, ""descricaoProduto"": ""Caderno Universitário"", ""estoque"": 75 },
                { ""codigoProduto"": 103, ""descricaoProduto"": ""Borracha Branca"", ""estoque"": 200 },
                { ""codigoProduto"": 104, ""descricaoProduto"": ""Lápis Preto HB"", ""estoque"": 320 },
                { ""codigoProduto"": 105, ""descricaoProduto"": ""Marcador de Texto Amarelo"", ""estoque"": 90 }
            ]
        }";

        private GerenciadorEstoque _gerenciador;

        // Fontes de dados para vincular com a tela (Técnica avançada de DataBinding)
        private BindingSource _bsProdutos;
        private BindingSource _bsHistorico;

        public Form1()
        {
            InitializeComponent();
            _gerenciador = new GerenciadorEstoque();
            _bsProdutos = new BindingSource();
            _bsHistorico = new BindingSource();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Carregar Dados
                _gerenciador.CarregarDados(jsonInput);

                // 2. Configurar DataBinding dos Produtos
                _bsProdutos.DataSource = _gerenciador.Produtos;
                gridProdutos.DataSource = _bsProdutos;

                // Configurar ComboBox de Produtos
                cboProdutos.DataSource = _bsProdutos;
                cboProdutos.DisplayMember = "Display"; // O que aparece escrito
                cboProdutos.ValueMember = "Id";        // O valor por trás

                // 3. Configurar ComboBox de Tipo (Entrada/Saída) usando o Enum
                cboTipo.DataSource = Enum.GetValues(typeof(TipoMovimentacao));

                // 4. Configurar Grid de Histórico (começa vazia)
                _bsHistorico.DataSource = _gerenciador.Historico;
                gridHistorico.DataSource = _bsHistorico;

                ConfigurarLayoutGrids();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao iniciar: " + ex.Message);
            }
        }

        private void btnSalvar_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Validações básicas de interface
                if (cboProdutos.SelectedItem == null) return;
                if (string.IsNullOrWhiteSpace(txtMotivo.Text))
                {
                    MessageBox.Show("Por favor, digite uma descrição para a movimentação.");
                    return;
                }

                // Captura os dados da tela
                var produtoSelecionado = (Produto)cboProdutos.SelectedItem;
                int qtd = (int)numQuantidade.Value;
                var tipo = (TipoMovimentacao)cboTipo.SelectedItem;
                string motivo = txtMotivo.Text;

                // Executa a ação no Backend
                var registro = _gerenciador.Movimentar(produtoSelecionado.Id, qtd, tipo, motivo);

                // --- ATUALIZAÇÃO DA TELA ---

                // Força a grid de produtos a redesenhar o saldo atualizado
                _bsProdutos.ResetBindings(false);

                // Força a grid de histórico a mostrar a nova linha
                _bsHistorico.ResetBindings(false);

                MessageBox.Show($"Sucesso!\nNovo saldo de {produtoSelecionado.Nome}: {registro.SaldoFinal}");

                // Limpa campos para próxima operação
                txtMotivo.Clear();
                numQuantidade.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ConfigurarLayoutGrids()
        {
            // Ajustes visuais para ficar profissional
            gridProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridHistorico.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        //private void btnSalvar_Click_1(object sender, EventArgs e)
        //{

        //}
    }
}