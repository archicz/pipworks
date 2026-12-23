PipworksGateRegistry.Add( "string_replace", nameof( PipworksStringReplaceGate ), "Replace", "String" );

[Title( "String Replace Gate" )]
public sealed class PipworksStringReplaceGate : PipworksGate
{
	[Property, Hide, SignalInput]
	public PipworksStringPort Text { get; set; }

	[Property, Hide, SignalInput]
	public PipworksStringPort Find { get; set; }

	[Property, Hide, SignalInput]
	public PipworksStringPort With { get; set; }

	PipworksStringPort Out;

	protected override void TurnOn()
	{
		Out = StringOutput( "Out" );
	}

	protected override void Tick()
	{
		if ( !Out.IsValid() )
		{
			TurnOn();
		}

		var text = Read( Text );
		var find = Read( Find );

		if ( find.Length == 0 )
		{
			Emit( Out, text );
			return;
		}

		Emit( Out, text.Replace( find, Read( With ) ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, "" );
	}
}
