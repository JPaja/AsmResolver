using AsmResolver.IO;
using AsmResolver.Symbols.Pdb.Leaves;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="VFTableSymbol"/> that is read from a PDB image.
/// </summary>
public class SerializedVFTableSymbol : VFTableSymbol
{
    private readonly PdbReaderContext _context;
    private readonly uint _rootTypeIndex;
    private readonly uint _pathTypeIndex;

    /// <summary>
    /// Reads a virtual function table symbol from the provided input stream.
    /// </summary>
    /// <param name="context">The reading context in which the symbol is situated in.</param>
    /// <param name="reader">The input stream to read from.</param>
    public SerializedVFTableSymbol(PdbReaderContext context, BinaryStreamReader reader)
    {
        _context = context;
        _rootTypeIndex = reader.ReadUInt32();
        _pathTypeIndex = reader.ReadUInt32();
        Offset = reader.ReadUInt32();
        SegmentIndex = reader.ReadUInt16();
    }

    /// <inheritdoc />
    protected override CodeViewTypeRecord? GetRootType()
    {
        return _context.ParentImage.TryGetLeafRecord(_rootTypeIndex, out CodeViewTypeRecord? type)
            ? type
            : _context.Parameters.ErrorListener.BadImageAndReturn<CodeViewTypeRecord>(
                $"VFTable symbol contains an invalid root type index {_rootTypeIndex:X8}.");
    }

    /// <inheritdoc />
    protected override CodeViewTypeRecord? GetPathType()
    {
        return _context.ParentImage.TryGetLeafRecord(_pathTypeIndex, out CodeViewTypeRecord? type)
            ? type
            : _context.Parameters.ErrorListener.BadImageAndReturn<CodeViewTypeRecord>(
                $"VFTable symbol contains an invalid path type index {_pathTypeIndex:X8}.");
    }
}
