PipworksGateRegistry.Add( "logic_not", nameof( PipworksNotGate ), "Not", "Logic" );

[Title( "Not Gate" )]
public sealed class PipworksNotGate : PipworksGate
{
	[SignalInput]
	public bool A { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, !A );
	}

	protected override void TurnOff()
	{
		Emit( Out, false );
	}
}
