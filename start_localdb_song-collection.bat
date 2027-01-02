@ECHO OFF

:: Can move to the following location to always run the batch file when Windows starts. C:\Users\billadams\AppData\Roaming\Microsoft\Windows\Start Menu\Programs\Startup

ECHO Starting LocalDB ^for Song Collection...

sqllocaldb start "SongCollection"

PAUSE