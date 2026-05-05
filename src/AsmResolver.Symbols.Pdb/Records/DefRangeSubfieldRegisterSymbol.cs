using System.Collections.Generic;

namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Defines a range of addresses in which an en-registered subfield of a symbol can be evaluated.
/// </summary>
public class DefRangeSubfieldRegisterSymbol : DefinitionRangeSymbol
{
    /// <summary>
    /// Initializes an empty def-range subfield register symbol.
    /// </summary>
    protected DefRangeSubfieldRegisterSymbol()
    {
    }

    /// <summary>
    /// Creates a new def-range subfield register symbol.
    /// </summary>
    /// <param name="register">The register the symbol is stored in.</param>
    /// <param name="offsetInParent">The offset of the subfield in the parent variable.</param>
    /// <param name="range">The address range in which the symbol is valid.</param>
    /// <param name="gaps">A collection of gaps within the range where the symbol is invalid.</param>
    public DefRangeSubfieldRegisterSymbol(ushort register, ushort offsetInParent, LocalAddressRange range, IEnumerable<LocalAddressGap> gaps)
        : base(range, gaps)
    {
        Register = register;
        OffsetInParent = offsetInParent;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.DefRangeSubFieldRegister;

    /// <summary>
    /// Gets or sets the register that stores the symbol.
    /// </summary>
    public ushort Register
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets a value indicating whether the symbol may have no user name on one of the control flow paths
    /// within the function.
    /// </summary>
    public bool IsMaybe
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the offset of the subfield within the parent variable.
    /// </summary>
    public ushort OffsetInParent
    {
        get;
        set;
    }

    /// <inheritdoc />
    public override string ToString() => $"S_DEFRANGE_SUBFIELD_REGISTER: {Range} (Gap Count: {Gaps.Count})";
}
