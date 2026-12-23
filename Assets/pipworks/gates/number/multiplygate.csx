PipworksGateRegistry.Add( "number_multiply", nameof( PipworksNumberMultiplyGate ), "Multiply", "Number" );

[Title( "Number Multiply Gate" )]
public sealed class PipworksNumberMultiplyGate : PipworksGate
{
	[SignalInput]
	public float A { get; set; }

	[SignalInput]
	public float B { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, A * B );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
