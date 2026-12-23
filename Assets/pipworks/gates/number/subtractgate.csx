PipworksGateRegistry.Add( "number_subtract", nameof( PipworksNumberSubtractGate ), "Subtract", "Number" );

[Title( "Number Subtract Gate" )]
public sealed class PipworksNumberSubtractGate : PipworksGate
{
	[SignalInput]
	public float A { get; set; }

	[SignalInput]
	public float B { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, A - B );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
