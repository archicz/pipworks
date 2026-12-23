PipworksGateRegistry.Add( "number_min", nameof( PipworksNumberMinGate ), "Min", "Number" );

[Title( "Number Min Gate" )]
public sealed class PipworksNumberMinGate : PipworksGate
{
	[SignalInput]
	public float A { get; set; }

	[SignalInput]
	public float B { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, MathF.Min( A, B ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
