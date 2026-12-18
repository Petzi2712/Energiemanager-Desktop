Unicode true
RequestExecutionLevel user
!ifdef SIGN_CERT
 Name "SysDatIQ Energiemanager ${APP_VERSION} (Entwicklung)"
 !uninstfinalize 'signtool sign /sha1 ${SIGN_CERT} /fd SHA256 /tr ${TIMESTAMP_URL} /td SHA256 "%1"' = 0
 !uninstfinalize 'signtool verify /pa /all /tw "%1"' = 0
!else
 !ifndef UNSIGNED_TEST
  !error "Bitte package.py mit explizitem Signaturmodus verwenden."
 !endif
 Name "SysDatIQ Energiemanager ${APP_VERSION} (Testversion, unsigniert)"
!endif
VIProductVersion "${APP_VERSION}.0"
VIAddVersionKey "ProductName" "SysDatIQ Energiemanager"
VIAddVersionKey "FileDescription" "SysDatIQ Energiemanager ${APP_VERSION} – Entwicklungsfassung"
VIAddVersionKey "FileVersion" "${APP_VERSION}.0"
VIAddVersionKey "LegalCopyright" "SysDatIQ"
OutFile "SysDatIQ-Setup-${APP_VERSION}.exe"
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
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\SysDatIQ" "DisplayName" "SysDatIQ Energiemanager ${APP_VERSION}"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\SysDatIQ" "UninstallString" '"$INSTDIR\Entfernen.exe"'
SectionEnd
Section "Uninstall"
 Delete "$DESKTOP\SysDatIQ Energiemanager.lnk"
 DeleteRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\SysDatIQ"
 !include "uninstall.generated.nsh"
 Delete "$INSTDIR\Entfernen.exe"
 RMDir "$INSTDIR"
SectionEnd
