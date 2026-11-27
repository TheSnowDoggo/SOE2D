using SDSL;

namespace SOE2D;

public partial class SpritePart
{
    public new static NativeClass Class { get; } = NativeClass.InheritCustom("SpritePart", Part.Class);
    
    public override VariantClass ObjectClass => Class;

    [PropertyExport("Mesh")]
    public Variant __mesh
    {
        get => _mesh;
        set => _mesh = value.AsVariantObject<Mesh2D>();
    }
    
    [ConstructorExport]
    public new static Variant __new()
    {
        return new SpritePart();
    }
}