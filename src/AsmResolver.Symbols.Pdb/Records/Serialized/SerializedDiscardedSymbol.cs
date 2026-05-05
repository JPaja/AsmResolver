using AsmResolver.IO;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="DiscardedSymbol"/> that is read from a PDB image.
/// </summary>
public class SerializedDiscardedSymbol : DiscardedSymbol
{
    /// <summary>
    /// Reads a discarded symbol from the provided input stream.
    /// </summary>
    /// <param name="reader">The input stream to read from.</param>
    public SerializedDiscardedSymbol(BinaryStreamReader reader)
    {
        Flags = reader.ReadUInt32();
        FileId = reader.ReadUInt32();
        LineNumber = reader.ReadUInt32();
        Data = reader.ReadToEnd();
    }
}
