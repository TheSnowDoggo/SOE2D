using SDSL;

namespace SOE2D;

public partial class Mesh2D
{
    public static NativeClass Class { get; } = NativeClass.InheritObject("Mesh");
	
    public override VariantClass ObjectClass => Class;
}