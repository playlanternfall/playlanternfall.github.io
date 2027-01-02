; Installs the Godot battle test next to the normal game, for the current user.
Unicode true
!include MUI2.nsh
Name "Lanternfall Battle Test"
OutFile "${OUT}"
InstallDir "$LOCALAPPDATA\Programs\Lanternfall Battle Test"
RequestExecutionLevel user
SetCompressor /SOLID lzma
!define MUI_ICON "..\own\icon.ico"
!define MUI_UNICON "..\own\icon.ico"
!define MUI_FINISHPAGE_RUN "$INSTDIR\LanternfallTest.exe"
!define MUI_FINISHPAGE_RUN_TEXT "Start the battle test"
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "English"
!define KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\LanternfallBattleTest"
Section
  nsExec::Exec 'taskkill /F /IM LanternfallTest.exe'
  Sleep 800
  SetOutPath "$INSTDIR"
  File /r "${DIR}\*"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  CreateShortcut "$DESKTOP\Lanternfall Battle Test.lnk" "$INSTDIR\LanternfallTest.exe"
  CreateShortcut "$SMPROGRAMS\Lanternfall Battle Test.lnk" "$INSTDIR\LanternfallTest.exe"
  WriteRegStr HKCU "${KEY}" "DisplayName" "Lanternfall Battle Test"
  WriteRegStr HKCU "${KEY}" "DisplayIcon" "$INSTDIR\LanternfallTest.exe"
  WriteRegStr HKCU "${KEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
SectionEnd
Section "Uninstall"
  nsExec::Exec 'taskkill /F /IM LanternfallTest.exe'
  Sleep 800
  Delete "$DESKTOP\Lanternfall Battle Test.lnk"
  Delete "$SMPROGRAMS\Lanternfall Battle Test.lnk"
  RMDir /r "$INSTDIR"
  DeleteRegKey HKCU "${KEY}"
SectionEnd
