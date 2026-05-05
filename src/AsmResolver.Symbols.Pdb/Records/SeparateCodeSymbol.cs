using System.Collections.Generic;
using System.Threading;

namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a separated code symbol (S_SEPCODE) that defines a scope for code separated from its parent.
/// </summary>
public class SeparateCodeSymbol : CodeViewSymbol, IScopeCodeViewSymbol
{
    private IList<ICodeViewSymbol>? _symbols;

    /// <summary>
    /// Initializes an empty separated code symbol.
    /// </summary>
    protected SeparateCodeSymbol()
    {
    }

    /// <summary>
    /// Creates a new separated code symbol.
    /// </summary>
    /// <param name="length">The code length.</param>
    public SeparateCodeSymbol(uint length)
    {
        Length = length;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.SepCode;

    /// <inheritdoc />
    public IList<ICodeViewSymbol> Symbols
    {
        get
        {
            if (_symbols is null)
                Interlocked.CompareExchange(ref _symbols, GetSymbols(), null);
            return _symbols;
        }
    }

    /// <summary>
    /// Gets or sets the code length.
    /// </summary>
    public uint Length
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the flags associated with this separated code symbol.
    /// </summary>
    public uint Flags
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the offset within the section where the separated code starts.
    /// </summary>
    public uint Offset
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the offset of the parent code.
    /// </summary>
    public uint ParentOffset
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the section index in which the separated code is defined.
    /// </summary>
    public ushort SectionIndex
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the section index of the parent code.
    /// </summary>
    public ushort ParentSectionIndex
    {
        get;
        set;
    }

    /// <summary>
    /// Obtains the sub-symbols defined in this separated code scope.
    /// </summary>
    /// <returns>The symbols.</returns>
    /// <remarks>
    /// This method is called upon initialization of the <see cref="Symbols"/> property.
    /// </remarks>
    protected virtual IList<ICodeViewSymbol> GetSymbols() => new List<ICodeViewSymbol>();

    /// <inheritdoc />
    public override string ToString() =>
        $"S_SEPCODE: [{SectionIndex:X4}:{Offset:X8}] Length={Length:X8}";
}
