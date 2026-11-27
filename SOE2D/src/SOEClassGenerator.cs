using SDSL;

namespace SOE2D;

public static class SOEClassGenerator
{
    public static void GenerateClasses(VariantAssembly assembly)
    {
        NativeClassFactory.GenerateClass<NativeVector2>(assembly, NativeVector2.Class);
        NativeClassFactory.GenerateClass<NativeColor>(assembly, NativeColor.Class);
        
        NativeClassFactory.GenerateClass<PackedPartView>(assembly, PackedPartView.Class);
        NativeClassFactory.GenerateClass<Part>(assembly, Part.Class);
        NativeClassFactory.GenerateClass<SpritePart>(assembly, SpritePart.Class);
        
        NativeClassFactory.GenerateClass<Mesh2D>(assembly, Mesh2D.Class);
        NativeClassFactory.GenerateClass<QuadMesh>(assembly, QuadMesh.Class);
    }
}