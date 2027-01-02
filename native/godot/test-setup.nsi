; Installs the Godot preview next to the normal game, for the current user.
Unicode true
!include MUI2.nsh
Name "Lanternfall Preview"
OutFile "${OUT}"
InstallDir "$LOCALAPPDATA\Programs\Lanternfall Preview"
RequestExecutionLevel user
SetCompressor /SOLID lzma
!define MUI_ICON "start\icon.ico"
!define MUI_UNICON "start\icon.ico"
!define MUI_FINISHPAGE_RUN "$INSTDIR\Lanternfall.exe"
!define MUI_FINISHPAGE_RUN_TEXT "Start the preview"
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "English"
!define KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\LanternfallPreview"
Section
  nsExec::Exec 'taskkill /F /IM LanternfallGame.exe'
  Sleep 800
  Delete "$INSTDIR\LanternfallNew.exe"
  RMDir /r "$INSTDIR\data_Lanternfall_windows_x86_64"
  SetOutPath "$INSTDIR"
  File /r "${DIR}\*"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  CreateShortcut "$DESKTOP\Lanternfall Preview.lnk" "$INSTDIR\Lanternfall.exe"
  CreateShortcut "$SMPROGRAMS\Lanternfall Preview.lnk" "$INSTDIR\Lanternfall.exe"
  WriteRegStr HKCU "${KEY}" "DisplayName" "Lanternfall Preview"
  WriteRegStr HKCU "${KEY}" "DisplayIcon" "$INSTDIR\Lanternfall.exe"
  WriteRegStr HKCU "${KEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
SectionEnd
Section "Uninstall"
  nsExec::Exec 'taskkill /F /IM LanternfallGame.exe'
  Sleep 800
  Delete "$DESKTOP\Lanternfall Preview.lnk"
  Delete "$SMPROGRAMS\Lanternfall Preview.lnk"
  RMDir /r "$INSTDIR"
  DeleteRegKey HKCU "${KEY}"
SectionEnd
