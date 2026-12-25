# `MediaElement.AndroidViewType` can't be set in XAML on .NET MAUI 11

CommunityToolkit.Maui.MediaElement 13.0.0, .NET MAUI 11.0.20. No MAUI workload is needed.

`AndroidViewType` has an `init` accessor. The XAML source generator, the default in .NET MAUI 11, assigns it after it creates the object, so the app doesn't compile.

## Bug

```bash
dotnet build Xaml
```

Expected: the build succeeds.

Actual:

```
Xaml/VideoView.xaml(6,3): error CS8852: Init-only property or indexer 'MediaElement.AndroidViewType' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor.
```

## Control: the same property in a C# object initializer

```bash
dotnet run --project CSharp
```

```
C#: AndroidViewType = TextureView
```

## Workaround: set it in the constructor of a subclass, and use the subclass in XAML

```bash
dotnet run --project Workaround
```

```
Workaround: AndroidViewType = TextureView
```

Issue: CommunityToolkit/Maui#3613 (https://github.com/CommunityToolkit/Maui/issues/3613)
