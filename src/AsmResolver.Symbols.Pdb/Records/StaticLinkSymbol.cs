namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a static link symbol for MIPS exception handling.
/// </summary>
public class StaticLinkSymbol : CodeViewSymbol
{
    /// <summary>
    /// Initializes an empty static link symbol.
    /// </summary>
    protected StaticLinkSymbol()
    {
        Data = [];
    }

    /// <summary>
    /// Creates a new static link symbol.
    /// </summary>
    /// <param name="data">The raw symbol data.</param>
    public StaticLinkSymbol(byte[] data)
    {
        Data = data;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.SLink32;

    /// <summary>
    /// Gets or sets the raw data of the static link record.
    /// </summary>
    public byte[] Data
    {
        get;
        set;
    }

    /// <inheritdoc />
    public override string ToString() => $"S_SLINK32 ({Data.Length} bytes)";
}
