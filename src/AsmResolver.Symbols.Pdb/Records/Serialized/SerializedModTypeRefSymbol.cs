using AsmResolver.IO;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="ModTypeRefSymbol"/> that is read from a PDB image.
/// </summary>
public class SerializedModTypeRefSymbol : ModTypeRefSymbol
{
    /// <summary>
    /// Reads a module type reference symbol from the provided input stream.
    /// </summary>
    /// <param name="reader">The input stream to read from.</param>
    public SerializedModTypeRefSymbol(BinaryStreamReader reader)
    {
        Flags = reader.ReadUInt32();
        Word0 = reader.ReadUInt16();
        Word1 = reader.ReadUInt16();
    }
}
