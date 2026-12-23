PipworksGateRegistry.Add( "number_ceil", nameof( PipworksNumberCeilGate ), "Ceil", "Number" );

[Title( "Number Ceil Gate" )]
public sealed class PipworksNumberCeilGate : PipworksGate
{
	[SignalInput]
	public float Value { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, MathF.Ceiling( Value ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
