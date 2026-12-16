set TargetPath=%1
set TargetFile=%2

rem echo %TargetPath% > log.txt
rem echo %TargetFile% >> log.txt

copy %TargetPath% "%ProgramFiles%\Team MediaPortal\MediaPortal\plugins\Windows\*"
copy %TargetPath% "..\Release\plugins\Windows\*"