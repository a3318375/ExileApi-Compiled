Compiled ExileAPI
==================

### 简体中文菜单

本分支基于上游 v330.10。下载中文版，在 Windows 上解压后运行 `Loader.exe`，按 **F12** 打开或收起菜单。插件列表同时显示中文功能名和英文插件名。[下载简体中文版 ZIP](https://github.com/a3318375/ExileApi-Compiled/archive/refs/heads/zh-cn-menu.zip)

菜单中的游戏术语参照流亡编年史简体版。译文位于 `localization/zh-CN`，此分支的 GitHub Actions 使用 Windows 从对应的英文版本重新生成中文发行包。[流亡编年史](https://poedb.tw/cn/)

已安装 **Ninja Price** 的玩家，可以单独更新这个插件，让地上未鉴定传奇的候选名称显示为简体中文。压缩包内附源码版和 DLL 版的覆盖说明。[下载地面传奇中文名补丁](https://raw.githubusercontent.com/a3318375/ExileApi-Compiled/zh-cn-menu/optional/Ninja-Price-zh-CN.zip)

It is highly recommended that you use the [limited user method explained here](https://www.ownedcore.com/forums/mmo/path-of-exile/poe-bots-programs/676345-run-poe-limited-user.html).

This reads the memory of the Path of Exile client application and displays it on transparent overlay.

### Donation Info
Crypto:
* BTC: bc1qke67907s6d5k3cm7lx7m020chyjp9e8ysfwtuz
* ETH: 0x3A37B3f57453555C2ceabb1a2A4f55E0eB969105

### Keyboard Info

* Press F12 to show / hide the Menu

### Available features

* Health bars
* Flask manager
* Icons on minimap & large map
* Latency & fps info
* Advenced tooltip: item level, item mods, weapon DPS
* XP rate
* Preload alerts
* DPS meter
* Floating combat display
* Monster kill counter with session
* Highly customizable via the menu
* Radar (Map hack)

### Requirements

* Require Microsoft Visual C++ 2015 Redistributable
* .NET 10.0
* Path of Exile should be running in Windowed or Windowed Fullscreen mode (the pure Fullscreen mode does not let PoeHUD draw anything over the game window)
* Windows Aero transparency effects must be enabled. (If you get a black screen this is the issue)
* DirectX 9 redistributable.
* Windows scaling usually needs to be set to 100%
