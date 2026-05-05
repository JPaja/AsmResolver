namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a discarded symbol record, used by LINK /OPT:REF.
/// </summary>
public class DiscardedSymbol : CodeViewSymbol
{
    /// <summary>
    /// Initializes an empty discarded symbol.
    /// </summary>
    protected DiscardedSymbol()
    {
    }

    /// <summary>
    /// Creates a new discarded symbol.
    /// </summary>
    /// <param name="flags">The flags associated with the discarded symbol.</param>
    /// <param name="fileId">The file identifier.</param>
    /// <param name="lineNumber">The line number.</param>
    /// <param name="data">The original record bytes.</param>
    public DiscardedSymbol(uint flags, uint fileId, uint lineNumber, byte[] data)
    {
        Flags = flags;
        FileId = fileId;
        LineNumber = lineNumber;
        Data = data;
    }

    /// <inheritdoc/>
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.Discarded;

    /// <summary>
    /// Gets or sets the flags associated with the discarded symbol.
    /// The low 8 bits contain the discard reason.
    /// </summary>
    public uint Flags
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the file identifier.
    /// </summary>
    public uint FileId
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the line number.
    /// </summary>
    public uint LineNumber
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the remaining original record bytes.
    /// </summary>
    public byte[] Data
    {
        get;
        set;
    } = [];

    /// <inheritdoc />
    public override string ToString() => $"S_DISCARDED: FileId={FileId:X8} Line={LineNumber} Flags={Flags:X8}";
}
