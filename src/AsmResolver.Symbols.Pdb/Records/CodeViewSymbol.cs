using AsmResolver.IO;
using AsmResolver.Symbols.Pdb.Records.Serialized;
using static AsmResolver.Symbols.Pdb.Records.CodeViewSymbolType;

namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a single symbol record within the symbol record stream of a PDB file.
/// </summary>
public abstract class CodeViewSymbol : ICodeViewSymbol
{
    /// <summary>
    /// Gets the type of symbol this record encodes.
    /// </summary>
    public abstract CodeViewSymbolType CodeViewSymbolType
    {
        get;
    }

    /// <summary>
    /// Reads a single symbol record from the input stream.
    /// </summary>
    /// <param name="context">The reading context in which the symbol is situated in.</param>
    /// <param name="reader">The input stream.</param>
    /// <returns>The read symbol.</returns>
    public static CodeViewSymbol FromReader(PdbReaderContext context, ref BinaryStreamReader reader)
    {
        ushort length = reader.ReadUInt16();
        var type = (CodeViewSymbolType) reader.ReadUInt16();
        var dataReader = reader.ForkRelative(reader.RelativeOffset, (uint) (length - 2));
        reader.Offset += (ulong) (length - 2);

        return type switch
        {
            Annotation => new SerializedAnnotationSymbol(dataReader),
            BPRel32 => new SerializedBasePointerRelativeSymbol(context, dataReader),
            BuildInfo => new SerializedBuildInfoSymbol(context, dataReader),
            CallSiteInfo => new SerializedCallSiteSymbol(context, dataReader),
            Callees => new SerializedFunctionListSymbol(context, dataReader, false),
            Callers => new SerializedFunctionListSymbol(context, dataReader, true),
            Inlinees => new SerializedFunctionListSymbol(context, dataReader, false),
            CoffGroup => new SerializedCoffGroup(dataReader),
            Compile2 => new SerializedCompile2Symbol(dataReader),
            Compile3 => new SerializedCompile3Symbol(dataReader),
            Constant => new SerializedConstantSymbol(context, dataReader),
            CobolUdt => new SerializedUserDefinedTypeSymbol(context, dataReader, true),
            DataRef => new SerializedDataReferenceSymbol(dataReader, DataRef),
            DefRange => new SerializedDefRangeSymbol(dataReader),
            DefRangeFramePointerRel => new SerializedFramePointerRangeSymbol(dataReader, false),
            DefRangeFramePointerRelFullScope => new SerializedFramePointerRangeSymbol(dataReader, true),
            DefRangeRegister => new SerializedRegisterRangeSymbol(dataReader),
            DefRangeRegisterRel => new SerializedRegisterRelativeRangeSymbol(dataReader),
            DefRangeSubField => new SerializedDefRangeSubfieldSymbol(dataReader),
            DefRangeSubFieldRegister => new SerializedDefRangeSubfieldRegisterSymbol(dataReader),
            Discarded => new SerializedDiscardedSymbol(dataReader),
            EnvBlock => new SerializedEnvironmentBlockSymbol(dataReader),
            Export => new SerializedExportSymbol(dataReader),
            FileStatic => new SerializedFileStaticSymbol(context, dataReader),
            FrameCookie => new SerializedFrameCookieSymbol(dataReader),
            FrameProc => new SerializedFrameProcedureSymbol(dataReader),
            GData32 => new SerializedDataSymbol(context, dataReader, true),
            GManData => new SerializedDataSymbol(context, dataReader, true, true),
            GProc32 => new SerializedProcedureSymbol(context, dataReader, true, false),
            GProc32Id => new SerializedProcedureSymbol(context, dataReader, true, true),
            HeapAllocSite => new SerializedHeapAllocationSiteSymbol(context, dataReader),
            Block32 => new SerializedBlockSymbol(context, dataReader),
            InlineSite => new SerializedInlineSiteSymbol(context, dataReader),
            InlineSite2 => new SerializedInlineSite2Symbol(context, dataReader),
            Label32 => new SerializedLabelSymbol(dataReader),
            Local => new SerializedLocalSymbol(context, dataReader),
            LData32 => new SerializedDataSymbol(context, dataReader, false),
            LManData => new SerializedDataSymbol(context, dataReader, false, true),
            LProc32 => new SerializedProcedureSymbol(context, dataReader, false, false),
            LProc32Id => new SerializedProcedureSymbol(context, dataReader, false, true),
            LProcRef => new SerializedProcedureReferenceSymbol(dataReader, true),
            ManConstant => new SerializedConstantSymbol(context, dataReader, true),
            ObjName => new SerializedObjectNameSymbol(dataReader),
            PogoData => new SerializedPogoDataSymbol(dataReader),
            ProcRef => new SerializedProcedureReferenceSymbol(dataReader, false),
            Pub32 => new SerializedPublicSymbol(dataReader),
            Register => new SerializedRegisterSymbol(context, dataReader),
            RegRel32 => new SerializedRegisterRelativeSymbol(context, dataReader),
            Section => new SerializedSectionSymbol(dataReader),
            SepCode => new SerializedSeparateCodeSymbol(context, dataReader),
            Thunk32 => new SerializedThunkSymbol(context, dataReader),
            TokenRef => new SerializedDataReferenceSymbol(dataReader, TokenRef),
            AnnotationRef => new SerializedDataReferenceSymbol(dataReader, AnnotationRef),
            Udt => new SerializedUserDefinedTypeSymbol(context, dataReader),
            UNamespace => new SerializedUsingNamespaceSymbol(dataReader),
            GThread32 => new SerializedThreadStorageSymbol(context, dataReader, true),
            LThread32 => new SerializedThreadStorageSymbol(context, dataReader, false),
            Trampoline => new SerializedTrampolineSymbol(dataReader),
            VFTable32 => new SerializedVFTableSymbol(context, dataReader),

            // Simple/legacy symbols
            SSearch => new SerializedStartSearchSymbol(dataReader),
            Skip => new SkipSymbol(dataReader.ReadToEnd()),
            EndArg => new EndArgSymbol(),
            Return => new SerializedReturnSymbol(dataReader),
            EntryThis => new EntryThisSymbol(),
            Align => new AlignSymbol(dataReader.ReadToEnd()),
            Oem => new SerializedOemSymbol(dataReader),
            CexModel32 => new ChangeExecutionModelSymbol(dataReader.ReadToEnd()),
            SLink32 => new StaticLinkSymbol(dataReader.ReadToEnd()),

            // Managed code symbols
            ManFrameRel => new SerializedBasePointerRelativeSymbol(context, dataReader, true),
            ManRegister => new SerializedRegisterSymbol(context, dataReader, true),
            ManRegRel => new SerializedRegisterRelativeSymbol(context, dataReader, true),
            GManProc => new SerializedProcedureSymbol(context, dataReader, true, false, true),
            LManProc => new SerializedProcedureSymbol(context, dataReader, false, false, true),

            // Slot symbols
            LocalSlot => new SerializedSlotSymbol(context, dataReader, LocalSlot),
            ParamSlot => new SerializedSlotSymbol(context, dataReader, ParamSlot),
            ManSlot => new SerializedSlotSymbol(context, dataReader, ManSlot),

            // Many-register symbols
            ManyReg => new SerializedManyRegisterSymbol(context, dataReader, ManyReg),
            ManManyReg => new SerializedManyRegisterSymbol(context, dataReader, ManManyReg),
            ManyReg2 => new SerializedManyRegister2Symbol(context, dataReader, ManyReg2),
            ManManyReg2 => new SerializedManyRegister2Symbol(context, dataReader, ManManyReg2),

            // With32 (lexical scope, same layout as Block32)
            With32 => new SerializedBlockSymbol(context, dataReader, true),

            // Link-time generated symbols
            ModTypeRef => new SerializedModTypeRefSymbol(dataReader),
            RefMiniPdb => new SerializedRefMiniPdbSymbol(dataReader),
            PdbMap => new SerializedPdbMapSymbol(dataReader),

            _ => new UnknownSymbol(type, dataReader.ReadToEnd())
        };
    }

    /// <inheritdoc />
    public override string ToString() => $"S_{CodeViewSymbolType.ToString().ToUpper()}";
}
