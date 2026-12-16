using Backend.Data;
using Backend.Models;

namespace Backend.Services;

internal static class SolvingQueries // rozszerzenie context - filtrowanie dostępnych zadań
{
    internal static IQueryable<Guid> SolvableSetIds(this AppDbContext context, Guid userId)
    {
        var groups = context.Groups.Where(g => g.Users.Any(u => u.Id == userId));
        return context.ProblemSets
            .Where(s => !s.IsDeleted && (s.OwnerId == null || s.OwnerId == userId ||
                groups.Any(g => g.ProblemSets.Any(ps => ps.Id == s.Id)) ||
                context.Assignments.Any(a => a.ProblemSetId == s.Id && groups.Any(g => g.Id == a.GroupId))))
            .Select(s => s.Id);
    }

    internal static IQueryable<Problem> SolvableProblems(
        this AppDbContext context, Guid userId, Guid? problemSetId = null, bool onlyUnsolved = false)
    {
        var setIds = context.SolvableSetIds(userId);
        var problems = context.Problems.Where(p => !p.IsDeleted);

        if (problemSetId is Guid setId) // filtr po zestawach
            problems = problems.Where(p => p.ProblemSets.Any(s => s.Id == setId && setIds.Contains(s.Id)));
        else
            problems = problems.Where(p => p.OwnerId == null || p.OwnerId == userId ||
                p.ProblemSets.Any(s => setIds.Contains(s.Id)));

        if (onlyUnsolved) // filtr po nierozwiązanych
            problems = problems.Where(p => !context.History.Any(h =>
                h.UserId == userId && h.ProblemId == p.Id && h.FirstSolvedAt != null));

        return problems;
    }
}
