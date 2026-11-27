namespace SOE2D;

public partial class SpritePart : Part
{
    private Mesh2D _mesh;

    public Mesh2D Mesh
    {
        get => _mesh;
        set => _mesh = value;
    }

    public override bool Drawable => Mesh != null;

    public override void Draw()
    {
        Mesh.Draw();
    }
}