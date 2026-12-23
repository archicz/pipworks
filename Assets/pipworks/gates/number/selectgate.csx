PipworksGateRegistry.Add( "number_select", nameof( PipworksNumberSelectGate ), "Select", "Number" );

[Title( "Number Select Gate" )]
public sealed class PipworksNumberSelectGate : PipworksGate
{
	[SignalInput]
	public bool Select { get; set; }

	[SignalInput]
	public float A { get; set; }

	[SignalInput]
	public float B { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, Select ? B : A );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
