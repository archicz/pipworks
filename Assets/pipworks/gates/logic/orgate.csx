PipworksGateRegistry.Add( "logic_or", nameof( PipworksOrGate ), "Or", "Logic" );

[Title( "Or Gate" )]
public sealed class PipworksOrGate : PipworksGate
{
	[SignalInput]
	public bool A { get; set; }

	[SignalInput]
	public bool B { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, A || B );
	}

	protected override void TurnOff()
	{
		Emit( Out, false );
	}
}
