using System.Diagnostics.CodeAnalysis;


namespace Str.Common.Core;


[SuppressMessage("ReSharper", "UnusedMember.Global", Justification = "This is a library.")]
[SuppressMessage("ReSharper", "UnusedType.Global",   Justification = "This is a library.")]
public record ModelBase {

    public string? Id { get; set; }

}
