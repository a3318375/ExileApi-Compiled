# Windows 交接：流放之路 HUD 简体中文分支

2026-11-30 对齐英文上游 v330.11（`99e237f`）。小地图图标新增忽略列表、按稀有度隐藏潜伏地下的军团怪物、隐藏军团宝箱。Skill DPS 的「字号缩放」以 HUD 核心字号为基准，原「字号」收藏在载入时迁移到新项。

2026-11-29 已在 v330.10 的 Windows 游戏内展开 PickIt 普通物品规则、选择 `(Default) Normal` 并再次展开，HUD 持续运行。Ninja Price 的橙色地面标签显示「普兰德斯之印」，价格数字可见。v330.11 的游戏内复核可沿用下列步骤。

## 取得代码与补丁

在 Windows 新工作目录用 PowerShell 克隆中文分支：

```powershell
git clone --branch zh-cn-menu https://github.com/a3318375/ExileApi-Compiled.git
cd ExileApi-Compiled
```

分支内已有可运行的 Windows 文件，启动入口为 `Loader.exe`，设置热键为 **F12**。已有 Ninja Price 的安装需要单独应用可选补丁，按该插件当前的源码或 DLL 安装方式二选一。[插件覆盖说明](localization/ninja-price/使用说明.txt) · [补丁 ZIP](optional/Ninja-Price-zh-CN.zip)

## 已交付

| 项目 | 实现与维护入口 | Windows 自动验证 |
| --- | --- | --- |
| F12 菜单 | 核心设置、内置插件设置、提示和帮助已汉化，侧栏保留英文插件名，已有收藏路径可迁移。改词从 [翻译词表](localization/zh-CN) 入手。[构建工具](localization/build) 从固定版本的英文发行文件生成中文 DLL。 | 加载程序集，检查中文字体、收藏路径，绘制帮助和插件选择界面。[工作流记录](https://github.com/a3318375/ExileApi-Compiled/actions/runs/46209950644) |
| PickIt「普通物品规则」闪退 | 首次打开时初始化规则列表，空列表显示提示，选中文件后关闭下拉框。发布提交 `ecc0065`。[修复代码](localization/build/PickItRules.cs) | 覆盖目录缺失、空列表、重载默认与自定义规则、模拟点击和选中后关闭弹窗。[回归记录](https://github.com/a3318375/ExileApi-Compiled/actions/runs/46209228731) |
| Ninja Price 地面传奇名 | 截图中的橙底黑字来自 Ninja Price 的未鉴定传奇候选标签。补丁在排版前翻译候选名，估价和提示音继续用原标识。词表含 1,430 项，缺词时显示原文。插件上游固定到 `exApiTools/Get-Chaos-Value@ff6ac785`。[显示补丁与词表](localization/ninja-price) | 对打包的 DLL 检查「普兰德斯之印」「法师之血」「猎首」、仿品和缺词回退。[工作流记录](https://github.com/a3318375/ExileApi-Compiled/actions/runs/46209855802) |

## 游戏内待复核

1. **PickIt**：打开 F12 → 物品拾取（PickIt）→ 拾取规则 → 普通物品规则。点开下拉框，选 `(Default) Normal`，再打开一次。预期 HUD 持续运行，已选规则仍然可见。若仍闪退，记录发生在“展开”还是“选中”，保留当次 HUD 日志。
2. **地面传奇名**：应用可选补丁并重启 HUD，沿用原先会显示英文传奇名的 Ninja Price 设置。遇到未鉴定传奇时，检查橙色标签的文字和右上角价格。原截图的 `Perandus Blazon` 应显示为「普兰德斯之印」。遇到多个候选时，检查名称能否完整读出。若仍看到英文，先确认 HUD 实际加载的插件目录和版本。[流亡编年史词条](https://poedb.tw/cn/Perandus_Blazon)
3. **地图上的英文指引**：这条反馈仍缺可定位的原词和画面。再次出现时，记下英文、所在位置（小地图旁或大地图上）和当时启用的插件，再追踪绘制文字的位置。目前确认属于 Ninja Price 的只有上述地面传奇标签。

后续游戏术语沿用流亡编年史的简体译名。Linux 服务器仅用于读写代码和 Git 操作，禁止安装软件、编译或测试。自动构建和回归验证使用仓库内的 GitHub Windows 工作流。[简体术语来源](https://poedb.tw/cn/) · [菜单工作流](.github/workflows/zh-cn-menu.yml) · [掉落名称工作流](.github/workflows/ninja-price-zh-cn.yml)
