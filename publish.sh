#!/bin/zsh
set -e

APP_ID=457140
PUBLISHED_FILE_ID=3850667617

if [[ -z "$1" || -z "$2" ]]; then
	echo "usage: ./publish.sh <steam_username> <changenote>"
	exit 1
fi

CHANGENOTE="${2//\\/\\\\}"
CHANGENOTE="${CHANGENOTE//\"/\\\"}"

cd "$(dirname "$0")"
ROOT="$PWD"
SRC="$HOME/Library/Application Support/unity.Klei.Oxygen Not Included/mods/Local/WorldScout"
PACKAGE="$ROOT/Build/workshop/WorldScout"
VDF="$ROOT/Build/workshop/workshop_build_item.vdf"
DESCRIPTION="$(cat "$ROOT/description.txt")"

./deploy.sh

rm -rf "$PACKAGE"
mkdir -p "$PACKAGE"
cp -R "$SRC/." "$PACKAGE/"

cat > "$VDF" <<EOF
"workshopitem"
{
	"appid"           "$APP_ID"
	"publishedfileid" "$PUBLISHED_FILE_ID"
	"contentfolder"   "$PACKAGE"
	"previewfile"     "$ROOT/WorldScout/mod/preview.png"
	"visibility"      "2"
	"title"           "World Scout"
	"description"     "$DESCRIPTION"
	"changenote"      "$CHANGENOTE"
}
EOF

steamcmd +login "$1" +workshop_build_item "$VDF" +quit
