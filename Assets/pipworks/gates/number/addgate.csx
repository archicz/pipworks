PipworksGateRegistry.Add( "number_add", nameof( PipworksNumberAddGate ), "Add", "Number" );

[Title( "Number Add Gate" )]
public sealed class PipworksNumberAddGate : PipworksGate
{
	[SignalInput]
	public float A { get; set; }

	[SignalInput]
	public float B { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, A + B );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
