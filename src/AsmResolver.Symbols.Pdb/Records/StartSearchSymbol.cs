namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a start search symbol record.
/// </summary>
public class StartSearchSymbol : CodeViewSymbol
{
    /// <summary>
    /// Initializes an empty start search symbol.
    /// </summary>
    protected StartSearchSymbol()
    {
    }

    /// <summary>
    /// Creates a new start search symbol.
    /// </summary>
    /// <param name="symbolOffset">The symbol offset.</param>
    /// <param name="segment">The segment index.</param>
    public StartSearchSymbol(uint symbolOffset, ushort segment)
    {
        SymbolOffset = symbolOffset;
        Segment = segment;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.SSearch;

    /// <summary>
    /// Gets or sets the symbol offset for the search.
    /// </summary>
    public uint SymbolOffset
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the segment index.
    /// </summary>
    public ushort Segment
    {
        get;
        set;
    }

    /// <inheritdoc />
    public override string ToString() => $"S_SSEARCH: [{Segment:X4}:{SymbolOffset:X8}]";
}
