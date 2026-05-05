namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a PDB map symbol containing source and target path mappings.
/// </summary>
public partial class PdbMapSymbol : CodeViewSymbol
{
    /// <summary>
    /// Initializes an empty PDB map symbol.
    /// </summary>
    protected PdbMapSymbol()
    {
    }

    /// <summary>
    /// Creates a new PDB map symbol.
    /// </summary>
    /// <param name="sourcePath">The source path.</param>
    /// <param name="targetPath">The target path.</param>
    public PdbMapSymbol(Utf8String sourcePath, Utf8String targetPath)
    {
        SourcePath = sourcePath;
        TargetPath = targetPath;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.PdbMap;

    /// <summary>
    /// Gets or sets the source path.
    /// </summary>
    [LazyProperty]
    public partial Utf8String? SourcePath
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the target path.
    /// </summary>
    [LazyProperty]
    public partial Utf8String? TargetPath
    {
        get;
        set;
    }

    /// <summary>
    /// Obtains the source path.
    /// </summary>
    /// <returns>The source path.</returns>
    /// <remarks>
    /// This method is called upon initialization of the <see cref="SourcePath"/> property.
    /// </remarks>
    protected virtual Utf8String? GetSourcePath() => null;

    /// <summary>
    /// Obtains the target path.
    /// </summary>
    /// <returns>The target path.</returns>
    /// <remarks>
    /// This method is called upon initialization of the <see cref="TargetPath"/> property.
    /// </remarks>
    protected virtual Utf8String? GetTargetPath() => null;

    /// <inheritdoc />
    public override string ToString() => $"S_PDBMAP: {SourcePath} -> {TargetPath}";
}
