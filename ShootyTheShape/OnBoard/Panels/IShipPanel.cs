namespace ShootyTheShape.OnBoard.Panels;

/// <summary>
/// A window opened by interacting with a station.
/// </summary>
internal interface IShipPanel
{
	/// <summary>Called each time the panel appears.</summary>
	void Open()
	{
	}

	void Update();

	void Draw();
}
