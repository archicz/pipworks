PipworksGateRegistry.Add( "number_sqrt", nameof( PipworksNumberSqrtGate ), "Sqrt", "Number" );

[Title( "Number Sqrt Gate" )]
public sealed class PipworksNumberSqrtGate : PipworksGate
{
	[SignalInput]
	public float Value { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		if ( Value <= 0f )
		{
			Emit( Out, 0f );
			return;
		}

		Emit( Out, MathF.Sqrt( Value ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
