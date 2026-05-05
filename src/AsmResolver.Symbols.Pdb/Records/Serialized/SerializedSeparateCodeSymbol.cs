using AsmResolver.IO;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="SeparateCodeSymbol"/> that is read from a PDB image.
/// </summary>
public class SerializedSeparateCodeSymbol : SeparateCodeSymbol
{
    /// <summary>
    /// Reads a separated code symbol from the provided input stream.
    /// </summary>
    /// <param name="context">The reading context in which the symbol is situated in.</param>
    /// <param name="reader">The input stream to read from.</param>
    public SerializedSeparateCodeSymbol(PdbReaderContext context, BinaryStreamReader reader)
    {
        _ = reader.ReadUInt32(); // pParent
        _ = reader.ReadUInt32(); // pEnd

        Length = reader.ReadUInt32();
        Flags = reader.ReadUInt32();
        Offset = reader.ReadUInt32();
        ParentOffset = reader.ReadUInt32();
        SectionIndex = reader.ReadUInt16();
        ParentSectionIndex = reader.ReadUInt16();
    }
}
