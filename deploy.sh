#!/bin/zsh
set -e

dotnet build WorldScout/WorldScout.csproj -c Release

DEST="$HOME/Library/Application Support/unity.Klei.Oxygen Not Included/mods/Local/WorldScout"
rm -rf "$DEST"
mkdir -p "$DEST"

cp Build/bin/WorldScout/Release/net48/WorldScout.dll "$DEST/"
cp -R WorldScout/mod/. "$DEST/"

echo "Deployed to ONI mods directory"
