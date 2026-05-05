using AsmResolver.Symbols.Pdb.Records;
using Xunit;

namespace AsmResolver.Symbols.Pdb.Tests.Records;

public class SeparateCodeSymbolTest
{
    [Fact]
    public void SymbolType()
    {
        var symbol = new SeparateCodeSymbol(0x100);
        Assert.Equal(CodeViewSymbolType.SepCode, symbol.CodeViewSymbolType);
    }

    [Fact]
    public void BasicProperties()
    {
        var symbol = new SeparateCodeSymbol(0x100)
        {
            Flags = 0x01,
            Offset = 0x3000,
            ParentOffset = 0x1000,
            SectionIndex = 1,
            ParentSectionIndex = 1
        };

        Assert.Equal(0x100u, symbol.Length);
        Assert.Equal(0x01u, symbol.Flags);
        Assert.Equal(0x3000u, symbol.Offset);
        Assert.Equal(0x1000u, symbol.ParentOffset);
        Assert.Equal(1, symbol.SectionIndex);
        Assert.Equal(1, symbol.ParentSectionIndex);
    }

    [Fact]
    public void EmptyChildren()
    {
        var symbol = new SeparateCodeSymbol(0x100);
        Assert.Empty(symbol.Symbols);
    }

    [Fact]
    public void IsScopeSymbol()
    {
        var symbol = new SeparateCodeSymbol(0x100);
        Assert.IsAssignableFrom<IScopeCodeViewSymbol>(symbol);
    }
}
