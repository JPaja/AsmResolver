using System;

namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents an OEM-defined symbol record.
/// </summary>
public class OemSymbol : CodeViewSymbol
{
    /// <summary>
    /// Initializes an empty OEM symbol.
    /// </summary>
    protected OemSymbol()
    {
        UserData = [];
    }

    /// <summary>
    /// Creates a new OEM symbol.
    /// </summary>
    /// <param name="oemId">The OEM identifier.</param>
    /// <param name="typeIndex">The type index.</param>
    /// <param name="userData">The OEM-specific user data.</param>
    public OemSymbol(Guid oemId, uint typeIndex, byte[] userData)
    {
        OemId = oemId;
        TypeIndex = typeIndex;
        UserData = userData;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.Oem;

    /// <summary>
    /// Gets or sets the OEM identifier (GUID).
    /// </summary>
    public Guid OemId
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the type index.
    /// </summary>
    public uint TypeIndex
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the OEM-specific user data.
    /// </summary>
    public byte[] UserData
    {
        get;
        set;
    }

    /// <inheritdoc />
    public override string ToString() => $"S_OEM: {OemId}";
}
