using System;

namespace BetterMortarManning.Testing;

internal static class TestAssert
{
    // Fails the test if its setup didn't take, so it can't pass for the wrong reason.
    public static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException($"Setup failed: {message}");
    }

    public static T Require<T>(T? value, string message) where T : class =>
        value ?? throw new InvalidOperationException($"Setup failed: {message}");
}