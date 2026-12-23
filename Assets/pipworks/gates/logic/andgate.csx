PipworksGateRegistry.Add( "logic_and", nameof( PipworksAndGate ), "And", "Logic" );

[Title( "And Gate" )]
public sealed class PipworksAndGate : PipworksGate
{
	[SignalInput]
	public bool A { get; set; }

	[SignalInput]
	public bool B { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, A && B );
	}

	protected override void TurnOff()
	{
		Emit( Out, false );
	}
}

