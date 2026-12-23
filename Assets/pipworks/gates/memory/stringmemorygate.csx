PipworksGateRegistry.Add( "memory_string", nameof( PipworksMemoryStringGate ), "String Memory", "Memory" );

[Title( "Memory String Memory Gate" )]
public sealed class PipworksMemoryStringGate : PipworksGate
{
	[Property, Hide, SignalInput]
	public PipworksStringPort Text { get; set; }

	PipworksStringPort Out;
	string stored = "";

	[SignalInput]
	public void Store()
	{
		stored = Read( Text );
	}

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

		Emit( Out, stored );
	}

	protected override void TurnOff()
	{
		stored = "";
		Emit( Out, "" );
	}
}
