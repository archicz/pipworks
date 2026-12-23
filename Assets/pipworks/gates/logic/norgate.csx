PipworksGateRegistry.Add( "logic_nor", nameof( PipworksNorGate ), "Nor", "Logic" );

[Title( "Nor Gate" )]
public sealed class PipworksNorGate : PipworksGate
{
	[SignalInput]
	public bool A { get; set; }

	[SignalInput]
	public bool B { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, !( A || B ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, false );
	}
}
