Unicode true
RequestExecutionLevel user
Name "SysDatIQ Energiemanager 0.1 (Entwicklung)"
OutFile "SysDatIQ-Setup-0.1.exe"
InstallDir "$LOCALAPPDATA\Programs\SysDatIQ"
SetCompressor zlib
!include "MUI2.nsh"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "German"
Section
 SetOutPath "$INSTDIR"
 File /r /x *.pdb "publish\*"
 WriteUninstaller "$INSTDIR\Entfernen.exe"
 CreateShortcut "$DESKTOP\SysDatIQ Energiemanager.lnk" "$INSTDIR\SysDatIQ.exe"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\SysDatIQ" "DisplayName" "SysDatIQ Energiemanager 0.1"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\SysDatIQ" "UninstallString" '"$INSTDIR\Entfernen.exe"'
SectionEnd
Section "Uninstall"
 Delete "$DESKTOP\SysDatIQ Energiemanager.lnk"
 DeleteRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\SysDatIQ"
 !include "uninstall.generated.nsh"
 Delete "$INSTDIR\Entfernen.exe"
 RMDir "$INSTDIR"
SectionEnd
