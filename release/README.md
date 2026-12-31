## release

General directory for the release process.

Mirrors the `BepInEx` directory tree such that it can be zipped into `BepInEx - SCPlus v{version} {platform}.zip`.

Structure:  
- release  
	- `README.md`
	- `BepInEx - SCPlus v{version} {platform}.zip`
	- zip
		- BepInEx
			- patchers
				- SCPlus
					- `SCPlus_patcher.dll`
			- plugins
				- SCPlus
					- `SCPlus.dll` (naming scheme not preserved for backwards compatibility)

As the structure is not mirrored into the repository, it will be created on build, if missing.

When building, <b>both</b> `Plugin` and `Patcher` must be built (order independent) if they have both had
changes since last build, or if they're being built for the first time. Otherwise, building the one who
had last changed will suffice.

The most correct way would have been to have two separate projects, but whatever.