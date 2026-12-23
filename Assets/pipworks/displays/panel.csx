using Sandbox.UI;

public sealed class PipworksDisplayPanel : PanelComponent
{
	public string Text { get; set; } = "";
	public Color TextColor { get; set; } = Color.White;
	public float FontSize { get; set; } = 32f;

	Label label;
	string shownText;
	Color shownColor;
	float shownSize = -1f;

	protected override void OnUpdate()
	{
		base.OnUpdate();

		if ( Panel is null )
		{
			return;
		}

		if ( label is null || !label.IsValid() )
		{
			Panel.Style.Width = Length.Percent( 100 );
			Panel.Style.Height = Length.Percent( 100 );
			Panel.Style.JustifyContent = Justify.Center;
			Panel.Style.AlignItems = Align.Center;
			Panel.Style.BackgroundColor = Color.Black.WithAlpha( 0.85f );

			label = Panel.AddChild<Label>();
			label.Style.TextAlign = TextAlign.Center;
			label.Style.FontWeight = 700;

			shownText = null;
			shownSize = -1f;
		}

		if ( Text != shownText )
		{
			shownText = Text;
			label.Text = Text;
		}

		if ( TextColor != shownColor )
		{
			shownColor = TextColor;
			label.Style.FontColor = TextColor;
		}

		if ( FontSize != shownSize )
		{
			shownSize = FontSize;
			label.Style.FontSize = Length.Pixels( FontSize );
		}
	}
}
