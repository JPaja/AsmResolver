namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a change execution model symbol.
/// </summary>
public class ChangeExecutionModelSymbol : CodeViewSymbol
{
    /// <summary>
    /// Initializes an empty change execution model symbol.
    /// </summary>
    protected ChangeExecutionModelSymbol()
    {
        Data = [];
    }

    /// <summary>
    /// Creates a new change execution model symbol.
    /// </summary>
    /// <param name="data">The raw symbol data.</param>
    public ChangeExecutionModelSymbol(byte[] data)
    {
        Data = data;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.CexModel32;

    /// <summary>
    /// Gets or sets the raw data of the change execution model record.
    /// </summary>
    public byte[] Data
    {
        get;
        set;
    }

    /// <inheritdoc />
    public override string ToString() => $"S_CEXMODEL32 ({Data.Length} bytes)";
}
