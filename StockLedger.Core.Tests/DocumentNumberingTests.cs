namespace StockLedger.Core.Tests;

public class DocumentNumberingTests
{
    // Licznik jest statyczny, a klasy testowe działają równolegle, więc każdy test używa własnego roku.

    [Fact]
    public void Next_FirstNumber_EndsWith0001()
    {
        Assert.Equal("PZ/2091/0001", DocumentNumbering.Next("PZ", 2091));
    }

    [Fact]
    public void Next_SamePrefixAndYear_Increments()
    {
        Assert.Equal("WZ/2092/0001", DocumentNumbering.Next("WZ", 2092));
        Assert.Equal("WZ/2092/0002", DocumentNumbering.Next("WZ", 2092));
        Assert.Equal("WZ/2092/0003", DocumentNumbering.Next("WZ", 2092));
    }

    [Fact]
    public void Next_SeparateCountersPerPrefixAndYear()
    {
        Assert.Equal("PZ/2093/0001", DocumentNumbering.Next("PZ", 2093));
        Assert.Equal("MM/2093/0001", DocumentNumbering.Next("MM", 2093));
        Assert.Equal("PZ/2094/0001", DocumentNumbering.Next("PZ", 2094));
    }

    [Fact]
    public void Next_PrefixIgnoresCaseAndSpaces()
    {
        Assert.Equal("PZ/2095/0001", DocumentNumbering.Next(" pz ", 2095));
        Assert.Equal("PZ/2095/0002", DocumentNumbering.Next("PZ", 2095));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Next_BlankPrefix_Throws(string prefix)
    {
        Assert.Throws<ArgumentException>(() => DocumentNumbering.Next(prefix, 2096));
    }
}