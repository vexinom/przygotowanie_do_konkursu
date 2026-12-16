using Backend.Exceptions;
using Backend.Models;

namespace Backend.Services;

public class SpacedRepetitionSelector : IProblemSelector
{

    // tu trzeba zaimplenetować logikę w przyszłości, na razie jest szablon
    public IQueryable<Problem> Select(IQueryable<Problem> problems)
        => throw new SelectorNotImplementedException("Tryb sensownego uczenia nie jest jeszcze dostępny, firma przeprasza za niedogodności.");
}
