// start.cpp - starts the game with the settings that have to be in place before it runs. It will become the launcher.
#include <windows.h>
#include <string>
int WINAPI wWinMain(HINSTANCE, HINSTANCE, LPWSTR args, int) {
  wchar_t me[MAX_PATH]; GetModuleFileNameW(0, me, MAX_PATH); std::wstring dir = me; dir.resize(dir.rfind(L'\\') + 1); std::wstring exe = dir + L"LanternfallNew.exe", cmd = L"\"" + exe + L"\" " + args;
  SetEnvironmentVariableW(L"DOTNET_GCgen0size", L"1800000");          // small steps: little memory held, and tidying up is over at once
  STARTUPINFOW si = {sizeof si}; PROCESS_INFORMATION pi; if (!CreateProcessW(exe.c_str(), &cmd[0], 0, 0, 0, 0, 0, dir.c_str(), &si, &pi)) { MessageBoxW(0, L"The game could not be started. Please install it again.", L"Lanternfall", MB_ICONWARNING); return 1; }
  AllowSetForegroundWindow(pi.dwProcessId); if (GetEnvironmentVariableW(L"LF_SHOT", 0, 0)) WaitForSingleObject(pi.hProcess, INFINITE); CloseHandle(pi.hThread); CloseHandle(pi.hProcess); return 0;
}
