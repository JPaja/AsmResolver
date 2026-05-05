using System.Collections.Generic;
using System.Threading;

namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents a block symbol (S_BLOCK32) that defines a lexical scope in a PDB file.
/// </summary>
public partial class BlockSymbol : CodeViewSymbol, IScopeCodeViewSymbol
{
    private IList<ICodeViewSymbol>? _symbols;

    /// <summary>
    /// Initializes an empty block symbol.
    /// </summary>
    protected BlockSymbol()
    {
    }

    /// <summary>
    /// Creates a new block symbol with the provided name.
    /// </summary>
    /// <param name="name">The name of the block.</param>
    public BlockSymbol(Utf8String name)
    {
        Name = name;
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => IsWithScope
        ? CodeViewSymbolType.With32
        : CodeViewSymbolType.Block32;

    /// <summary>
    /// Gets or sets a value indicating whether this is a <c>with</c> scope symbol (S_WITH32) rather than a block symbol.
    /// </summary>
    public bool IsWithScope
    {
        get;
        set;
    }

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
    /// Gets or sets the code length of the block.
    /// </summary>
    public uint Length
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the offset within the segment where the block starts.
    /// </summary>
    public uint Offset
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the segment index in which the block is defined.
    /// </summary>
    public ushort SegmentIndex
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the name of the block.
    /// </summary>
    [LazyProperty]
    public partial Utf8String? Name
    {
        get;
        set;
    }

    /// <summary>
    /// Obtains the sub-symbols defined in this block.
    /// </summary>
    /// <returns>The symbols.</returns>
    /// <remarks>
    /// This method is called upon initialization of the <see cref="Symbols"/> property.
    /// </remarks>
    protected virtual IList<ICodeViewSymbol> GetSymbols() => new List<ICodeViewSymbol>();

    /// <summary>
    /// Obtains the name of this block.
    /// </summary>
    /// <returns>The name.</returns>
    /// <remarks>
    /// This method is called upon initialization of the <see cref="Name"/> property.
    /// </remarks>
    protected virtual Utf8String? GetName() => null;

    /// <inheritdoc />
    public override string ToString() => $"S_{CodeViewSymbolType.ToString().ToUpper()}: [{SegmentIndex:X4}:{Offset:X8}] {Name}";
}
