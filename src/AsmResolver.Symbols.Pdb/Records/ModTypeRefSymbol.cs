namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a module type reference symbol generated at link time.
/// </summary>
public class ModTypeRefSymbol : CodeViewSymbol
{
    /// <summary>
    /// Initializes an empty module type reference symbol.
    /// </summary>
    protected ModTypeRefSymbol()
    {
    }

    /// <summary>
    /// Creates a new module type reference symbol.
    /// </summary>
    /// <param name="flags">The flags bitfield.</param>
    /// <param name="word0">The first word value.</param>
    /// <param name="word1">The second word value.</param>
    public ModTypeRefSymbol(uint flags, ushort word0, ushort word1)
    {
        Flags = flags;
        Word0 = word0;
        Word1 = word1;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.ModTypeRef;

    /// <summary>
    /// Gets or sets the flags bitfield.
    /// </summary>
    public uint Flags
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the first word value.
    /// </summary>
    public ushort Word0
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the second word value.
    /// </summary>
    public ushort Word1
    {
        get;
        set;
    }

    /// <inheritdoc />
    public override string ToString() => $"S_MOD_TYPEREF (flags={Flags:X8})";
}
