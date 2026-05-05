using AsmResolver.IO;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="StartSearchSymbol"/> that is read from a PDB image.
/// </summary>
public class SerializedStartSearchSymbol : StartSearchSymbol
{
    /// <summary>
    /// Reads a start search symbol from the provided input stream.
    /// </summary>
    /// <param name="reader">The input stream to read from.</param>
    public SerializedStartSearchSymbol(BinaryStreamReader reader)
    {
        SymbolOffset = reader.ReadUInt32();
        Segment = reader.ReadUInt16();
    }
}
