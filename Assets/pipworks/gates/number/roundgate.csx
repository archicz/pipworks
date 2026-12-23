PipworksGateRegistry.Add( "number_round", nameof( PipworksNumberRoundGate ), "Round", "Number" );

[Title( "Number Round Gate" )]
public sealed class PipworksNumberRoundGate : PipworksGate
{
	[SignalInput]
	public float Value { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, MathF.Round( Value, MidpointRounding.AwayFromZero ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
