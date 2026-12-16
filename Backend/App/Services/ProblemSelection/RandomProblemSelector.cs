using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class RandomProblemSelector : IProblemSelector
{
    public IQueryable<Problem> Select(IQueryable<Problem> problems)
        => problems.OrderBy(p => EF.Functions.Random()).Take(1);
}
