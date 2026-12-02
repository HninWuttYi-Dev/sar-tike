using SarTike.Database;
using SarTike.Domain.Events.LetterEvent.Dtos;

namespace SarTike.IntegrationTests.Unit;

public class LetterEventMapperTests
{
    [Fact]
    public void Changes_WithLetterStatus_FormatsArrowTransition()
    {
        var result = LetterEventMapper.Changes(LetterStatus.AcceptedByPostOffice, LetterStatus.Delivered);

        Assert.Equal("Status: AcceptedByPostOffice -> Delivered", result);
    }

    [Fact]
    public void Changes_WithNullOldValue_UsesNonePlaceholder()
    {
        var result = LetterEventMapper.Changes(null, "Delivered");

        Assert.Equal("Status: (none) -> Delivered", result);
    }

    [Fact]
    public void Changes_WithEmptyNewValue_UsesNonePlaceholder()
    {
        var result = LetterEventMapper.Changes("AcceptedByPostOffice", "   ");

        Assert.Equal("Status: AcceptedByPostOffice -> (none)", result);
    }

    [Fact]
    public void Changes_WithBothNullOrWhitespace_ReturnsNull()
    {
        var result = LetterEventMapper.Changes(null, "  ");

        Assert.Null(result);
    }
}
