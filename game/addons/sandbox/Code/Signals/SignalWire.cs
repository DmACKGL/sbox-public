/// <summary>
/// One wire, from an output on <see cref="Source"/> to an input on <see cref="Target"/>.
/// </summary>
public readonly record struct SignalWire( Component Source, string OutputId, Component Target, string InputId )
{
	/// <summary>
	/// Every wire going into or out of this object's root, including signal wires between welded objects, component references and presence wires.
	/// </summary>
	public static IReadOnlyList<SignalWire> GetAll( GameObject gameObject )
	{
		return SignalSystem.GetWires( gameObject ).Select( x => new SignalWire( x.Source, x.OutputId, x.Target, x.InputId ) ).ToList();
	}
}
