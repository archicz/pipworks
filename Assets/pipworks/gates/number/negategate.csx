PipworksGateRegistry.Add( "number_negate", nameof( PipworksNumberNegateGate ), "Negate", "Number" );

[Title( "Number Negate Gate" )]
public sealed class PipworksNumberNegateGate : PipworksGate
{
	[SignalInput]
	public float Value { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, -Value );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
