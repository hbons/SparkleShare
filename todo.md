# todolist
## common
- [ ] Check libavatar
- [ ] Handle // ?? comments
- [x] Customize images per platform (EventLog.cs, StatusIcon.cs ...)
- [ ] Check // TODO
- [ ] implement platform dependant Controller.cs InstallProtocolHandler
## macos
- [ ] old config is in .config, new is in application.library...
      if new is empty move old to new if old exists
## windows
- [x] delete unnecessary avalonia installer.wixproj, files should be in .../Windows/installer
- [x] adjust bump-version scripts for avalonia installer
- [x] open crashlog on unhandled exception
- [x] dont locally catch exception when execution local commands, this results in a chrashlog file
- [x] git_scm update to latest
- [x] add debug switch to switch directories/config to not compromise productive installation
- [x] git url syntax
- [ ] deactivate/replace notification service -> was not active, so not so important

## avaloniagui
- [ ] Add icons to Recent changes
- [ ] Add Debug Logger output
- [ ] Use different icons for platforms
- [ ] Implement spinner icon