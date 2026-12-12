// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.

using Godot;
using Humanizer;
using Polytoria.Creator.Managers;
using Polytoria.Datamodel.Creator;
using Polytoria.Datamodel.Resources;

namespace Polytoria.Creator.UI.Splashes.Components;

public partial class RecentPlaceCard : Button
{
	public ProjectManager.RecentData Data { get; set; }
	public RecentPlaceList ListUI { get; set; } = null!;

	[Export] private Label _placeTitleLabel = null!;
	[Export] private TextureRect _placeIconRect = null!;
	[Export] private Label _recentOpenLabel = null!;
	[Export] private MenuButton _menuLabel = null!;
	private PTImageAsset _iconAsset = new();

	public override void _Ready()
	{
		_placeTitleLabel.Text = Data.PlaceName;
		_recentOpenLabel.Text = Data.LastOpened.Humanize();

		if (Data.IconID is not null)
        {
			_iconAsset.ImageID = (uint)Data.IconID;
        }

		if (_iconAsset.Resource != null)
		{
			OnThumbnailLoaded(_iconAsset.Resource);
		}
		_iconAsset.ResourceLoaded += OnThumbnailLoaded;

		PopupMenu menu = _menuLabel.GetPopup();
		menu.IdPressed += OnMenu;

		base._Ready();
	}

	private void OnThumbnailLoaded(Resource resource)
	{
		_placeIconRect.Texture = (Texture2D)resource;
	}

	private async void OnMenu(long id)
	{
		switch (id)
		{
			case 91: // Remove from Recents
				if (!await CreatorService.Interface.PromptConfirmation("Are you sure you want to remove this from recents? This won't delete the project from your file system")) return;
				await ProjectManager.RemoveFromRecents(Data.FolderPath);
				ListUI.Reload();
				break;
		}
	}

	public override void _Pressed()
	{
		_ = CreatorService.Singleton.CreateNewSession(Data.FolderPath);
		base._Pressed();
	}
}
