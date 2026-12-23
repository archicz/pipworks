PipworksGateRegistry.Add( "memory_sr_latch", nameof( PipworksMemorySRLatchGate ), "SR Latch", "Memory" );

[Title( "Memory SR Latch Gate" )]
public sealed class PipworksMemorySRLatchGate : PipworksGate
{
	[SignalInput]
	public bool Set { get; set; }

	[SignalInput( Name = "Reset" )]
	public bool ResetLatch { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool( Default = true )]
	public SignalOutput Out { get; set; } = new();

	bool state;

	protected override void Tick()
	{
		if ( ResetLatch )
		{
			state = false;
		}
		else if ( Set )
		{
			state = true;
		}

		Emit( Out, state );
	}

	protected override void TurnOff()
	{
		state = false;
		Emit( Out, false );
	}
}
