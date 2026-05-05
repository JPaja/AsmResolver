using AsmResolver.IO;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="ReturnSymbol"/> that is read from a PDB image.
/// </summary>
public class SerializedReturnSymbol : ReturnSymbol
{
    /// <summary>
    /// Reads a return symbol from the provided input stream.
    /// </summary>
    /// <param name="reader">The input stream to read from.</param>
    public SerializedReturnSymbol(BinaryStreamReader reader)
    {
        Flags = reader.ReadUInt16();
        Style = reader.ReadByte();
        Data = reader.ReadToEnd();
    }
}
