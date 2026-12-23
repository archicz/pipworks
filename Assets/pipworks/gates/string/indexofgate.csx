PipworksGateRegistry.Add( "string_index_of", nameof( PipworksStringIndexOfGate ), "Index Of", "String" );

[Title( "String Index Of Gate" )]
public sealed class PipworksStringIndexOfGate : PipworksGate
{
	[Property, Hide, SignalInput]
	public PipworksStringPort Text { get; set; }

	[Property, Hide, SignalInput]
	public PipworksStringPort Find { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		var find = Read( Find );

		if ( find.Length == 0 )
		{
			Emit( Out, -1f );
			return;
		}

		Emit( Out, (float)Read( Text ).IndexOf( find, StringComparison.Ordinal ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, -1f );
	}
}
