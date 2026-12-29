using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Ship;
using ShootyTheShape.Ui;

namespace ShootyTheShape.OnBoard.Panels;

/// <summary>
/// Shows the cargo hold beside another set of items, where clicking an item moves it across.
/// </summary>
internal abstract class ItemTransferPanel : IShipPanel
{
	private const int Padding = 40;
	private const int ColumnWidth = 640;

	private static readonly Rectangle Bounds = new Rectangle(260, 130, ColumnWidth * 2 + Padding * 3, 830);

	private readonly IInputService _inputService;
	private readonly ItemListView _cargoList;
	private readonly ItemListView _otherList;

	protected ShipState Ship { get; }
	protected UiCanvas Canvas { get; }

	protected abstract string OtherTitle { get; }
	protected abstract string Hint { get; }

	protected ItemTransferPanel(ShipState ship, UiCanvas canvas, IInputService inputService)
	{
		Ship = ship;
		Canvas = canvas;
		_inputService = inputService;

		int listTop = Bounds.Top + Padding;
		int listHeight = Bounds.Height - Padding * 2;
		_cargoList = new ItemListView(canvas, new Rectangle(Bounds.Left + Padding, listTop, ColumnWidth, listHeight));
		_otherList = new ItemListView(canvas, new Rectangle(Bounds.Left + Padding * 2 + ColumnWidth, listTop, ColumnWidth, listHeight));
	}

	protected abstract IReadOnlyList<ItemRow> GetOtherRows();

	protected abstract void OnCargoItemClicked(ItemInstance item);

	protected abstract void OnOtherRowClicked(int row);

	public void Update()
	{
		if (!_inputService.PrimaryFirePressed())
		{
			return;
		}

		int cargoRow = _cargoList.GetRowAt(_inputService.MousePosition, Ship.Cargo.Items.Count);

		if (cargoRow >= 0)
		{
			OnCargoItemClicked(Ship.Cargo.Items[cargoRow]);
			return;
		}

		int otherRow = _otherList.GetRowAt(_inputService.MousePosition, GetOtherRows().Count);

		if (otherRow >= 0)
		{
			OnOtherRowClicked(otherRow);
		}
	}

	public void Draw()
	{
		IReadOnlyList<ItemRow> cargoRows = GetContainerRows(Ship.Cargo);
		IReadOnlyList<ItemRow> otherRows = GetOtherRows();
		int hoveredCargoRow = _cargoList.GetRowAt(_inputService.MousePosition, cargoRows.Count);
		int hoveredOtherRow = _otherList.GetRowAt(_inputService.MousePosition, otherRows.Count);

		Canvas.Fill(UiCanvas.ScreenBounds, Color.Black * .5f);
		Canvas.Fill(Bounds, new Color(18, 22, 34));
		Canvas.Outline(Bounds, Color.SlateGray, 3);

		_cargoList.Draw(DescribeContainer(Ship.Cargo), cargoRows, hoveredCargoRow);
		_otherList.Draw(OtherTitle, otherRows, hoveredOtherRow);

		ItemInstance hoveredItem = hoveredCargoRow >= 0 ? cargoRows[hoveredCargoRow].Item
			: hoveredOtherRow >= 0 ? otherRows[hoveredOtherRow].Item
			: null;

		DrawFooter(hoveredItem);
	}

	protected static IReadOnlyList<ItemRow> GetContainerRows(ItemContainer container)
	{
		return Enumerable.Range(0, container.Capacity)
			.Select(i => new ItemRow(i < container.Items.Count ? container.Items[i] : null))
			.ToList();
	}

	protected static string DescribeContainer(ItemContainer container)
	{
		return $"{container.Name}  {container.Items.Count} / {container.Capacity}";
	}

	private void DrawFooter(ItemInstance item)
	{
		var position = new Vector2(Bounds.Left + Padding, Bounds.Bottom - 150);

		if (item != null)
		{
			ItemDefinition definition = item.Definition;
			string effects = string.Join(", ", definition.Modifiers.Select(modifier => modifier.Describe()));
			string details = definition.CanPersist ? $"{definition.Rarity}  {effects}" : $"{definition.Rarity}  {effects}  Cannot be stored in the vault";

			Canvas.Text(definition.Description, position, Color.White);
			Canvas.Text(details, position + new Vector2(0, 38), definition.Rarity.ToColor(), UiCanvas.SmallText);
		}

		Canvas.Text($"{Hint}   [E] Close", new Vector2(position.X, Bounds.Bottom - 55), Color.Gray, UiCanvas.SmallText);
	}
}
