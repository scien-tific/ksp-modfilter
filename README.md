# ModFilter

I went a little silly with KSP modding, and now I have hundreds of parts to keep track of. Things like [VABOrganizer](https://github.com/KSPModStewards/VABOrganizer) certainly help, but I wanted a simple and automated way to tell which mod is responsible for which part, which makes it easier to reason about which mods I'm actually using. ModFilter is a tiny addon that aims to do just that. In a nutshell, it:

- Adds a filter to the craft editor's advanced toolbar to group parts based on the mod that added them.
- Lists a part's mod in the manufacturer section of the part's tooltip.
- Allows for light customization with `.cfg` files.

A part's mod is determined by the `GameData` directory the part config originates from. For example, all the stock parts are under the "Squad" filter, since their configs are in `GameData/Squad`.

## Building

This mod depends on [Harmony](https://github.com/KSPModdingLibs/HarmonyKSP), so make sure it's installed before attempting to build. You also need to configure [KSPBuildTools](https://github.com/KSPModdingLibs/KSPBuildTools) with a path to the game installation to link to the game DLLs. There are [many ways](https://kspbuildtools.readthedocs.io/en/stable/msbuild/ksp-install.html) to do that, but the best would probably be to provide the `KSPBT_GameRoot` MSBuild property either from the command line or from a `.user` file. From the command line it's as simple as passing `-p:KSPBT_GameRoot=ROOT_PATH` to `dotnet build`. To set the property from a `.user` file, create a new file called `ModFilter.csproj.user` and place it in the `Source` directory. The contents of the file should look like this:

```xml
<Project>
  <PropertyGroup>
    <KSPBT_GameRoot>ROOT_PATH</KSPBT_GameRoot>
  </PropertyGroup>
</Project>
```

Replace `ROOT_PATH` with the full path to the KSP installation to link to and you're all set. Now just call `dotnet build -c Release`, or to build with the debug configuration, `dotnet build -c Debug`. KSPBuildTools will put the built DLL into the `GameData/ModFilter` folder, which already contains everything else the mod needs, so just copy the entire thing into your KSP installation and it should all work.

## Configuring

The mod can be configured with `.cfg` files. You can change the filter's icon, color and display name in the `MODFILTER_CONFIG` node. Note that the mod only looks for this node in [modfilter.cfg](GameData/ModFilter/modfilter.cfg), so creating new nodes of this type has no effect. Instead, either edit the file directly or preferably use a [ModuleManager](https://github.com/sarbian/ModuleManager) patch. The `MODFILTER_CONFIG` node looks like this:

```
MODFILTER_CONFIG {
  filterName = ModFilter
  color = 0.25, 1.0, 0.75
  iconUrl = ModFilter/icon
}
```

You can also add custom icons for your favorite mods with `MODFILTER_ICON` nodes. Each of them contains a mod name to apply the icon to and the URL of the new icon to apply. Unlike the main config node, these nodes can be added from anywhere. A `MODFILTER_ICON` node looks like this:

```
MODFILTER_ICON {
  modName = MyMod
  iconUrl = MyMod/Icons/modfilter-icon
}
```

## License

This project is licensed under MIT-0. See [LICENSE.txt](LICENSE.txt).
