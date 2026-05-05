using System;
using AsmResolver.IO;

namespace AsmResolver.Symbols.Pdb.Records.Serialized;

/// <summary>
/// Represents a lazily initialized implementation of <see cref="OemSymbol"/> that is read from a PDB image.
/// </summary>
public class SerializedOemSymbol : OemSymbol
{
    /// <summary>
    /// Reads an OEM symbol from the provided input stream.
    /// </summary>
    /// <param name="reader">The input stream to read from.</param>
    public SerializedOemSymbol(BinaryStreamReader reader)
    {
        byte[] guidBytes = new byte[16];
        reader.ReadBytes(guidBytes, 0, 16);
        OemId = new Guid(guidBytes);
        TypeIndex = reader.ReadUInt32();
        UserData = reader.ReadToEnd();
    }
}
