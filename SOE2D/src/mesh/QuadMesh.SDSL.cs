using SDSL;

namespace SOE2D;

public partial class QuadMesh
{
    public new static NativeClass Class { get; } = NativeClass.InheritCustom("QuadMesh", Mesh2D.Class);

    public override VariantClass ObjectClass => Class;
    
    [PropertyExport("Vector2")]
    public Variant __size => NativeVector2.ToVariant(_size);
    
    [PropertyExport("Number")]
    public Variant __width => _size.X;
    
    [PropertyExport("Number")]

    public Variant __height => _size.Y;

    [ConstructorExport]
    public static Variant __new()
    {
        return new QuadMesh();
    }

    [FunctionInfo("width", "height")]
    [FunctionExport("Number", "Number")]
    public void resize(Variant[] args)
    {
        Resize(args[0].AsInt32(), args[1].AsInt32());
    }
}