PipworksGateRegistry.Add( "number_compare", nameof( PipworksNumberCompareGate ), "Compare", "Number" );

[Title( "Number Compare Gate" )]
public sealed class PipworksNumberCompareGate : PipworksGate
{
	[SignalInput]
	public float A { get; set; }

	[SignalInput]
	public float B { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool( Default = true )]
	public SignalOutput Greater { get; set; } = new();

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool]
	public SignalOutput Less { get; set; } = new();

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool]
	public SignalOutput Equal { get; set; } = new();

	protected override void Tick()
	{
		Emit( Greater, A > B );
		Emit( Less, A < B );
		Emit( Equal, A == B );
	}

	protected override void TurnOff()
	{
		Emit( Greater, false );
		Emit( Less, false );
		Emit( Equal, false );
	}
}
