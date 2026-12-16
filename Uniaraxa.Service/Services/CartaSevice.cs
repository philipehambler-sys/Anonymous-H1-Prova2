using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service.Services;

public class CartaService : ICartaService
{
    private readonly ICartaRepository _repository;

    public CartaService(ICartaRepository repository)
    {
        _repository = repository;
    }

    public int Add(Carta carta)
    {
        Validate(carta);

        return _repository.Add(carta);
    }

    public bool Update(Carta carta)
    {
        if (_repository.GetById(carta.Id) is null)
            return false;

        Validate(carta);

        return _repository.Update(carta);
    }

    public bool Delete(int id) => _repository.Delete(id);
    public Carta? GetById(int id) => _repository.GetById(id);
    public List<Carta> GetAll() => _repository.GetAll();

    private static void Validate(Carta carta)
    {
        if (string.IsNullOrWhiteSpace(carta.NomeCrianca))
            throw new ArgumentException("O nome da criança é obrigatório.");

        if (string.IsNullOrWhiteSpace(carta.Cidade))
            throw new ArgumentException("A cidade da criança é obrigatória.");

        if (string.IsNullOrWhiteSpace(carta.PresenteDesejado))
            throw new ArgumentException("O PresenteDesejado é obrigatório.");

        if (string.IsNullOrWhiteSpace(carta.Mensagem))
            throw new ArgumentException("A Mensagem é obrigatória.");

        if (carta.Idade <= 0)
            throw new ArgumentException("A idade da criança deve ser maior que zero.");
    }
}

