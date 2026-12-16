using Backend.Models;

namespace Backend.Services;

public interface IProblemSelector
{
    IQueryable<Problem> Select(IQueryable<Problem> problems);
}
