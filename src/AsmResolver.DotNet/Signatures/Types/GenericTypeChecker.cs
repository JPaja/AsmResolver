using System.Linq;

namespace AsmResolver.DotNet.Signatures.Types
{
    /// <summary>
    /// Provides a mechanism for checking if type signature contains generic parameter.
    /// </summary>
    public class GenericTypeChecker : ITypeSignatureVisitor<bool>
    {
        private GenericTypeChecker()
        {

        }

        /// <summary>
        /// Gets the default instance of the <see cref="GenericTypeActivator"/> class
        /// </summary>
        public static GenericTypeChecker Instance
        {
            get;
        } = new();

        /// <summary>
        /// Checks whether <see cref="FieldSignature"/> contains any instance of <see cref="GenericParameter"/>.
        /// </summary>
        /// <param name="signature">Field signature to check.</param>
        /// <returns>true if field signature contains generic parameter, otherwise false.</returns>
        public static bool ContainsGeneric(FieldSignature signature)
            => signature.FieldType.AcceptVisitor(Instance);

        /// <summary>
        /// Checks whether <see cref="MethodSignatureBase"/> contains any instance of <see cref="GenericParameter"/>.
        /// </summary>
        /// <param name="signature">Method signature to check.</param>
        /// <returns>true if method signature contains generic parameter, otherwise false.</returns>
        public static bool ContainsGeneric(MethodSignatureBase signature)
            => signature.ReturnType.AcceptVisitor(Instance)
            || signature.ParameterTypes.Any(t => t.AcceptVisitor(Instance))
            || signature.SentinelParameterTypes.Any(t => t.AcceptVisitor(Instance));

        /// <summary>
        /// Checks whether <see cref="TypeSignature"/> contains any instance of <see cref="GenericParameter"/>.
        /// </summary>
        /// <param name="type">Type signature to check.</param>
        /// <returns>true if type signature contains generic parameter, otherwise false.</returns>
        public static bool ContainsGeneric(TypeSignature type)
            => type.AcceptVisitor(Instance);

        /// <summary>
        /// Checks whether <see cref="IFieldDescriptor"/> contains any instance of <see cref="GenericParameter"/>.
        /// </summary>
        /// <param name="field">Field to check.</param>
        /// <returns>true if field contains generic parameter, otherwise false.</returns>
        public static bool ContainsGeneric(IFieldDescriptor field)
            => field.Signature is not null && ContainsGeneric(field.Signature);

        /// <summary>
        /// Checks whether <see cref="IMethodDescriptor"/> contains any instance of <see cref="GenericParameter"/>.
        /// </summary>
        /// <param name="mehtod">Method to check.</param>
        /// <returns>true if method contains generic parameter, otherwise false.</returns>
        public static bool ContainsGeneric(IMethodDescriptor mehtod)
            => mehtod.Signature is not null && ContainsGeneric(mehtod.Signature);

        /// <summary>
        /// Checks whether <see cref="IMethodDescriptor"/> contains any instance of <see cref="GenericParameter"/>.
        /// </summary>
        /// <param name="type">Type to check.</param>
        /// <returns>true if type contains generic parameter, otherwise false.</returns>
        public static bool ContainsGeneric(ITypeDescriptor type)
            => type.ToTypeSignature().AcceptVisitor(Instance);

        /// <summary>
        /// Checks whether <see cref="IMemberDescriptor"/> contains any instance of <see cref="GenericParameter"/>.
        /// </summary>
        /// <param name="member">Member to check.</param>
        /// <returns>true if member contains generic parameter, otherwise false.</returns>
        public static bool ContainsGeneric(IMemberDescriptor member) => member switch
        {
            FieldSignature signature => ContainsGeneric(signature),
            MethodSignature signature => ContainsGeneric(signature),
            TypeSignature signature => ContainsGeneric(signature),
            IFieldDescriptor field => ContainsGeneric(field),
            IMethodDescriptor method => ContainsGeneric(method),
            ITypeDescriptor type => ContainsGeneric(type),
            _ => false
        };

        /// <inheritdoc />
        public bool VisitArrayType(ArrayTypeSignature signature)
            => signature.BaseType.AcceptVisitor(this);

        /// <inheritdoc />
        public bool VisitBoxedType(BoxedTypeSignature signature)
            => signature.BaseType.AcceptVisitor(this);
      
        /// <inheritdoc />
        public bool VisitByReferenceType(ByReferenceTypeSignature signature)
             => signature.BaseType.AcceptVisitor(this);

        /// <inheritdoc />
        public bool VisitCorLibType(CorLibTypeSignature signature)
            => false;

        /// <inheritdoc />
        public bool VisitCustomModifierType(CustomModifierTypeSignature signature)
            => signature.BaseType.AcceptVisitor(this);

        /// <inheritdoc />
        public bool VisitGenericInstanceType(GenericInstanceTypeSignature signature)
            => signature.TypeArguments.Any(t => t.AcceptVisitor(this));

        /// <inheritdoc />
        public bool VisitGenericParameter(GenericParameterSignature signature)
            => true;

        /// <inheritdoc />
        public bool VisitPinnedType(PinnedTypeSignature signature)
            => signature.BaseType.AcceptVisitor(this);

        /// <inheritdoc />
        public bool VisitPointerType(PointerTypeSignature signature)
            => signature.BaseType.AcceptVisitor(this);

        /// <inheritdoc />
        public bool VisitSentinelType(SentinelTypeSignature signature)
            => false;

        /// <inheritdoc />
        public bool VisitSzArrayType(SzArrayTypeSignature signature)
            => signature.BaseType.AcceptVisitor(this);

        /// <inheritdoc />
        public bool VisitTypeDefOrRef(TypeDefOrRefSignature signature)
            => false;

        /// <inheritdoc />
        public bool VisitFunctionPointerType(FunctionPointerTypeSignature signature)
            => ContainsGeneric(signature);
    }
}
