PipworksGateRegistry.Add( "memory_d_latch", nameof( PipworksMemoryDLatchGate ), "D Latch", "Memory" );

[Title( "Memory D Latch Gate" )]
public sealed class PipworksMemoryDLatchGate : PipworksGate
{
	[SignalInput]
	public float Value { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	float stored;

	[SignalInput]
	public void Store()
	{
		stored = Value;
	}

	protected override void Tick()
	{
		Emit( Out, stored );
	}

	protected override void TurnOff()
	{
		stored = 0f;
		Emit( Out, 0f );
	}
}
