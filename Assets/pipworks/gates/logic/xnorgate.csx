PipworksGateRegistry.Add( "logic_xnor", nameof( PipworksXnorGate ), "Xnor", "Logic" );

[Title( "Xnor Gate" )]
public sealed class PipworksXnorGate : PipworksGate
{
	[SignalInput]
	public bool A { get; set; }

	[SignalInput]
	public bool B { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, A == B );
	}

	protected override void TurnOff()
	{
		Emit( Out, false );
	}
}
