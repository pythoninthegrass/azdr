# Azure Dreams Reversed

A Unity/WebGL recreation of the PlayStation game *Azure Dreams* (NTSC-U `SLUS_006.14`). Thanks to [tecbravin and Azure Dreams Reimagined](https://github.com/tecbravin/azure-dreams-reimagined) for the WebGL implementation and the groundwork for this project.

The [Unlicense](LICENSE) applies to this project's own contributions. Upstream code, third-party packages, and game assets retain their existing terms.

## Quickstart

1. Clone `https://github.com/pythoninthegrass/azdr` and enter the `azdr` directory.
2. Run `task bundle:restore` to download and verify the Unity assets. If you have the matching ZIP, run `task bundle:restore ARCHIVE=/path/to/unity-assets.zip`.
3. Open the project in Unity **6000.6.7f1**, then open `Assets/AzureDreams/Scenes/ReimaginedDemo.unity` and press Play.

## Development

Run `task check` for compilation and EditMode tests, or `task build TAG=local` for a WebGL export. See the [development guide](docs/development.md) for the project layout and [release workflow](docs/development.md#release-workflow) for packaging and publishing.

The [static recompilation project](recomp/README.md) lives in `recomp/`. Its setup covers the native build and reverse-engineering tools.

## Unity references

See [Unity references](docs/unity.md) for the Editor version and manual links.

## Project backlog

Run `backlog task list` from the repository root or browse [Backlog.md](backlog/).
