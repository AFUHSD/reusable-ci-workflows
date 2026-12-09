using Xunit;

namespace Sample.Tests;

public sealed class GradesTests
{
    [Theory]
    [InlineData("09", "9")]
    [InlineData("12", "12")]
    [InlineData(" 10 ", "10")]
    [InlineData("00", "0")]
    public void A_stored_grade_reads_without_its_leading_zero(string stored, string expected) =>
        Assert.Equal(expected, Grades.Label(stored));
}
