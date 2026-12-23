[Pip( PipCategory.Device ), Icon( "monitor" ), Title( "Display" ), Category( "Pipworks - Displays" )]
public sealed class PipworksDisplay : Component
{
	public const int MaxLength = 256;
	public const float PixelsPerUnit = 20f;

	[Property, Hide, SignalInput]
	public PipworksStringPort Text { get; set; }

	[SignalInput]
	public float Value { get; set; }

	[Property, ClientEditable, Range( 0f, 6f ), Step( 1f )]
	public int Decimals { get; set; } = 2;

	[Property, Sync( SyncFlags.FromHost ), ClientEditable]
	public Color Color { get; set; } = Color.White;

	[Property, Sync( SyncFlags.FromHost ), ClientEditable, Range( 10f, 100f ), Step( 5f )]
	public float Size { get; set; } = 40f;

	[Property, Hide, Sync( SyncFlags.FromHost )]
	public string Shown { get; set; } = "";

	GameObject holder;
	WorldPanel world;
	PipworksDisplayPanel panel;
	float faceWidth = 8f;
	float faceHeight = 8f;

	protected override void OnFixedUpdate()
	{
		if ( Networking.IsHost )
		{
			Shown = Format();
		}
	}

	protected override void OnUpdate()
	{
		if ( !holder.IsValid() || !world.IsValid() || !panel.IsValid() )
		{
			CreatePanel();
		}

		world.PanelSize = new Vector2( faceWidth * PixelsPerUnit, faceHeight * PixelsPerUnit );

		panel.Text = Shown ?? "";
		panel.TextColor = Color;
		panel.FontSize = MathF.Min( faceWidth, faceHeight ) * PixelsPerUnit * Math.Clamp( Size, 10f, 100f ) / 100f;
	}

	protected override void OnEnabled()
	{
		if ( holder.IsValid() )
		{
			holder.Enabled = true;
		}
	}

	protected override void OnDisabled()
	{
		if ( holder.IsValid() )
		{
			holder.Enabled = false;
		}
	}

	protected override void OnDestroy()
	{
		if ( holder.IsValid() )
		{
			holder.Destroy();
		}
	}

	string Format()
	{
		if ( Text.IsValid() )
		{
			var text = Text.Value ?? "";

			if ( text.Length > MaxLength )
			{
				text = text.Substring( 0, MaxLength );
			}

			return text;
		}

		var value = float.IsFinite( Value ) ? Value : 0f;
		var decimals = Math.Clamp( Decimals, 0, 6 );

		return value.ToString( "F" + decimals, System.Globalization.CultureInfo.InvariantCulture );
	}

	void CreatePanel()
	{
		if ( holder.IsValid() )
		{
			holder.Destroy();
		}

		var renderer = GameObject.GetComponentInChildren<ModelRenderer>();
		var bounds = new BBox( new Vector3( -4f, -4f, 0f ), new Vector3( 4f, 4f, 0f ) );
		var parent = GameObject;

		if ( renderer.IsValid() && renderer.Model is not null )
		{
			bounds = renderer.Model.Bounds.Transform( WorldTransform.ToLocal( renderer.WorldTransform ) );
			parent = renderer.GameObject;
		}

		faceWidth = MathF.Max( bounds.Size.x, 1f );
		faceHeight = MathF.Max( bounds.Size.y, 1f );

		var face = new Transform( new Vector3( bounds.Center.x, bounds.Center.y, bounds.Maxs.z + 0.05f ), Rotation.LookAt( Vector3.Up, Vector3.Forward ) );

		holder = new GameObject( parent, true, "Display Panel" );
		holder.Flags |= GameObjectFlags.NotSaved | GameObjectFlags.NotNetworked | GameObjectFlags.Hidden;
		holder.WorldTransform = WorldTransform.ToWorld( face );

		world = holder.AddComponent<WorldPanel>();
		panel = holder.AddComponent<PipworksDisplayPanel>();
	}
}
