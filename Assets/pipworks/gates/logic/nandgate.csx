PipworksGateRegistry.Add( "logic_nand", nameof( PipworksNandGate ), "Nand", "Logic" );

[Title( "Nand Gate" )]
public sealed class PipworksNandGate : PipworksGate
{
	[SignalInput]
	public bool A { get; set; }

	[SignalInput]
	public bool B { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, !( A && B ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, false );
	}
}
