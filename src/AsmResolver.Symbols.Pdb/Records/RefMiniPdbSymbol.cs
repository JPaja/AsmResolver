namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a reference to a mini PDB symbol generated at link time.
/// </summary>
public partial class RefMiniPdbSymbol : CodeViewSymbol
{
    /// <summary>
    /// Initializes an empty mini PDB reference symbol.
    /// </summary>
    protected RefMiniPdbSymbol()
    {
    }

    /// <summary>
    /// Creates a new mini PDB reference symbol.
    /// </summary>
    /// <param name="name">The name of the referenced symbol.</param>
    /// <param name="isectCoffOrTypeIndex">The COFF section index or type index.</param>
    /// <param name="moduleIndex">The module index.</param>
    /// <param name="flags">The flags bitfield.</param>
    public RefMiniPdbSymbol(Utf8String name, uint isectCoffOrTypeIndex, ushort moduleIndex, ushort flags)
    {
        Name = name;
        IsectCoffOrTypeIndex = isectCoffOrTypeIndex;
        ModuleIndex = moduleIndex;
        Flags = flags;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.RefMiniPdb;

    /// <summary>
    /// Gets or sets the COFF section index or type index.
    /// </summary>
    public uint IsectCoffOrTypeIndex
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the module index.
    /// </summary>
    public ushort ModuleIndex
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the flags bitfield.
    /// </summary>
    public ushort Flags
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the name of the referenced symbol.
    /// </summary>
    [LazyProperty]
    public partial Utf8String? Name
    {
        get;
        set;
    }

    /// <summary>
    /// Obtains the name of the symbol.
    /// </summary>
    /// <returns>The name.</returns>
    /// <remarks>
    /// This method is called upon initialization of the <see cref="Name"/> property.
    /// </remarks>
    protected virtual Utf8String? GetName() => null;

    /// <inheritdoc />
    public override string ToString() => $"S_REF_MINIPDB: {Name}";
}
