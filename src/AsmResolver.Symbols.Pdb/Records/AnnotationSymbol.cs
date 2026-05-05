using System.Collections.Generic;
using System.Threading;

namespace AsmResolver.Symbols.Pdb.Records;

/// <summary>
/// Represents an annotation symbol containing a collection of annotation strings.
/// </summary>
public class AnnotationSymbol : CodeViewSymbol
{
    private IList<Utf8String>? _strings;

    /// <summary>
    /// Initializes an empty annotation symbol.
    /// </summary>
    protected AnnotationSymbol()
    {
    }

    /// <summary>
    /// Creates a new annotation symbol.
    /// </summary>
    /// <param name="offset">The code offset of the annotation.</param>
    /// <param name="segment">The segment the annotation is in.</param>
    /// <param name="strings">The annotation strings.</param>
    public AnnotationSymbol(uint offset, ushort segment, IEnumerable<Utf8String> strings)
    {
        Offset = offset;
        Segment = segment;
        _strings = new List<Utf8String>(strings);
    }

    /// <inheritdoc />
    public override CodeViewSymbolType CodeViewSymbolType => CodeViewSymbolType.Annotation;

    /// <summary>
    /// Gets or sets the code offset of the annotation.
    /// </summary>
    public uint Offset
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the segment the annotation is in.
    /// </summary>
    public ushort Segment
    {
        get;
        set;
    }

    /// <summary>
    /// Gets a collection of annotation strings.
    /// </summary>
    public IList<Utf8String> Strings
    {
        get
        {
            if (_strings is null)
                Interlocked.CompareExchange(ref _strings, GetStrings(), null);
            return _strings;
        }
    }

    /// <summary>
    /// Obtains the collection of annotation strings.
    /// </summary>
    /// <returns>The strings.</returns>
    /// <remarks>
    /// This method is called upon initialization of the <see cref="Strings"/> property.
    /// </remarks>
    protected virtual IList<Utf8String> GetStrings() => new List<Utf8String>();

    /// <inheritdoc />
    public override string ToString() => $"S_ANNOTATION: [{Segment:X4}:{Offset:X8}] (Count: {Strings.Count})";
}
