PipworksGateRegistry.Add( "string_reverse", nameof( PipworksStringReverseGate ), "Reverse", "String" );

[Title( "String Reverse Gate" )]
public sealed class PipworksStringReverseGate : PipworksGate
{
	[Property, Hide, SignalInput]
	public PipworksStringPort Text { get; set; }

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
		var chars = new char[text.Length];

		for ( int i = 0; i < text.Length; i++ )
		{
			chars[i] = text[text.Length - 1 - i];
		}

		Emit( Out, new string( chars ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, "" );
	}
}
