PipworksGateRegistry.Add( "number_clamp", nameof( PipworksNumberClampGate ), "Clamp", "Number" );

[Title( "Number Clamp Gate" )]
public sealed class PipworksNumberClampGate : PipworksGate
{
	[SignalInput]
	public float Value { get; set; }

	[SignalInput]
	public float Min { get; set; }

	[SignalInput]
	public float Max { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		var low = MathF.Min( Min, Max );
		var high = MathF.Max( Min, Max );

		Emit( Out, MathF.Min( MathF.Max( Value, low ), high ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}
