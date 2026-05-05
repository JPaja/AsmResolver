namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents an end-of-argument-list marker symbol.
/// </summary>
public class EndArgSymbol : CodeViewSymbol
{
    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.EndArg;
}
