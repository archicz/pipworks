PipworksGateRegistry.Add( "number_pow", nameof( PipworksNumberPowGate ), "Pow", "Number" );

[Title( "Number Pow Gate" )]
public sealed class PipworksNumberPowGate : PipworksGate
{
	[SignalInput]
	public float Base { get; set; }

	[SignalInput]
	public float Exponent { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, MathF.Pow( Base, Exponent ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
