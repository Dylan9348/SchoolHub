using System.Reflection;

namespace SchoolHub.Infrastructure;

internal static class AssemblyReference
{
    internal static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
