# ModFilter

A very basic KSP mod that adds a filter to the editor toolbar to group parts based on the mod they originate from. The mod name for a part is determined by which `GameData` directory the part config originates from. For example, all the stock parts are under the "Squad" filter, since their configs are in `GameData/Squad`.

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

## License

This project is licensed under MIT-0. See [`LICENSE.txt`](LICENSE.txt).
