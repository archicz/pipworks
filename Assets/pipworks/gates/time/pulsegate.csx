PipworksGateRegistry.Add( "time_pulse", nameof( PipworksTimePulseGate ), "Pulse", "Time" );

[Title( "Time Pulse Gate" )]
public sealed class PipworksTimePulseGate : PipworksGate
{
	[SignalInput]
	public float Seconds { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool( Default = true )]
	public SignalOutput Out { get; set; } = new();

	float remaining;
	bool active;

	[SignalInput]
	public void Trigger()
	{
		remaining = Seconds;
		active = true;
	}

	protected override void Tick()
	{
		if ( !active )
		{
			Emit( Out, false );
			return;
		}

		Emit( Out, true );

		remaining -= Time.Delta;

		if ( remaining <= 0f )
		{
			active = false;
		}
	}

	protected override void TurnOff()
	{
		active = false;
		Emit( Out, false );
	}
}
