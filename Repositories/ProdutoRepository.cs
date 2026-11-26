
using LojaApi.Data;
using LojaApi.Entities;
using Npgsql;

namespace LojaApi.Repositories;

public class ProdutoRepository
{
    private readonly ConexaoBanco _conexaoBanco;

    public ProdutoRepository(ConexaoBanco conexaoBanco)
    {
        _conexaoBanco = conexaoBanco;
    }

    public async Task<List<Produto>> ListarTodosAsync()
    {
        List<Produto> produtos = new();

        await using NpgsqlConnection conexao =
            await _conexaoBanco.CriarConexaoAsync();

        string sql = """
            SELECT
                id_produto,
                nome,
                preco,
                quantidade_estoque
            FROM produto
            ORDER BY nome;
            """;

        await using NpgsqlCommand comando =
            new NpgsqlCommand(sql, conexao);

        await using NpgsqlDataReader leitor =
            await comando.ExecuteReaderAsync();

        int colunaIdProduto =
            leitor.GetOrdinal("id_produto");

        int colunaNome =
            leitor.GetOrdinal("nome");

        int colunaPreco =
            leitor.GetOrdinal("preco");

        int colunaQuantidadeEstoque =
            leitor.GetOrdinal("quantidade_estoque");

        while (await leitor.ReadAsync())
        {
            Produto produto = new Produto(
                leitor.GetInt32(colunaIdProduto),
                leitor.GetString(colunaNome),
                leitor.GetDecimal(colunaPreco),
                leitor.GetInt32(colunaQuantidadeEstoque)
            );

            produtos.Add(produto);
        }

        return produtos;
    }
}
