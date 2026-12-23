PipworksGateRegistry.Add( "time_timer", nameof( PipworksTimeTimerGate ), "Timer", "Time" );

[Title( "Time Timer Gate" )]
public sealed class PipworksTimeTimerGate : PipworksGate
{
	[SignalInput]
	public bool Run { get; set; }

	[SignalInput( Name = "Reset" )]
	public bool ResetTimer { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Seconds { get; set; } = new();

	float elapsed;

	protected override void Tick()
	{
		if ( ResetTimer )
		{
			elapsed = 0f;
		}
		else if ( Run )
		{
			elapsed += Time.Delta;
		}

		Emit( Seconds, elapsed );
	}

	protected override void TurnOff()
	{
		elapsed = 0f;
		Emit( Seconds, 0f );
	}
}
