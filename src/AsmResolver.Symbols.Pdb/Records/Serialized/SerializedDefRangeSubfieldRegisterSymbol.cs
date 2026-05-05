using System.Collections.Generic;
using AsmResolver.IO;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="DefRangeSubfieldRegisterSymbol"/> that is read from a PDB image.
/// </summary>
public class SerializedDefRangeSubfieldRegisterSymbol : DefRangeSubfieldRegisterSymbol
{
    private readonly BinaryStreamReader _gapsReader;

    /// <summary>
    /// Reads a def-range subfield register symbol from the provided input stream.
    /// </summary>
    /// <param name="reader">The input stream to read from.</param>
    public SerializedDefRangeSubfieldRegisterSymbol(BinaryStreamReader reader)
    {
        Register = reader.ReadUInt16();

        ushort attributes = reader.ReadUInt16();
        IsMaybe = (attributes & 1) != 0;

        uint offsetField = reader.ReadUInt32();
        OffsetInParent = (ushort)(offsetField & 0xFFF);

        Range = LocalAddressRange.FromReader(ref reader);
        _gapsReader = reader;
    }

    /// <inheritdoc />
    protected override IList<LocalAddressGap> GetGaps()
    {
        var result = new List<LocalAddressGap>();

        var reader = _gapsReader.Fork();
        while (reader.CanRead(LocalAddressGap.Size))
            result.Add(LocalAddressGap.FromReader(ref reader));

        return result;
    }
}
