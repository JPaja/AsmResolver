namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a profile-guided optimization (PGO) data symbol stored in a PDB symbol stream.
/// </summary>
public class PogoDataSymbol : CodeViewSymbol
{
    /// <summary>
    /// Initializes an empty PGO data symbol.
    /// </summary>
    protected PogoDataSymbol()
    {
    }

    /// <summary>
    /// Creates a new PGO data symbol.
    /// </summary>
    /// <param name="invocations">The number of times the function was invoked.</param>
    /// <param name="dynamicCount">The dynamic instruction count.</param>
    /// <param name="numberOfInstructions">The number of instructions in the function.</param>
    /// <param name="staticInstructionLiveCount">The static instruction live count.</param>
    public PogoDataSymbol(uint invocations, long dynamicCount, uint numberOfInstructions, uint staticInstructionLiveCount)
    {
        Invocations = invocations;
        DynamicCount = dynamicCount;
        NumberOfInstructions = numberOfInstructions;
        StaticInstructionLiveCount = staticInstructionLiveCount;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.PogoData;

    /// <summary>
    /// Gets or sets the number of times the function was invoked.
    /// </summary>
    public uint Invocations
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the dynamic instruction count.
    /// </summary>
    public long DynamicCount
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the number of instructions in the function.
    /// </summary>
    public uint NumberOfInstructions
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the static instruction live count.
    /// </summary>
    public uint StaticInstructionLiveCount
    {
        get;
        set;
    }

    /// <inheritdoc />
    public override string ToString() => $"S_POGODATA: Invocations: {Invocations}, Instructions: {NumberOfInstructions}";
}
