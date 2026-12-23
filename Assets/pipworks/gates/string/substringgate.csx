PipworksGateRegistry.Add( "string_substring", nameof( PipworksStringSubstringGate ), "Substring", "String" );

[Title( "String Substring Gate" )]
public sealed class PipworksStringSubstringGate : PipworksGate
{
	[Property, Hide, SignalInput]
	public PipworksStringPort Text { get; set; }

	[SignalInput]
	public float Start { get; set; }

	[SignalInput]
	public float Length { get; set; }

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
		var start = (int)Math.Clamp( float.IsFinite( Start ) ? Start : 0f, 0f, text.Length );
		var length = (int)Math.Clamp( float.IsFinite( Length ) ? Length : 0f, 0f, text.Length - start );

		Emit( Out, text.Substring( start, length ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, "" );
	}
}
