using System.Collections.Generic;
using AsmResolver.IO;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="DefRangeSubfieldSymbol"/> that is read from a PDB image.
/// </summary>
public class SerializedDefRangeSubfieldSymbol : DefRangeSubfieldSymbol
{
    private readonly BinaryStreamReader _gapsReader;

    /// <summary>
    /// Reads a def-range subfield symbol from the provided input stream.
    /// </summary>
    /// <param name="reader">The input stream to read from.</param>
    public SerializedDefRangeSubfieldSymbol(BinaryStreamReader reader)
    {
        Program = reader.ReadUInt32();
        OffsetInParent = reader.ReadUInt32();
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
