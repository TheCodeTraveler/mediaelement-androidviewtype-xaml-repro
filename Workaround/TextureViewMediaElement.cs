using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;

namespace Repro;

public class TextureViewMediaElement : MediaElement
{
	public TextureViewMediaElement() => AndroidViewType = AndroidViewType.TextureView;
}
