PipworksGateRegistry.Add( "number_random", nameof( PipworksNumberRandomGate ), "Random", "Number" );

[Title( "Number Random Gate" )]
public sealed class PipworksNumberRandomGate : PipworksGate
{
	[SignalInput]
	public float Min { get; set; }

	[SignalInput]
	public float Max { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	float value;

	protected override void Tick()
	{
		Emit( Out, value );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}

	[SignalInput]
	public void Roll()
	{
		var low = MathF.Min( Min, Max );
		var high = MathF.Max( Min, Max );

		value = Game.Random.Float( low, high );
	}
}
