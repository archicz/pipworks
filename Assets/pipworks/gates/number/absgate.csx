PipworksGateRegistry.Add( "number_abs", nameof( PipworksNumberAbsGate ), "Abs", "Number" );

[Title( "Number Abs Gate" )]
public sealed class PipworksNumberAbsGate : PipworksGate
{
	[SignalInput]
	public float Value { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, MathF.Abs( Value ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
