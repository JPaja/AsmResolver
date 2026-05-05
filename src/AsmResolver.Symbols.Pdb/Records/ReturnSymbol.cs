namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a return description symbol.
/// </summary>
public class ReturnSymbol : CodeViewSymbol
{
    /// <summary>
    /// Initializes an empty return symbol.
    /// </summary>
    protected ReturnSymbol()
    {
        Data = [];
    }

    /// <summary>
    /// Creates a new return symbol.
    /// </summary>
    /// <param name="flags">The generic flags.</param>
    /// <param name="style">The return style.</param>
    /// <param name="data">Any additional data following the style.</param>
    public ReturnSymbol(ushort flags, byte style, byte[] data)
    {
        Flags = flags;
        Style = style;
        Data = data;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.Return;

    /// <summary>
    /// Gets or sets the generic flags.
    /// </summary>
    public ushort Flags
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the return style.
    /// </summary>
    public byte Style
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets any additional data associated with the return.
    /// </summary>
    public byte[] Data
    {
        get;
        set;
    }

    /// <inheritdoc />
    public override string ToString() => $"S_RETURN (flags={Flags:X4}, style={Style:X2})";
}
