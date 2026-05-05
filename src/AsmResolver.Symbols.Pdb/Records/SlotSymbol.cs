using AsmResolver.Symbols.Pdb.Leaves;

namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a local or parameter slot symbol for managed code.
/// </summary>
public partial class SlotSymbol : CodeViewSymbol, IVariableSymbol
{
    private readonly CodeViewSymbolType _symbolType;

    /// <summary>
    /// Initializes an empty slot symbol.
    /// </summary>
    protected SlotSymbol()
    {
        _symbolType = CodeViewSymbolType.LocalSlot;
    }

    /// <summary>
    /// Initializes a slot symbol with the specified symbol type.
    /// </summary>
    /// <param name="symbolType">The specific symbol type.</param>
    protected SlotSymbol(CodeViewSymbolType symbolType)
    {
        _symbolType = symbolType;
    }

    /// <summary>
    /// Creates a new slot symbol.
    /// </summary>
    /// <param name="name">The name of the slot.</param>
    /// <param name="variableType">The type of the variable.</param>
    /// <param name="slotIndex">The slot index.</param>
    /// <param name="symbolType">The specific symbol type.</param>
    public SlotSymbol(Utf8String name, CodeViewTypeRecord? variableType, uint slotIndex, CodeViewSymbolType symbolType = CodeViewSymbolType.LocalSlot)
    {
        Name = name;
        VariableType = variableType;
        SlotIndex = slotIndex;
        _symbolType = symbolType;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => _symbolType;

    /// <summary>
    /// Gets or sets the slot index.
    /// </summary>
    public uint SlotIndex
    {
        get;
        set;
    }

    /// <inheritdoc />
    [LazyProperty]
    public partial Utf8String? Name
    {
        get;
        set;
    }

    /// <inheritdoc />
    [LazyProperty]
    public partial CodeViewTypeRecord? VariableType
    {
        get;
        set;
    }

    /// <summary>
    /// Obtains the variable type.
    /// </summary>
    /// <returns>The type.</returns>
    /// <remarks>
    /// This method is called upon initialization of the <see cref="VariableType"/> property.
    /// </remarks>
    protected virtual CodeViewTypeRecord? GetVariableType() => null;

    /// <summary>
    /// Obtains the name of the slot.
    /// </summary>
    /// <returns>The name.</returns>
    /// <remarks>
    /// This method is called upon initialization of the <see cref="Name"/> property.
    /// </remarks>
    protected virtual Utf8String? GetName() => null;

    /// <inheritdoc />
    public override string ToString() => $"S_{CodeViewSymbolType.ToString().ToUpper()}: slot={SlotIndex} {VariableType} {Name}";
}
