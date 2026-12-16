using Dapper;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories;

public class CartaRepository : ICartaRepository
{
    private readonly DbContext _context;

    public CartaRepository(DbContext context)
    {
        _context = context;
    }


    public int Add(Carta carta)
    {
        using var connection = _context.CreateConnection();
        return connection.ExecuteScalar<int>(@"
            INSERT INTO Carta (NomeCrianca,Idade,Cidade,PresenteDesejado,Mensagem) VALUES (@NomeCrianca,@Idade,@Cidade,@PresenteDesejado@Mensagem);
            SELECT last_insert_rowid();", carta);
    }

    public bool Update(Carta carta)
    {
        using var connection = _context.CreateConnection();
        var rows = connection.Execute(
            "UPDATE Student SET NomeCrianca = @NomeCrianca, Idade = @Idade, Ciade= @Cidade, PresenteDesejado = @PresenteDesejado, Mensagem = @Mensagem WHERE Id = @Id", carta);
        return rows > 0;
    }


    public bool Delete(int id)
    {
        using var connection = _context.CreateConnection();
        return connection.Execute("DELETE FROM Carta WHERE Id = @Id", new { Id = id }) > 0;
    }

    public Carta? GetById(int id)
    {
        using var connection = _context.CreateConnection();
        return connection.QueryFirstOrDefault<Carta>(
            "SELECT * FROM Carta WHERE Id = @Id", new { Id = id });
    }

    public List<Carta> GetAll()
    {
        using var connection = _context.CreateConnection();

        return connection.Query<Carta>("SELECT * FROM Carta").ToList();
    }

}