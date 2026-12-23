PipworksGateRegistry.Add( "number_constant", nameof( PipworksNumberConstantGate ), "Constant", "Number" );

[Title( "Number Constant Gate" )]
public sealed class PipworksNumberConstantGate : PipworksGate
{
	[Property, ClientEditable, Title( "Number Constant" )]
	public float Value { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, Value );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
