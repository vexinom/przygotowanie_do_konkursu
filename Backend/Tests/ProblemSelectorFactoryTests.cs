using System.ComponentModel.DataAnnotations;
using Backend.Exceptions;
using Backend.Models;
using Backend.Services;

namespace Backend.Tests;

public class ProblemSelectorFactoryTests
{
    private readonly RandomProblemSelector _random = new();
    private readonly SpacedRepetitionSelector _spacedRepetition = new();

    [Fact]
    public void GetSelector_WithRandomMode_ReturnsRandomSelector()
    {
        var factory = CreateFactory();

        Assert.Same(_random, factory.GetSelector(SelectionMode.Random));
    }

    [Fact]
    public void GetSelector_WithSpacedRepetitionMode_ReturnsSpacedRepetitionSelector()
    {
        var factory = CreateFactory();

        Assert.Same(_spacedRepetition, factory.GetSelector(SelectionMode.SpacedRepetition));
    }

    [Fact]
    public void GetSelector_WithUnknownMode_ThrowsValidationException()
    {
        var factory = CreateFactory();

        var exception = Assert.Throws<ValidationException>(
            () => factory.GetSelector((SelectionMode)999));

        Assert.Equal("Nieznany tryb wyboru zadania.", exception.Message);
    }

    [Fact]
    public void SpacedRepetitionSelector_Select_ThrowsNotImplementedException()
    {
        IQueryable<Problem> problems = new List<Problem>().AsQueryable();

        var exception = Assert.Throws<SelectorNotImplementedException>(
            () => _spacedRepetition.Select(problems));

        Assert.Equal(
            "Tryb sensownego uczenia nie jest jeszcze dostępny, firma przeprasza za niedogodności.",
            exception.Message);
    }

    private ProblemSelectorFactory CreateFactory()
        => new(_random, _spacedRepetition);
}
