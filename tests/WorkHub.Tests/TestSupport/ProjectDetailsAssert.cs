using WorkHub.Core.Workspace;

namespace WorkHub.Tests.TestSupport;

/// <summary>
/// Phase 28 (triage #6–#9): compares two <see cref="ProjectDetails"/> by value. Record equality compares the collection members
/// (<see cref="ProjectDetails.Tags"/>, added in Phase 17, and <see cref="ProjectDetails.ChainFromRoot"/>) by reference, and every
/// read builds a new list, so a round trip with identical data is "not equal". The product's equality is left unchanged.
/// </summary>
internal static class ProjectDetailsAssert
{
    public static void EqualByValue(ProjectDetails? expected, ProjectDetails? actual)
    {
        Assert.NotNull(expected);
        Assert.NotNull(actual);
        Assert.Equal(expected with { Tags = actual.Tags, ChainFromRoot = actual.ChainFromRoot }, actual); // every other member
        Assert.Equal(expected.Tags, actual.Tags);                                                         // tag contents, in order
        Assert.Equal(expected.ChainFromRoot, actual.ChainFromRoot);
    }
}
