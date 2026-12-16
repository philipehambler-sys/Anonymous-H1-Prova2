using Dapper;

namespace Uniaraxa.Infra.Context;

public sealed class DatabaseInitializer(DbContext context)
{
    public void Initialize()
    {
        using var connection = context.CreateConnection();
        connection.Open();

connection.Execute(@"
    CREATE TABLE IF NOT EXISTS Carta (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        NomeCrianca TEXT NOT NULL,
        Idade INTEGER NOT NULL
        PresenteDesejado TEXT NOT NULL,
        Mensagem TEXT NOT NULL,
        Cidade TEXT NOT NULL
    );
");
    
    }
}


