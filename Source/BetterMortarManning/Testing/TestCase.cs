using System;
using Verse;

namespace BetterMortarManning.Testing;

internal sealed class TestCase(string name, bool expected, Func<Fixture, Pawn> arrange)
{
    public readonly string Name = name;
    public readonly bool Expected = expected;

    public readonly Func<Fixture, Pawn> Arrange = arrange;
}