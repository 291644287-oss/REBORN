# REBORN ArmourBase V1：新基地状态与验收文档

> 版本：1.0  |  日期：2026-08-14  |  状态：核心单机可玩版本已跑通  
> 最高约束：本对话及所有衍生文档禁止出现图片、图片识别与图片生成内容，流程图一律使用文字/Mermaid 表述。

## 1. 当前基线

- 底子：Armour / Multiplayer-FPS（免费，MIT 授权），保留其工程目录，但本轮核心玩法由 `Assets/_REBORN` 自建实现。
- Unity：6000.0.81f1，编辑器路径 `D:\UnityEditors\6000.0.81f1\Editor\Unity.exe`。
- 项目路径：`D:\FPS-小时钟模拟器\游戏demo\FPS-REBORN-ArmourBase`。
- 正式场景：`Assets/_REBORN/Scenes/REBORN_Main.unity`。
- 测试构建：`Builds/REBORN_Win/REBORN.exe`。

## 2. 已验证结果

| 检查项 | 结果 | 依据 |
| --- | --- | --- |
| 脚本编译 | 通过，无 CS 错误 | `Logs/editsmoke3.log` |
| 编辑模式冒烟 | SMOKE_OK | `Logs/edit_smoke_result.txt` |
| Windows 构建 | REBORN_BUILD_OK | `Logs/build-win2.log` |
| 玩家端自动验收 | REBORN_SMOKE_OK_STATE_Playing | `Logs/player-smoke2.log` |

自动验收方式：给 `REBORN.exe` 加 `-reborn-smoke` 参数，会自动进入一局游戏、生成地图和 Bot，运行约 8-12 秒后写入结果并退出。该参数不影响正常游玩。

## 3. 已实现功能

### 3.1 主流程
- 主菜单：选择地图、Bot 数量、Bot 模式、保存设置、开始游戏、返回主菜单。
- 死亡结算：本局击杀、阵亡、最高连杀、命中率、对局时长，可重新开始或返回主菜单。
- 存档：地图、Bot 数量、Bot 模式通过 PlayerPrefs 保存，启动时读取。

### 3.2 武器系统
- 三把武器：1 步枪、2 手枪、3 狙击，模型不同。
- 准心颜色：步枪绿色、手枪黄色、狙击红色。
- 狙击右键开镜：黑幕遮罩、十字线、FOV 缩小。
- R 换弹：武器下沉动画，换弹期间不可射击。
- 准心随射击/移动扩散，右键瞄准收紧。
- 武器数值使用 ScriptableObject 资产：`Assets/_REBORN/Resources/Weapons`。
- 头/身体/腿分部位伤害，狙击打头一枪致命。

### 3.3 地图系统
- 三张运行时生成地图：城市竞技场、荒漠遗迹、丛林遗迹。
- 三路结构：中路、A 大、B 大、A 小、B 小。
- 包含包点、二楼、斜坡、掩体、通道、房间、高低差。
- 地图通过 NavMeshSurface 运行时生成寻路。
- 主菜单和 Tab 菜单都可切换地图。

### 3.4 Bot AI
- 小 Bot 与大 Bot 两种，大 Bot 血量和伤害更高。
- 巡逻、索敌、追击、搜索、攻击五态循环。
- 四种模式：巡逻作战、横移射击、追踪射击、蹲拉射击。
- 头/身体/腿分部受击，部位倍率：头 2.2、腿 0.65。
- 修复了 Bot 射线命中自身导致“看到玩家但不攻击”的问题。

### 3.5 UI
- 全中文 UI。
- 左上角实时小地图：玩家黄色点、Bot 红色点，随 Bot 移动更新。
- HUD：血量、弹药、武器名、地图名、击杀、连杀。
- Tab 菜单：地图、Bot 数量、Bot 模式、保存、继续游戏。
- 死亡结算界面。

## 4. 操作方式

- Unity 中打开 `Assets/_REBORN/Scenes/REBORN_Main.unity`，点击 Play。
- 主菜单点“开始游戏”。
- WASD 移动，Shift 奔跑，空格跳跃，鼠标转向。
- 1/2/3 切枪，R 换弹，右键开镜（仅狙击），左键射击，Tab 打开设置。

## 5. 尚未完成 / 风险

- 多人联机、登录、房间列表、创建房间尚未接线；Armour 的 Photon 底子保留，后续按需接入。
- 手枪和狙击目前是程序化几何模型；步枪使用 Armour 自带 AK-47。上架 Steam 前需替换/审计模型授权。
- 地图为程序化几何体，美术精度还不是最终品质。
- 建造系统 U/I/O 已实现；占点/胜负目标、玩家自定义地图尚未接入。
- Steam 版权审计尚未完成，Photon/Standard Assets/Armour 自带模型与音频需要逐项登记。
- Bot 平衡性待调：自动验收中站桩玩家可能较快被 Bot 击杀，正式游玩建议移动和利用掩体。

## 6. 架构图

```mermaid
flowchart TB
    Menu[主菜单] --> GM[RebornGameManager]
    GM --> Map[MapBuilder: 城市/荒漠/丛林]
    GM --> Bot[RebornBotController: 巡逻/索敌/攻击]
    GM --> Player[RebornPlayer: 移动/血量/死亡]
    GM --> Weapon[WeaponSystem: 三武器/换弹/开镜/部位伤害]
    GM --> UI[RebornUI: HUD/小地图/Tab/死亡结算]
    GM --> Save[RebornSave: 配置存档]
    Map --> Nav[NavMeshSurface 运行时寻路]
    Bot --> Target[玩家目标]
    Weapon --> Damage[BotPart 头/身/腿]
```

## 7. 下一步建议

1. 玩家实际进入场景试玩，记录手感问题。
2. 接入 Armour 的多人底层，先做房间/大厅。
3. 替换商用授权枪模和音效，完成资源审计。
4. 做真正的地图美术资产，替换程序化方块。
5. 每周一次整体备份，备份目录见下方说明。
## 8. 备份记录

- 首次基线备份：`D:\FPS-小时钟模拟器\游戏demo\备份\REBORN-ArmourBase-20260814-0558`
- 最终稳定备份：`D:\FPS-小时钟模拟器\游戏demo\备份\REBORN-ArmourBase-Final-20260814-0601`
- 备份范围：整个项目，排除 Library、Temp、Logs、Builds、UserSettings 等可再生目录。
- 桌面快捷方式：`REBORN(重生)-ArmourBase.lnk`，指向 `Builds/REBORN_Win/REBORN.exe`。
## 9. 2026-08-14 修复记录

- 准心、命中标记、受伤红屏从 HUD 局部面板移到 Canvas 全屏中心，准心恢复屏幕正中。
- 游戏窗口标题改为“REBORN 重生射击训练”。
- 修复后已通过 `SMOKE_OK`、`REBORN_BUILD_OK`、`REBORN_SMOKE_OK_STATE_Playing` 三轮验证。
## 10. 2026-08-14 第二轮修复

- 枪械后坐力整体下调：步枪 0.6/0.3，手枪 0.45/0.2，狙击 1.6/0.9。
- 新增 Unity 菜单 `REBORN -> 武器数值调整`，可直接修改三把枪的伤害、弹匣、射速、换弹、散布、后坐力并保存。
- 地图重做为 230 x 170 大型竞技场：中央建筑、二楼平台、高架走道、四座塔楼、A/B 包点、四路掩体、更多房间。
- 人物头顶新增世界空间血条，与 HUD 血条同步。
- U/I/O 建造系统恢复：U 墙、I 掩体箱、O 平台；建造模式左键放置、右键拆除、Q 或 1/2/3 退出。
- 验证：SMOKE_OK、REBORN_BUILD_OK、REBORN_SMOKE_OK_STATE_Playing。
## 11. 2026-08-14 第三轮修复（V3）

- 武器数值面板改为单例，回到主菜单不再叠加多个面板；开局自动收起面板。
- 底部 HUD 血条加大为 400 x 24，文字加大，开局即显示并随受击实时更新。
- Bot 修复：出生点用 NavMeshAgent.Warp 精确落位，索敌范围扩到 80 米、攻击距离扩到 42 米；NavMesh 不可用时自动切直线移动，巡逻、追击、横移都有后备路径。
- Bot 开火改为每次必出枪口火光与弹道，命中伤害仍按命中率判定；火光和弹道尺寸加大，便于肉眼确认攻击动作。
- 地图继续按三路竞技结构升级：新增中路走廊、中路高位平台、A 小/B 小高架通道、四角二层房间、包点高位平台与背墙；默认 Bot 出生位增加一个 8 米附近的近点，方便验证索敌。
- 地图名改为中文：城市竞技场、荒漠遗迹、丛林遗迹。
- 本轮验证：REBORN_BUILD_OK，玩家端 REBORN_SMOKE_OK_STATE_Playing，且日志出现 REBORN_BOT_ATTACK（Bot_2 在 8.0/7.2/4.5/3.2 米连续开火），无异常。
## 12. 2026-08-14 第四轮修复（V4）

- 新增游戏内准心设置面板：主菜单和 Tab 菜单都有“准心设置”，参考 Valorant 常用参数（颜色、粗细、长度、间距、中心点、黑色描边、透明度、扩散缩放），实时预览并保存到 PlayerPrefs。
- HUD 新增“Bot 存活 x / y”实时计数，方便确认 Bot 是否全部生成。
- 全歼 Bot 后弹出结算页：“全歼 Bot，训练完成”，显示本局统计，可重新开始或返回主菜单。
- Bot 生成日志 REBORN_BOT_SPAWN 显示请求数量与总数量（含 1 个大 Bot）；出生点 Warp 失败会自动落到地面重试。
- 新增自动验收模式 -reborn-smoke-win：2 秒后清空全场 Bot，验证胜利结算页。
- 验证：REBORN_BUILD_OK；普通冒烟 REBORN_SMOKE_OK_STATE_Playing；全歼冒烟 REBORN_SMOKE_WIN_OK_STATE_Dead，无异常。