#if !NET5_0_OR_GREATER
// The trimming annotations ship in the BCL from .NET 5. The trimmer and the Native AOT compiler
// only run against the net8.0+ builds, so on net462 / netstandard2.0 this internal copy exists
// purely so the annotated source compiles; it has no effect there. The namespace matches the BCL
// type on purpose, so the same source compiles on every target.
// ReSharper disable once CheckNamespace
namespace System.Diagnostics.CodeAnalysis;

[ExcludeFromCodeCoverage]
[AttributeUsage
(
    AttributeTargets.Field | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter |
    AttributeTargets.Parameter | AttributeTargets.Property | AttributeTargets.Method |
    AttributeTargets.Class | AttributeTargets.Interface | AttributeTargets.Struct,
    Inherited = false
)]
internal sealed class DynamicallyAccessedMembersAttribute : Attribute
{
    // Only the constructor signature matters: nothing reads the argument on these targets, so it
    // is not stored (a stored-but-unread MemberTypes property is itself an InspectCode finding).
    public DynamicallyAccessedMembersAttribute(DynamicallyAccessedMemberTypes memberTypes)
    {
        _ = memberTypes;
    }
}
#endif
