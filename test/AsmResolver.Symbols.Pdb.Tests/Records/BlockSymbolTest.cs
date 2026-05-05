using AsmResolver.Symbols.Pdb.Records;
using Xunit;

namespace AsmResolver.Symbols.Pdb.Tests.Records;

public class BlockSymbolTest
{
    [Fact]
    public void SymbolType()
    {
        var symbol = new BlockSymbol(Utf8String.Empty);
        Assert.Equal(CodeViewSymbolType.Block32, symbol.CodeViewSymbolType);
    }

    [Fact]
    public void Name()
    {
        var symbol = new BlockSymbol("MyBlock");
        Assert.Equal("MyBlock", symbol.Name);
    }

    [Fact]
    public void BasicProperties()
    {
        var symbol = new BlockSymbol("TestBlock")
        {
            Length = 0x100,
            Offset = 0x2000,
            SegmentIndex = 1
        };

        Assert.Equal(0x100u, symbol.Length);
        Assert.Equal(0x2000u, symbol.Offset);
        Assert.Equal(1, symbol.SegmentIndex);
    }

    [Fact]
    public void EmptyChildren()
    {
        var symbol = new BlockSymbol(Utf8String.Empty);
        Assert.Empty(symbol.Symbols);
    }

    [Fact]
    public void IsScopeSymbol()
    {
        var symbol = new BlockSymbol(Utf8String.Empty);
        Assert.IsAssignableFrom<IScopeCodeViewSymbol>(symbol);
    }
}
