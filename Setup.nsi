Unicode true
RequestExecutionLevel user
!include "MUI2.nsh"
!include "LogicLib.nsh"
!include "x64.nsh"
!ifdef LOCAL_TEST
 !define LABEL "SysDatIQ Lokaltest"
 !define PRODUCT_ID "SysDatIQ-Lokaltest"
!else
 !define LABEL "SysDatIQ Energiemanager"
 !define PRODUCT_ID "SysDatIQ"
!endif
!define ARP "Software\Microsoft\Windows\CurrentVersion\Uninstall\${PRODUCT_ID}"
!ifdef SIGN_CERT
 Name "${LABEL} ${APP_VERSION}"
 !uninstfinalize 'signtool sign /sha1 ${SIGN_CERT} /fd SHA256 /tr ${TIMESTAMP_URL} /td SHA256 "%1"' = 0
 !uninstfinalize 'signtool verify /pa /all /tw "%1"' = 0
!else
 !ifndef UNSIGNED_TEST
  !error "Bitte package.py mit explizitem Signaturmodus verwenden."
 !endif
 Name "${LABEL} ${APP_VERSION} (Testversion, unsigniert)"
 !define MUI_WELCOMEPAGE_TEXT "Diese unsignierte Testversion wird für dein Benutzerkonto installiert. Verwende nur Testdaten. Bei einer Windows-Sicherheitsblockierung brich den Test ab und lasse den Schutz aktiviert."
!endif
VIProductVersion "${APP_VERSION}.0"
VIAddVersionKey "ProductName" "${LABEL}"
VIAddVersionKey "FileDescription" "${LABEL} ${APP_VERSION} – Installation"
VIAddVersionKey "FileVersion" "${APP_VERSION}.0"
VIAddVersionKey "LegalCopyright" "SysDatIQ"
OutFile "SysDatIQ-Setup-${APP_VERSION}.exe"
InstallDir "$LOCALAPPDATA\Programs\${PRODUCT_ID}"
SetCompressor zlib
ShowInstDetails show
!define MUI_ABORTWARNING
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_RUN "$INSTDIR\SysDatIQ.exe"
!define MUI_FINISHPAGE_RUN_TEXT "${LABEL} starten"
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "German"

Function .onInit
 ${IfNot} ${RunningX64}
  MessageBox MB_OK|MB_ICONSTOP "Diese Version benötigt Windows x64." /SD IDOK
  Abort
 ${EndIf}
 SetRegView 64
 SetShellVarContext current
FunctionEnd

Section "Installation"
 SetOutPath "$INSTDIR"
 File /r /x *.pdb "publish\*"
 WriteUninstaller "$INSTDIR\Entfernen.exe"
 CreateShortcut "$DESKTOP\${LABEL}.lnk" "$INSTDIR\SysDatIQ.exe"
 CreateShortcut "$SMPROGRAMS\${LABEL}.lnk" "$INSTDIR\SysDatIQ.exe"
 WriteRegStr HKCU "${ARP}" "DisplayName" "${LABEL} ${APP_VERSION}"
 WriteRegStr HKCU "${ARP}" "DisplayVersion" "${APP_VERSION}"
 WriteRegStr HKCU "${ARP}" "Publisher" "SysDatIQ"
 WriteRegStr HKCU "${ARP}" "DisplayIcon" "$INSTDIR\SysDatIQ.exe"
 WriteRegStr HKCU "${ARP}" "InstallLocation" "$INSTDIR"
 WriteRegStr HKCU "${ARP}" "UninstallString" '"$INSTDIR\Entfernen.exe"'
 WriteRegDWORD HKCU "${ARP}" "NoModify" 1
 WriteRegDWORD HKCU "${ARP}" "NoRepair" 1
SectionEnd

Section "Uninstall"
 SetRegView 64
 SetShellVarContext current
 Delete "$DESKTOP\${LABEL}.lnk"
 Delete "$SMPROGRAMS\${LABEL}.lnk"
 DeleteRegKey HKCU "${ARP}"
 !include "uninstall.generated.nsh"
 Delete "$INSTDIR\Entfernen.exe"
 RMDir "$INSTDIR"
SectionEnd
