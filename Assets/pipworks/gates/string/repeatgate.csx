PipworksGateRegistry.Add( "string_repeat", nameof( PipworksStringRepeatGate ), "Repeat", "String" );

[Title( "String Repeat Gate" )]
public sealed class PipworksStringRepeatGate : PipworksGate
{
	[Property, Hide, SignalInput]
	public PipworksStringPort Text { get; set; }

	[SignalInput]
	public float Count { get; set; }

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
		var count = (int)Math.Clamp( float.IsFinite( Count ) ? Count : 0f, 0f, MaxStringLength );

		if ( text.Length == 0 || count == 0 )
		{
			Emit( Out, "" );
			return;
		}

		count = Math.Min( count, MaxStringLength / text.Length + 1 );

		var builder = new System.Text.StringBuilder();

		for ( int i = 0; i < count; i++ )
		{
			builder.Append( text );
		}

		Emit( Out, builder.ToString() );
	}

	protected override void TurnOff()
	{
		Emit( Out, "" );
	}
}
