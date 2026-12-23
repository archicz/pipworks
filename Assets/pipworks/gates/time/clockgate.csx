PipworksGateRegistry.Add( "time_clock", nameof( PipworksTimeClockGate ), "Clock", "Time" );

[Title( "Time Clock Gate" )]
public sealed class PipworksTimeClockGate : PipworksGate
{
	[SignalInput]
	public bool Run { get; set; }

	[SignalInput]
	public float Interval { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool( Default = true )]
	public SignalOutput Out { get; set; } = new();

	float elapsed;
	bool fired;

	protected override void Tick()
	{
		if ( !Run || Interval <= 0f )
		{
			elapsed = 0f;
			fired = false;
			Emit( Out, false );
			return;
		}

		elapsed += Time.Delta;

		if ( fired || elapsed < Interval )
		{
			fired = false;
			Emit( Out, false );
			return;
		}

		elapsed = elapsed >= Interval * 2f ? 0f : elapsed - Interval;
		fired = true;
		Emit( Out, true );
	}

	protected override void TurnOff()
	{
		elapsed = 0f;
		fired = false;
		Emit( Out, false );
	}
}
