#!/usr/bin/env bash
# Run with bash to prepare tools. Source this file for subsequent commands.
set -e
base=/workspace/scratch
export XDG_DATA_HOME="$base/.local/share"
export DOTNET_ROOT="$base/dotnet" DOTNET_CLI_HOME="$base" NUGET_PACKAGES="$base/packages" TMPDIR="$base/emtemp" DOTNET_NOLOGO=1
export LD_LIBRARY_PATH="$base/installer/usr/lib/x86_64-linux-gnu${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
export NSISDIR="$base/installer/usr/share/nsis"
export PATH="$DOTNET_ROOT:$base/installer/usr/bin:$PATH"
mkdir -p "$TMPDIR" "$DOTNET_ROOT"
if [ "$(dotnet --version 2>/dev/null || true)" != 10.0.405 ]; then
  curl -fsSL https://builds.dotnet.microsoft.com/dotnet/Sdk/10.0.405/dotnet-sdk-10.0.405-linux-x64.tar.gz -o "$TMPDIR/sdk.tgz"
  echo "04194d97c08e371b9a91fa0617ad23dc6b228d3f7c776201c01af1433d569f95f3f30c88c6617c3bbc70f54eb8b4c4333a8b02bdb3ec80fb684dce54e2a37da5  $TMPDIR/sdk.tgz" | sha512sum -c -
  tar xzf "$TMPDIR/sdk.tgz" -C "$DOTNET_ROOT"
fi
if [ ! -x "$base/installer/usr/bin/makensis" ] || [ ! -x "$base/installer/usr/bin/wixl" ]; then
 (
  cd "$TMPDIR"
  mkdir -p lists/partial
  echo 'deb [signed-by=/usr/share/keyrings/debian-archive-keyring.gpg] https://deb.debian.org/debian trixie main' > sources.list
  cat > apt.conf <<APT
Dir::Etc::sourcelist "$TMPDIR/sources.list";
Dir::Etc::sourceparts "-";
Dir::State::lists "$TMPDIR/lists";
Dir::Cache "$TMPDIR";
APT
  export APT_CONFIG="$TMPDIR/apt.conf"
  apt-get update
  apt-get download nsis nsis-common 7zip wixl wixl-data msitools libgcab-1.0-0 libmsi-1.0-0 libgsf-1-114 libgsf-1-common
  for i in nsis_*.deb nsis-common_*.deb 7zip_*.deb wixl*.deb msitools_*.deb libgcab*.deb libmsi*.deb libgsf*.deb; do dpkg-deb -x "$i" "$base/installer"; done
 )
fi
if [ "${BASH_SOURCE[0]}" = "$0" ] && [ -f Energiemanager-Desktop.slnx ]; then
 dotnet restore -p:NuGetAuditMode=all
fi
