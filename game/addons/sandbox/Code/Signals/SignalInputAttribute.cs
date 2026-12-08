/// <summary>
/// Makes a method or property wireable as an input. Works on: a parameterless method (fires
/// once when the signal turns on), a method taking a <c>bool</c> or <c>float</c>, or a writable
/// <c>bool</c>/<c>float</c> property.
/// On a writable property of a Component type it becomes a component input instead: linking
/// sets the property to the source component directly, and only components of that type
/// (marked <see cref="SignalOutputAttribute"/> on their class) can be linked to it.
/// The member's name is the wire's name — renaming it breaks saved contraptions.
/// </summary>
[AttributeUsage( AttributeTargets.Method | AttributeTargets.Property )]
public class SignalInputAttribute : Attribute
{
	internal virtual SignalValueKind? ValueKind => null;

	/// <summary>
	/// The stable port id. Defaults to the member name.
	/// </summary>
	public string Id { get; set; }

	/// <summary>
	/// Overrides the display name of this input.
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// Whether this is the default input on the component.
	/// </summary>
	public bool Default { get; set; }
}

/// <summary>
/// Declares which part of a signal an input reads.
/// </summary>
public static class SignalInput
{
	/// <summary>
	/// Whether anything is wired into this input. Unwired inputs keep their default value, so this tells them apart from a wire sending zero.
	/// </summary>
	public static bool IsConnected( Component target, string inputId )
	{
		return !string.IsNullOrEmpty( inputId ) && SignalSystem.GetConnectedInputIds( target ).Contains( inputId );
	}

	/// <summary>
	/// The ids of the component's wired inputs. Walks the whole contraption, so check several inputs with one call.
	/// </summary>
	public static IReadOnlySet<string> GetConnectedInputs( Component target )
	{
		return SignalSystem.GetConnectedInputIds( target );
	}

	/// <summary>
	/// The ids of the component's inputs, in declaration order.
	/// </summary>
	public static IReadOnlyList<string> GetIds( Component component )
	{
		return SignalSystem.GetInputs( component ).Select( x => x.Id ).ToList();
	}

	/// <summary>
	/// Reads the on/off state of a signal.
	/// </summary>
	public sealed class BoolAttribute : SignalInputAttribute
	{
		internal override SignalValueKind? ValueKind => SignalValueKind.Bool;
	}

	/// <summary>
	/// Reads the numeric value of a signal.
	/// </summary>
	public sealed class AnalogAttribute : SignalInputAttribute
	{
		internal override SignalValueKind? ValueKind => SignalValueKind.Analog;
	}
}
