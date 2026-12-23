PipworksGateRegistry.Add( "string_length", nameof( PipworksStringLengthGate ), "Length", "String" );

[Title( "String Length Gate" )]
public sealed class PipworksStringLengthGate : PipworksGate
{
	[Property, Hide, SignalInput]
	public PipworksStringPort Text { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, (float)Read( Text ).Length );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
