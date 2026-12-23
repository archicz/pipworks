PipworksGateRegistry.Add( "number_sign", nameof( PipworksNumberSignGate ), "Sign", "Number" );

[Title( "Number Sign Gate" )]
public sealed class PipworksNumberSignGate : PipworksGate
{
	[SignalInput]
	public float Value { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		if ( Value > 0f )
		{
			Emit( Out, 1f );
			return;
		}

		if ( Value < 0f )
		{
			Emit( Out, -1f );
			return;
		}

		Emit( Out, 0f );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
