cd /b/o && make -j10 dlls/ntdll/all > /b/make.log 2>&1; echo saida $?; grep -E "error|Error" /b/make.log | head; ls -la dlls/ntdll/x86_64-windows/ntdll.dll
