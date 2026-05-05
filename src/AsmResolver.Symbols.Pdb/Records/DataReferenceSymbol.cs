namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a data reference symbol stored in a PDB symbol stream.
/// </summary>
public partial class DataReferenceSymbol : CodeViewSymbol
{
    private readonly CodeViewSymbolType _symbolType;

    /// <summary>
    /// Initializes a new empty symbol.
    /// </summary>
    /// <param name="symbolType">The symbol type to use.</param>
    protected DataReferenceSymbol(CodeViewSymbolType symbolType)
    {
        _symbolType = symbolType;
    }

    /// <summary>
    /// Creates a new data reference symbol.
    /// </summary>
    /// <param name="checksum">The checksum of the referenced symbol name.</param>
    /// <param name="offset">The offset of the symbol record.</param>
    /// <param name="module">Index of the module that contains this record.</param>
    /// <param name="name">The name of the symbol.</param>
    /// <param name="symbolType">The symbol type to use.</param>
    public DataReferenceSymbol(uint checksum, uint offset, ushort module, Utf8String name, CodeViewSymbolType symbolType)
    {
        Checksum = checksum;
        Offset = offset;
        Module = module;
        Name = name;
        _symbolType = symbolType;
    }

    /// <inheritdoc/>
    public override CodeViewSymbolType CodeViewSymbolType => _symbolType;

    /// <summary>
    /// Gets the checksum of the referenced symbol name. The checksum used is the
    /// one specified in the header of the global symbols stream or static symbols stream.
    /// </summary>
    public uint Checksum
    {
        get;
        set;
    }

    /// <summary>
    /// Gets the offset of the symbol record from the beginning of the
    /// $$SYMBOL table for the module.
    /// </summary>
    public uint Offset
    {
        get;
        set;
    }

    /// <summary>
    /// Index of the module that contains this record.
    /// </summary>
    public ushort Module
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the name of the symbol.
    /// </summary>
    [LazyProperty]
    public partial Utf8String Name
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
    protected virtual Utf8String GetName() => Utf8String.Empty;

    /// <inheritdoc />
    public override string ToString() => $"{CodeViewSymbolType}: [{Module:X4}:{Offset:X8}] {Name}";
}
