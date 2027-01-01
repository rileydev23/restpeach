using RestPeach.Core.Text;

namespace RestPeach.Tests;

public sealed class YamlTests
{
    /// <summary>An anchor used inside itself as a key overflowed the stack in YamlDotNet before 18.1.2 and closed the app.</summary>
    [Fact]
    public void A_key_that_contains_itself_does_not_close_the_app() =>
        Assert.NotNull(Yaml.Parse("? &a [ *a ]\n: 1\n"));

    [Fact]
    public void A_value_that_contains_itself_is_an_error() =>
        Assert.Throws<InvalidDataException>(() => Yaml.Parse("x: &a { k: *a }\n"));
}
