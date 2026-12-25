using CommunityToolkit.Maui.Views;

var mediaElement = (MediaElement)new Repro.VideoView().Content;
Console.WriteLine($"Workaround: AndroidViewType = {mediaElement.AndroidViewType}");
