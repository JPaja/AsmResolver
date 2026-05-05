namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a padding alignment symbol record.
/// </summary>
public class AlignSymbol : CodeViewSymbol
{
    /// <summary>
    /// Initializes an empty alignment symbol.
    /// </summary>
    protected AlignSymbol()
    {
        Padding = [];
    }

    /// <summary>
    /// Creates a new alignment symbol with the specified padding.
    /// </summary>
    /// <param name="padding">The padding bytes.</param>
    public AlignSymbol(byte[] padding)
    {
        Padding = padding;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.Align;

    /// <summary>
    /// Gets or sets the padding bytes.
    /// </summary>
    public byte[] Padding
    {
        get;
        set;
    }

    /// <inheritdoc />
    public override string ToString() => $"S_ALIGN ({Padding.Length} bytes)";
}
