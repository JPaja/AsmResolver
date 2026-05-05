namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents an export symbol stored in a PDB symbol stream.
/// </summary>
public partial class ExportSymbol : CodeViewSymbol
{
    /// <summary>
    /// Initializes an empty export symbol.
    /// </summary>
    protected ExportSymbol()
    {
    }

    /// <summary>
    /// Creates a new export symbol.
    /// </summary>
    /// <param name="ordinal">The ordinal of the export.</param>
    /// <param name="flags">The export flags.</param>
    /// <param name="name">The name of the export.</param>
    public ExportSymbol(ushort ordinal, ushort flags, Utf8String name)
    {
        Ordinal = ordinal;
        Flags = flags;
        Name = name;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.Export;

    /// <summary>
    /// Gets or sets the ordinal of the export.
    /// </summary>
    public ushort Ordinal
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the export flags.
    /// </summary>
    public ushort Flags
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the name of the export.
    /// </summary>
    [LazyProperty]
    public partial Utf8String? Name
    {
        get;
        set;
    }

    /// <summary>
    /// Obtains the name of the export.
    /// </summary>
    /// <returns>The name.</returns>
    /// <remarks>
    /// This method is called upon initialization of the <see cref="Name"/> property.
    /// </remarks>
    protected virtual Utf8String? GetName() => null;

    /// <inheritdoc />
    public override string ToString() => $"S_EXPORT: {Name} (Ordinal: {Ordinal})";
}
