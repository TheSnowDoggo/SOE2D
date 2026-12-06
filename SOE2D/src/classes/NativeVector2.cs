using OpenTK.Mathematics;
using SDSL;
using SDSL.Native;

namespace SOE2D;

public class NativeVector2
	: VariantObject
{
	private Vector2 _value;
	
	public NativeVector2(Vector2 value)
	{
		_value = value;
	}

	public NativeVector2(float x, float y)
	{
		_value = new Vector2(x, y);
	}
	
	public static NativeClass Class { get; } = NativeClass.CreateCustom("Vector2", ObjectClass.Class);

	public override VariantClass TypeClass => Class;

	public Vector2 Value => _value;

	public static Variant ToVariant(Vector2 value)
	{
		return new NativeVector2(value);
	}
	
	public static Vector2 ToVector2(Variant variant)
	{
		return variant.AsVariantObject<NativeVector2>()._value;
	}
	
	[ConstructorExport("Number", "Number")]
	public static Variant _new(Variant[] args)
	{
		return new NativeVector2(args[0].AsSingle(), args[1].AsSingle());
	}

	[PropertyExport("Number")]
	public static Variant Zero => new NativeVector2(0, 0);
	
	[PropertyExport("Number")]
	public static Variant One => new NativeVector2(1, 1);

	[PropertyExport("Number")]
	public Variant x
	{
		get => _value.X;
		set => _value.X = value.AsSingle();
	}
	
	[PropertyExport("Number")]
	public Variant y
	{
		get => _value.Y;
		set => _value.Y = value.AsSingle();
	}
	
	[PropertyExport("Number")]
	public Variant length => _value.Length;
	
	[PropertyExport("Number")]
	public Variant length_squared => _value.LengthSquared;

	[FunctionExport("Any", Name = "*")]
	public Variant _multiply(Variant[] args)
	{
		Variant other = args[0];

		return other.VariantType switch
		{
			VariantType.Number => new NativeVector2(_value * other.AsSingle()),
			VariantType.Object => other.TryAsVariantObject(out NativeVector2 v)
				? new NativeVector2(_value * v._value)
				: throw new RuntimeException($"Cannot multiply Vector2 by object of class {other.Class}."),
			_ => throw new RuntimeException($"Cannot multiply Vector2 by {other.VariantType}."),
		};
	}
	
	[FunctionExport("Any", Name = "/")]
	public Variant _divide(Variant[] args)
	{
		Variant other = args[0];

		return other.VariantType switch
		{
			VariantType.Number => new NativeVector2(_value / other.AsSingle()),
			VariantType.Object => other.TryAsVariantObject(out NativeVector2 v)
				? new NativeVector2(_value / v._value)
				: throw new RuntimeException($"Cannot divide Vector2 by object of class {other.Class}."),
			_ => throw new RuntimeException($"Cannot divide Vector2 by {other.VariantType}."),
		};
	}
	
	[FunctionExport("Vector2", Name = "+")]
	public Variant _add(Variant[] args)
	{
		return new NativeVector2(_value + ToVector2(args[0]));
	}
	
	[FunctionExport("Vector2", Name = "-")]
	public Variant _subtract(Variant[] args)
	{
		return new NativeVector2(_value - ToVector2(args[0]));
	}
	
	[FunctionExport(Name = "u-")]
	public Variant _minus()
	{
		return new NativeVector2(-_value);
	}

	[FunctionExport]
	public Variant normalized()
	{
		return new NativeVector2(_value.Normalized());
	}
	
	[FunctionExport]
	public Variant round()
	{
		return new NativeVector2(_value.Round());
	}
	
	[FunctionExport]
	public Variant floor()
	{
		return new NativeVector2(_value.Floor());
	}
	
	[FunctionExport]
	public Variant ceil()
	{
		return new NativeVector2(_value.Ceiling());
	}
	
	[FunctionExport]
	public Variant truncate()
	{
		return new NativeVector2(_value.Truncate());
	}
	
	[FunctionExport]
	public Variant abs()
	{
		return new NativeVector2(_value.Abs());
	}

	public override string ToStringVolatile()
	{
		return _value.ToString();
	}

	public override bool EqualsVolatile(VariantObject other)
	{
		return other is NativeVector2 v && _value == v._value;
	}
}