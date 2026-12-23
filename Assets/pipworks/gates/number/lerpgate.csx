PipworksGateRegistry.Add( "number_lerp", nameof( PipworksNumberLerpGate ), "Lerp", "Number" );

[Title( "Number Lerp Gate" )]
public sealed class PipworksNumberLerpGate : PipworksGate
{
	[SignalInput]
	public float A { get; set; }

	[SignalInput]
	public float B { get; set; }

	[SignalInput]
	public float T { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, A + ( B - A ) * T );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
