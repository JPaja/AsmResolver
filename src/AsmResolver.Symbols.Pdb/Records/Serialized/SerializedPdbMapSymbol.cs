using AsmResolver.IO;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="PdbMapSymbol"/> that is read from a PDB image.
/// </summary>
public class SerializedPdbMapSymbol : PdbMapSymbol
{
    private readonly BinaryStreamReader _sourceReader;
    private readonly BinaryStreamReader _targetReader;

    /// <summary>
    /// Reads a PDB map symbol from the provided input stream.
    /// </summary>
    /// <param name="reader">The input stream to read from.</param>
    public SerializedPdbMapSymbol(BinaryStreamReader reader)
    {
        _sourceReader = reader;
        // Advance past source string to reach target string
        reader.ReadUtf8String();
        _targetReader = reader;
    }

    /// <inheritdoc />
    protected override Utf8String GetSourcePath() => _sourceReader.Fork().ReadUtf8String();

    /// <inheritdoc />
    protected override Utf8String GetTargetPath() => _targetReader.Fork().ReadUtf8String();
}
