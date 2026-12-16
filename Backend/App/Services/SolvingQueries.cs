using Backend.Data;
using Backend.Models;

namespace Backend.Services;

internal static class SolvingQueries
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

    internal static IQueryable<Problem> SolvableProblems(this AppDbContext context, Guid userId)
    {
        var setIds = context.SolvableSetIds(userId);
        return context.Problems.Where(p => !p.IsDeleted &&
            (p.OwnerId == null || p.OwnerId == userId || p.ProblemSets.Any(s => setIds.Contains(s.Id))));
    }
}
