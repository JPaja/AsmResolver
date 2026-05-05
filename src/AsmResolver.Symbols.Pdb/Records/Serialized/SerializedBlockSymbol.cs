using AsmResolver.IO;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="BlockSymbol"/> that is read from a PDB image.
/// </summary>
public class SerializedBlockSymbol : BlockSymbol
{
    private readonly BinaryStreamReader _nameReader;

    /// <summary>
    /// Reads a block symbol from the provided input stream.
    /// </summary>
    /// <param name="context">The reading context in which the symbol is situated in.</param>
    /// <param name="reader">The input stream to read from.</param>
    public SerializedBlockSymbol(PdbReaderContext context, BinaryStreamReader reader)
    {
        _ = reader.ReadUInt32(); // pParent
        _ = reader.ReadUInt32(); // pEnd

        Length = reader.ReadUInt32();
        Offset = reader.ReadUInt32();
        SegmentIndex = reader.ReadUInt16();

        _nameReader = reader;
    }

    /// <inheritdoc />
    protected override Utf8String GetName() => _nameReader.Fork().ReadUtf8String();
}
