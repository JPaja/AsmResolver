namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a skip record that reserves space in the symbol stream.
/// </summary>
public class SkipSymbol : CodeViewSymbol
{
    /// <summary>
    /// Initializes an empty skip symbol.
    /// </summary>
    protected SkipSymbol()
    {
        Data = [];
    }

    /// <summary>
    /// Creates a new skip symbol with the specified data.
    /// </summary>
    /// <param name="data">The raw data.</param>
    public SkipSymbol(byte[] data)
    {
        Data = data;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.Skip;

    /// <summary>
    /// Gets or sets the raw data stored in the record.
    /// </summary>
    public byte[] Data
    {
        get;
        set;
    }

    /// <inheritdoc />
    public override string ToString() => $"S_SKIP ({Data.Length} bytes)";
}
