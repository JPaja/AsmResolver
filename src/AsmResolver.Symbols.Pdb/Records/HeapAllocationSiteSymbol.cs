using AsmResolver.Symbols.Pdb.Leaves;

namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a heap allocation site symbol stored in a PDB symbol stream.
/// </summary>
public partial class HeapAllocationSiteSymbol : CodeViewSymbol
{
    /// <summary>
    /// Initializes an empty heap allocation site symbol.
    /// </summary>
    protected HeapAllocationSiteSymbol()
    {
    }

    /// <summary>
    /// Creates a new heap allocation site symbol.
    /// </summary>
    /// <param name="sectionIndex">The index of the section the allocation resides in.</param>
    /// <param name="offset">The offset within the section.</param>
    /// <param name="instructionLength">The length of the heap allocation call instruction.</param>
    /// <param name="type">The type describing the allocated object.</param>
    public HeapAllocationSiteSymbol(ushort sectionIndex, int offset, ushort instructionLength, CodeViewTypeRecord? type)
    {
        SectionIndex = sectionIndex;
        Offset = offset;
        InstructionLength = instructionLength;
        Type = type;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.HeapAllocSite;

    /// <summary>
    /// Gets or sets the offset within the section the allocation resides at.
    /// </summary>
    public int Offset
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the index of the section the allocation resides in.
    /// </summary>
    public ushort SectionIndex
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the length of the heap allocation call instruction.
    /// </summary>
    public ushort InstructionLength
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the type describing the allocated object.
    /// </summary>
    [LazyProperty]
    public partial CodeViewTypeRecord? Type
    {
        get;
        set;
    }

    /// <summary>
    /// Obtains the type of the heap allocation site.
    /// </summary>
    /// <returns>The type.</returns>
    /// <remarks>
    /// This method is called upon initialization of the <see cref="Type"/> property.
    /// </remarks>
    protected virtual new CodeViewTypeRecord? GetType() => null;

    /// <inheritdoc />
    public override string ToString() => $"S_HEAPALLOCSITE: [{SectionIndex:X4}:{Offset:X8}] {Type}";
}
