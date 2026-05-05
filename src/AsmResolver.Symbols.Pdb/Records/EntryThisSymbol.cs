namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a symbol describing the <c>this</c> pointer at function entry.
/// </summary>
public class EntryThisSymbol : CodeViewSymbol
{
    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.EntryThis;
}
