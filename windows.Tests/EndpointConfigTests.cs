using System.Text.Json;
using CursorProfiles;
using Xunit;

namespace Prism.Tests;

/// <summary>
/// The endpoint helper is written in Go, which saves an empty list as null.
/// System.Text.Json then overwrote the empty defaults with null, and the
/// main window crashed on cfg.Identities.Count (MainWindow.UpdateEndpointUi).
/// </summary>
public sealed class EndpointConfigTests
{
    [Fact]
    public void Config_With_Null_Lists_Normalizes_To_Empty()
    {
        const string json = """
            {"enabled":false,"port":4848,"allowLAN":false,"requireToken":true,"token":"prism-abc",
             "identities":null,"tagsEnabled":true,"rules":null,"modelList":"both"}
            """;
        var cfg = JsonSerializer.Deserialize<EndpointConfig>(json)!.Normalize();
        Assert.NotNull(cfg.Identities);
        Assert.Empty(cfg.Identities);
        Assert.NotNull(cfg.Rules);
        Assert.Null(cfg.Active);
    }

    [Fact]
    public void Identity_And_Rule_Null_Lists_Normalize()
    {
        const string json = """
            {"identities":[{"id":"W","name":"Work","credentials":null,"token":"prism-w"}],
             "rules":[{"id":"r","kind":"client","pattern":"codex","days":null,"identityID":"W"}],
             "token":null,"modelList":null}
            """;
        var cfg = JsonSerializer.Deserialize<EndpointConfig>(json)!.Normalize();
        Assert.Empty(cfg.Identities[0].Credentials);
        Assert.Equal(new[] { 2, 3, 4, 5, 6 }, cfg.Rules[0].Days);
        Assert.StartsWith("prism-", cfg.Token);
        Assert.Equal("both", cfg.ModelList);
    }

    [Fact]
    public void Status_With_Null_Lists_Normalizes_To_Empty()
    {
        const string json = """
            {"version":"1.6.1","port":4848,"keysInFile":false,"identities":null,"log":null,"unpricedModels":null}
            """;
        var status = JsonSerializer.Deserialize<EndpointStatus>(json)!.Normalize();
        Assert.NotNull(status.Identities);
        Assert.Empty(status.Identities);
        Assert.NotNull(status.Log);
        Assert.Null(status.Identities.FirstOrDefault(i => i.Active));
    }
}
