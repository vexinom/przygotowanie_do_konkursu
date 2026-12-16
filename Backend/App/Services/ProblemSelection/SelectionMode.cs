using System.ComponentModel.DataAnnotations;

namespace Backend.Services;

public enum SelectionMode
{
    Random,
    SpacedRepetition
}

public class ProblemSelectorFactory(RandomProblemSelector random, SpacedRepetitionSelector spacedRepetition)
{
    public IProblemSelector GetSelector(SelectionMode mode) => mode switch
    {
        SelectionMode.Random => random,
        SelectionMode.SpacedRepetition => spacedRepetition,
        _ => throw new ValidationException("Nieznany tryb wyboru zadania.")
    };
}
