using AsmResolver.Symbols.Pdb.Leaves;

namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a virtual function table symbol stored in a PDB symbol stream.
/// </summary>
public partial class VFTableSymbol : CodeViewSymbol
{
    /// <summary>
    /// Initializes an empty virtual function table symbol.
    /// </summary>
    protected VFTableSymbol()
    {
    }

    /// <summary>
    /// Creates a new virtual function table symbol.
    /// </summary>
    /// <param name="rootType">The type of the class that contains the virtual function table.</param>
    /// <param name="pathType">The type of the base class path.</param>
    /// <param name="offset">The offset within the segment.</param>
    /// <param name="segmentIndex">The segment index.</param>
    public VFTableSymbol(CodeViewTypeRecord rootType, CodeViewTypeRecord pathType, uint offset, ushort segmentIndex)
    {
        RootType = rootType;
        PathType = pathType;
        Offset = offset;
        SegmentIndex = segmentIndex;
    }

    /// <inheritdoc/>
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.VFTable32;

    /// <summary>
    /// Gets or sets the type index of the class containing the virtual function table.
    /// </summary>
    [LazyProperty]
    public partial CodeViewTypeRecord? RootType
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the type index of the base class path.
    /// </summary>
    [LazyProperty]
    public partial CodeViewTypeRecord? PathType
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the offset within the segment.
    /// </summary>
    public uint Offset
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the segment index.
    /// </summary>
    public ushort SegmentIndex
    {
        get;
        set;
    }

    /// <summary>
    /// Obtains the root type of the virtual function table.
    /// </summary>
    /// <returns>The type.</returns>
    /// <remarks>
    /// This method is called upon initialization of the <see cref="RootType"/> property.
    /// </remarks>
    protected virtual CodeViewTypeRecord? GetRootType() => null;

    /// <summary>
    /// Obtains the path type of the virtual function table.
    /// </summary>
    /// <returns>The type.</returns>
    /// <remarks>
    /// This method is called upon initialization of the <see cref="PathType"/> property.
    /// </remarks>
    protected virtual CodeViewTypeRecord? GetPathType() => null;

    /// <inheritdoc />
    public override string ToString() =>
        $"S_VFTABLE32: [{SegmentIndex:X4}:{Offset:X8}] Root={RootType} Path={PathType}";
}
