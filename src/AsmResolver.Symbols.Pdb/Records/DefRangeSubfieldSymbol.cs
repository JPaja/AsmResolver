using System.Collections.Generic;

namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Defines a range of addresses in which a subfield of a symbol can be evaluated.
/// </summary>
public class DefRangeSubfieldSymbol : DefinitionRangeSymbol
{
    /// <summary>
    /// Initializes an empty def-range subfield symbol.
    /// </summary>
    protected DefRangeSubfieldSymbol()
    {
    }

    /// <summary>
    /// Creates a new def-range subfield symbol.
    /// </summary>
    /// <param name="program">The DIA program to evaluate to get the value of the symbol.</param>
    /// <param name="offsetInParent">The offset of the subfield in the parent variable.</param>
    /// <param name="range">The address range in which the symbol is valid.</param>
    /// <param name="gaps">A collection of gaps within the range where the symbol is invalid.</param>
    public DefRangeSubfieldSymbol(uint program, uint offsetInParent, LocalAddressRange range, IEnumerable<LocalAddressGap> gaps)
        : base(range, gaps)
    {
        Program = program;
        OffsetInParent = offsetInParent;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.DefRangeSubField;

    /// <summary>
    /// Gets or sets the DIA program to evaluate to get the value of the symbol.
    /// </summary>
    public uint Program
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the offset of the subfield within the parent variable.
    /// </summary>
    public uint OffsetInParent
    {
        get;
        set;
    }

    /// <inheritdoc />
    public override string ToString() => $"S_DEFRANGE_SUBFIELD: {Range} (Gap Count: {Gaps.Count})";
}
