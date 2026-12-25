using CommunityToolkit.Maui.Views;

var mediaElement = (MediaElement)new Repro.VideoView().Content;
Console.WriteLine($"XAML: AndroidViewType = {mediaElement.AndroidViewType}");
