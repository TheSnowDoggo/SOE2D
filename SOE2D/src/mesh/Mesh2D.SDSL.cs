using SDSL;
using SDSL.Native;

namespace SOE2D;

public partial class Mesh2D
{
    public static NativeClass Class { get; } = NativeClass.CreateCustom("Mesh", ObjectClass.Class);
	
    public override VariantClass TypeClass => Class;
}