PipworksGateRegistry.Add( "number_max", nameof( PipworksNumberMaxGate ), "Max", "Number" );

[Title( "Number Max Gate" )]
public sealed class PipworksNumberMaxGate : PipworksGate
{
	[SignalInput]
	public float A { get; set; }

	[SignalInput]
	public float B { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, MathF.Max( A, B ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
