using System.Collections.Generic;
using AsmResolver.Symbols.Pdb.Leaves;

namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a symbol stored across multiple registers (16-bit register indices).
/// </summary>
public partial class ManyRegister2Symbol : CodeViewSymbol, IVariableSymbol
{
    private readonly CodeViewSymbolType _symbolType;

    /// <summary>
    /// Initializes an empty many-register symbol.
    /// </summary>
    protected ManyRegister2Symbol()
    {
        _symbolType = CodeViewSymbolType.ManyReg2;
        Registers = new List<ushort>();
    }

    /// <summary>
    /// Initializes a many-register symbol with the specified symbol type.
    /// </summary>
    /// <param name="symbolType">The specific symbol type.</param>
    protected ManyRegister2Symbol(CodeViewSymbolType symbolType)
    {
        _symbolType = symbolType;
        Registers = new List<ushort>();
    }

    /// <summary>
    /// Creates a new many-register symbol.
    /// </summary>
    /// <param name="name">The name of the variable.</param>
    /// <param name="variableType">The type of the variable.</param>
    /// <param name="registers">The register indices.</param>
    /// <param name="symbolType">The specific symbol type.</param>
    public ManyRegister2Symbol(Utf8String name, CodeViewTypeRecord? variableType, IList<ushort> registers, CodeViewSymbolType symbolType = CodeViewSymbolType.ManyReg2)
    {
        Name = name;
        VariableType = variableType;
        Registers = registers;
        _symbolType = symbolType;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => _symbolType;

    /// <summary>
    /// Gets or sets the list of register indices.
    /// </summary>
    public IList<ushort> Registers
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
    /// Obtains the name.
    /// </summary>
    /// <returns>The name.</returns>
    /// <remarks>
    /// This method is called upon initialization of the <see cref="Name"/> property.
    /// </remarks>
    protected virtual Utf8String? GetName() => null;

    /// <inheritdoc />
    public override string ToString() => $"S_{CodeViewSymbolType.ToString().ToUpper()}: {VariableType} {Name}";
}
