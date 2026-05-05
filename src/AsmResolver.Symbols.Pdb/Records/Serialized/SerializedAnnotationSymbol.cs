using System.Collections.Generic;
using AsmResolver.IO;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="AnnotationSymbol"/> that is read from a PDB image.
/// </summary>
public class SerializedAnnotationSymbol : AnnotationSymbol
{
    private readonly ushort _count;
    private readonly BinaryStreamReader _stringsReader;

    /// <summary>
    /// Reads an annotation symbol from the provided input stream.
    /// </summary>
    /// <param name="reader">The input stream to read from.</param>
    public SerializedAnnotationSymbol(BinaryStreamReader reader)
    {
        Offset = reader.ReadUInt32();
        Segment = reader.ReadUInt16();
        _count = reader.ReadUInt16();
        _stringsReader = reader;
    }

    /// <inheritdoc />
    protected override IList<Utf8String> GetStrings()
    {
        var result = new List<Utf8String>();

        var reader = _stringsReader.Fork();
        for (int i = 0; i < _count && reader.CanRead(1); i++)
            result.Add(reader.ReadUtf8String());

        return result;
    }
}
