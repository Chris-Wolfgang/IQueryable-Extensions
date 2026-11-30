#if !NET5_0_OR_GREATER
// Companion of the internal DynamicallyAccessedMembersAttribute copy (see that file): lets the
// annotated source compile on net462 / netstandard2.0, where the BCL does not ship it. Only the
// members this library uses are declared; the values match the BCL enum.
// The namespace matches the BCL type on purpose, so the same source compiles on every target.
// ReSharper disable once CheckNamespace
namespace System.Diagnostics.CodeAnalysis;

[Flags]
internal enum DynamicallyAccessedMemberTypes
{
    None = 0,
    PublicMethods = 0x0008,
}
#endif
