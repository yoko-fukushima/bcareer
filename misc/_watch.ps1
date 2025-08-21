### SET FOLDER TO WATCH + FILES TO WATCH + SUBFOLDERS YES/NO
    $watcher = New-Object System.IO.FileSystemWatcher
    $watcher.Path = "C:\data\progmate\02_contract\05_shalf\develop\git\PersonnelAssessmentSystem\"
    $watcher.Filter = "*.*"
    $watcher.IncludeSubdirectories = $true
    $watcher.EnableRaisingEvents = $true  

### DEFINE ACTIONS AFTER AN EVENT IS DETECTED
    $action = {
	              & 'C:\Program Files (x86)\MSBuild\12.0\Bin\MSBuild.exe' C:\data\progmate\02_contract\05_shalf\develop\git\PersonnelAssessmentSystem\PersonnelAssessmentSystem.sln /p:DeployOnBuild=true /p:PublishProfile=Local-IIS
              }    
### DECIDE WHICH EVENTS SHOULD BE WATCHED 
    Register-ObjectEvent $watcher "Created" -Action $action
    Register-ObjectEvent $watcher "Changed" -Action $action
    Register-ObjectEvent $watcher "Deleted" -Action $action
    Register-ObjectEvent $watcher "Renamed" -Action $action
    while ($true) {sleep 2}