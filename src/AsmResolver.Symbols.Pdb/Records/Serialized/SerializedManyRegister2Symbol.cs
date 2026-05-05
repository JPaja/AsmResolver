using System.Collections.Generic;
using AsmResolver.IO;
using AsmResolver.Symbols.Pdb.Leaves;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="ManyRegister2Symbol"/> that is read from a PDB image.
/// </summary>
public class SerializedManyRegister2Symbol : ManyRegister2Symbol
{
    private readonly PdbReaderContext _context;
    private readonly uint _typeIndex;
    private readonly BinaryStreamReader _nameReader;

    /// <summary>
    /// Reads a many-register (16-bit) symbol from the provided input stream.
    /// </summary>
    /// <param name="context">The reading context in which the symbol is situated in.</param>
    /// <param name="reader">The input stream to read from.</param>
    /// <param name="symbolType">The specific symbol type.</param>
    public SerializedManyRegister2Symbol(PdbReaderContext context, BinaryStreamReader reader, CodeViewSymbolType symbolType)
        : base(symbolType)
    {
        _context = context;
        _typeIndex = reader.ReadUInt32();
        ushort count = reader.ReadUInt16();
        var registers = new List<ushort>(count);
        for (int i = 0; i < count; i++)
            registers.Add(reader.ReadUInt16());
        Registers = registers;
        _nameReader = reader;
    }

    /// <inheritdoc />
    protected override Utf8String GetName() => _nameReader.Fork().ReadUtf8String();

    /// <inheritdoc />
    protected override CodeViewTypeRecord? GetVariableType()
    {
        return _context.ParentImage.TryGetLeafRecord(_typeIndex, out CodeViewTypeRecord? type)
            ? type
            : _context.Parameters.ErrorListener.BadImageAndReturn<CodeViewTypeRecord>(
                $"Many-register symbol contains an invalid type index {_typeIndex:X8}.");
    }
}
