using System.Collections.Generic;

namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Defines a single range of addresses in which a symbol can be evaluated.
/// </summary>
public class DefRangeSymbol : DefinitionRangeSymbol
{
    /// <summary>
    /// Initializes an empty def-range symbol.
    /// </summary>
    protected DefRangeSymbol()
    {
    }

    /// <summary>
    /// Creates a new def-range symbol.
    /// </summary>
    /// <param name="program">The DIA program to evaluate to get the value of the symbol.</param>
    /// <param name="range">The address range in which the symbol is valid.</param>
    /// <param name="gaps">A collection of gaps within the range where the symbol is invalid.</param>
    public DefRangeSymbol(uint program, LocalAddressRange range, IEnumerable<LocalAddressGap> gaps)
        : base(range, gaps)
    {
        Program = program;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.DefRange;

    /// <summary>
    /// Gets or sets the DIA program to evaluate to get the value of the symbol.
    /// </summary>
    public uint Program
    {
        get;
        set;
    }

    /// <inheritdoc />
    public override string ToString() => $"S_DEFRANGE: {Range} (Gap Count: {Gaps.Count})";
}
