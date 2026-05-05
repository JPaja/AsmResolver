using AsmResolver.IO;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="DataReferenceSymbol"/> that is read from a PDB image.
/// </summary>
public class SerializedDataReferenceSymbol : DataReferenceSymbol
{
    private readonly BinaryStreamReader _nameReader;

    /// <summary>
    /// Reads a data reference symbol from the provided input stream.
    /// </summary>
    /// <param name="reader">The input stream to read from.</param>
    /// <param name="symbolType">The symbol type to use.</param>
    public SerializedDataReferenceSymbol(BinaryStreamReader reader, CodeViewSymbolType symbolType) : base(symbolType)
    {
        Checksum = reader.ReadUInt32();
        Offset = reader.ReadUInt32();
        Module = reader.ReadUInt16();
        _nameReader = reader;
    }

    /// <inheritdoc />
    protected override Utf8String GetName() => _nameReader.Fork().ReadUtf8String();
}
