using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface ICartaRepository
{
    int Add(Carta carta);
    bool Update(Carta carta);
    bool Delete(int id);
    Carta? GetById(int id);
    List<Carta> GetAll();
   
}	
