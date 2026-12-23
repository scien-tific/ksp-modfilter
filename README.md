# ModFilter

I went a little silly with modding the game, and now I have hundreds of parts to keep track of. Mods like [VABOrganizer](https://github.com/KSPModStewards/VABOrganizer) certainly help, but I wanted an easy and automated way to tell which mod is responsible for which part, which makes it easier to reason about which mods I'm actually using. ModFilter is a tiny KSP mod that aims to do just that. It adds a filter to the editor toolbar to group parts based on the mod they originate from. A part's mod is determined by the `GameData` directory the part config originates from. For example, all the stock parts are under the "Squad" filter, since their configs are in `GameData/Squad`.

## Building (so I don't forget)

This mod uses [KSPBuildTools](https://github.com/KSPModdingLibs/KSPBuildTools) to link to the game DLLs. This means you need to configure it with a path to the game installation to link to. There are [many ways](https://kspbuildtools.readthedocs.io/en/stable/msbuild/ksp-install.html) to do that, but the best would probably be to set the `KSPBT_GameRoot` MSBuild property in a `.user` file. Simply create a new file called `ModFilter.csproj.user` and place it in the `Source` directory. The contents of the file should look like this:

```xml
<Project>
  <PropertyGroup>
    <KSPBT_GameRoot>ROOT_PATH</KSPBT_GameRoot>
  </PropertyGroup>
</Project>
```

Replace `ROOT_PATH` with the full path to the KSP installation to link to and you're all set. Now just call `dotnet build`, or to build with the release configuration, `dotnet build -c Release`. KSPBuildTools will put the built DLL into the `GameData/ModFilter` folder, which already contains everything else the mod needs, so just copy the entire thing into your KSP installation and it should all work.

## Configuring

The mod can be configured with `.cfg` files. You can change the filter's icon, color and display name with the `MODFILTER_CONFIG` node. Note that the mod only applies the first one of these it finds, so don't create new nodes of this type. Instead, either edit [modfilter.cfg](GameData/ModFilter/modfilter.cfg) directly or use a [ModuleManager](https://github.com/sarbian/ModuleManager) patch. The `MODFILTER_CONFIG` node looks like this:

```
MODFILTER_CONFIG {
  filterName = ModFilter
  color = 0.25, 1.0, 0.75
  iconUrl = ModFilter/icon
}
```

You can also add custom icons for your favorite mods with `MODFILTER_ICON` nodes. Each of them contains a mod name to apply the icon to and the URL of the new icon to apply. The `MODFILTER_ICON` node looks like this:

```
MODFILTER_ICON {
  modName = MyMod
  iconUrl = MyMod/Icons/modfilter-icon
}
```

## License

This project is licensed under MIT-0. See [LICENSE.txt](LICENSE.txt).
