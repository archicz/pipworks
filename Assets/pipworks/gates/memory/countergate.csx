PipworksGateRegistry.Add( "memory_counter", nameof( PipworksMemoryCounterGate ), "Counter", "Memory" );

[Title( "Memory Counter Gate" )]
public sealed class PipworksMemoryCounterGate : PipworksGate
{
	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Count { get; set; } = new();

	float count;

	[SignalInput]
	public void Up()
	{
		count += 1f;
	}

	[SignalInput]
	public void Down()
	{
		count -= 1f;
	}

	[SignalInput( Name = "Reset" )]
	public void ResetCount()
	{
		count = 0f;
	}

	protected override void Tick()
	{
		Emit( Count, count );
	}

	protected override void TurnOff()
	{
		count = 0f;
		Emit( Count, 0f );
	}
}
