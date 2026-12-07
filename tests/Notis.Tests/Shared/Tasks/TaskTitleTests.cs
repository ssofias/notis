using Notis.Shared.Tasks;

namespace Notis.Tests.Shared.Tasks;

public class TaskTitleTests
{
    [Fact]
    public void TryNormalize_with_surrounding_spaces_returns_trimmed_title()
    {
        var input = "  Les artikkel  ";
        
        bool ok = TaskTitle.TryNormalize(input, out string normalized);

        Assert.True(ok);
        Assert.Equal("Les artikkel", normalized);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\u200B")]
    public void TryNormalize_with_no_visible_text_returns_false(string input)
    {
        bool ok = TaskTitle.TryNormalize(input, out _);
        
        Assert.False(ok);
    }

    [Fact]
    public void TryNormalize_with_200_characters_returns_true()
    {
        var input = new string('a', 200);

        bool ok = TaskTitle.TryNormalize(input, out _);

        Assert.True(ok);
    }

    [Fact]
    public void TryNormalize_with_201_characters_returns_false()
    {
        var input = new string('a', 201);

        bool ok = TaskTitle.TryNormalize(input, out _);

        Assert.False(ok);
    }

    [Fact]
    public void TryNormalize_with_norwegian_letters_and_emoji_keeps_title_unchanged()
    {
        var input = "Svar på mail fra Åse 😊";
        
        bool ok = TaskTitle.TryNormalize(input, out string normalized);

        Assert.True(ok);
        Assert.Equal("Svar på mail fra Åse 😊", normalized);
    }
}