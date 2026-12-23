PipworksGateRegistry.Add( "number_floor", nameof( PipworksNumberFloorGate ), "Floor", "Number" );

[Title( "Number Floor Gate" )]
public sealed class PipworksNumberFloorGate : PipworksGate
{
	[SignalInput]
	public float Value { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, MathF.Floor( Value ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
