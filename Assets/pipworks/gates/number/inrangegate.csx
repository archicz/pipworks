PipworksGateRegistry.Add( "number_in_range", nameof( PipworksNumberInRangeGate ), "In Range", "Number" );

[Title( "Number In Range Gate" )]
public sealed class PipworksNumberInRangeGate : PipworksGate
{
	[SignalInput]
	public float Value { get; set; }

	[SignalInput]
	public float Min { get; set; }

	[SignalInput]
	public float Max { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		var low = MathF.Min( Min, Max );
		var high = MathF.Max( Min, Max );

		Emit( Out, Value >= low && Value <= high );
	}

	protected override void TurnOff()
	{
		Emit( Out, false );
	}
}
