using AsmResolver.IO;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="RefMiniPdbSymbol"/> that is read from a PDB image.
/// </summary>
public class SerializedRefMiniPdbSymbol : RefMiniPdbSymbol
{
    private readonly BinaryStreamReader _nameReader;

    /// <summary>
    /// Reads a mini PDB reference symbol from the provided input stream.
    /// </summary>
    /// <param name="reader">The input stream to read from.</param>
    public SerializedRefMiniPdbSymbol(BinaryStreamReader reader)
    {
        IsectCoffOrTypeIndex = reader.ReadUInt32();
        ModuleIndex = reader.ReadUInt16();
        Flags = reader.ReadUInt16();
        _nameReader = reader;
    }

    /// <inheritdoc />
    protected override Utf8String GetName() => _nameReader.Fork().ReadUtf8String();
}
