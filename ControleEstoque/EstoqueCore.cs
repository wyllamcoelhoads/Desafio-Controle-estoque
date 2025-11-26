using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ControleEstoque
{
    // 1. ENUMS (Para evitar "strings mágicas" no código)
    public enum TipoMovimentacao
    {
        Entrada,
        Saida
    }

    // 2. MODELOS (Representam os dados)
    public class Produto
    {
        [JsonPropertyName("codigoProduto")]
        public int Id { get; set; }

        [JsonPropertyName("descricaoProduto")]
        public string Nome { get; set; }

        [JsonPropertyName("estoque")]
        public int Quantidade { get; set; }

        // Propriedade para exibir bonitinho no ComboBox
        public string Display => $"{Nome} (Saldo: {Quantidade})";
    }

    public class RaizJson
    {
        [JsonPropertyName("estoque")]
        public List<Produto> Produtos { get; set; }
    }

    // Objeto que cumpre o requisito do "Identificador Único" e "Descrição"
    public class RegistroMovimentacao
    {
        public Guid IdUnico { get; set; } // O ID Único pedido
        public DateTime DataHora { get; set; }
        public string ProdutoNome { get; set; }
        public string Tipo { get; set; }
        public int QuantidadeMovimentada { get; set; }
        public string DescricaoMotivo { get; set; } // A descrição pedida
        public int SaldoFinal { get; set; }
    }

    // 3. SERVIÇO (Regras de Negócio)
    public class GerenciadorEstoque
    {
        public List<Produto> Produtos { get; private set; }
        public List<RegistroMovimentacao> Historico { get; private set; }

        public GerenciadorEstoque()
        {
            Produtos = new List<Produto>();
            Historico = new List<RegistroMovimentacao>();
        }

        public void CarregarDados(string json)
        {
            var dados = JsonSerializer.Deserialize<RaizJson>(json);
            if (dados != null)
                Produtos = dados.Produtos;
        }

        public RegistroMovimentacao Movimentar(int idProduto, int qtd, TipoMovimentacao tipo, string motivo)
        {
            var produto = Produtos.FirstOrDefault(p => p.Id == idProduto);
            if (produto == null) throw new Exception("Produto não encontrado.");

            if (qtd <= 0) throw new Exception("A quantidade deve ser maior que zero.");

            // Regra de Negócio: Não deixar estoque ficar negativo
            if (tipo == TipoMovimentacao.Saida && produto.Quantidade < qtd)
            {
                throw new Exception($"Estoque insuficiente! Saldo atual: {produto.Quantidade}");
            }

            // Atualiza o saldo
            if (tipo == TipoMovimentacao.Entrada)
                produto.Quantidade += qtd;
            else
                produto.Quantidade -= qtd;

            // Cria o registro (Log) pedido no desafio
            var registro = new RegistroMovimentacao
            {
                IdUnico = Guid.NewGuid(), // Gera o ID Único automaticamente
                DataHora = DateTime.Now,
                ProdutoNome = produto.Nome,
                Tipo = tipo.ToString(),
                QuantidadeMovimentada = qtd,
                DescricaoMotivo = motivo,
                SaldoFinal = produto.Quantidade
            };

            Historico.Add(registro);
            return registro;
        }
    }
}