using AsmResolver.IO;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="PogoDataSymbol"/> that is read from a PDB image.
/// </summary>
public class SerializedPogoDataSymbol : PogoDataSymbol
{
    /// <summary>
    /// Reads a PGO data symbol from the provided input stream.
    /// </summary>
    /// <param name="reader">The input stream to read from.</param>
    public SerializedPogoDataSymbol(BinaryStreamReader reader)
    {
        Invocations = reader.ReadUInt32();
        DynamicCount = reader.ReadInt64();
        NumberOfInstructions = reader.ReadUInt32();
        StaticInstructionLiveCount = reader.ReadUInt32();
    }
}
