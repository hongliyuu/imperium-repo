# Imperium 双语本地化设计方案（i18n）

> 状态：设计稿（待确认）
> 目标：Imperium UI 支持**中英双语、游戏内可配置切换**，发布一个自带双语的 mod。

---

## 1. 背景与目标

| 项 | 说明 |
|---|---|
| 目标 | 中英双语 UI，Preferences 设置内切换，即时生效 |
| 范围 | Imperium 全部可见 UI 文本（窗口、控件、tooltip、控制台、事件日志、可视化标签） |
| 原则 | 英文为基准语言（默认），中文为翻译语言；未翻译文本回退英文 |

## 2. 现状分析（文本分布）

调研确认：**文本分布在两个地方，汉化策略必须分两层**。

### 2.1 Prefab 标签文本（asset bundle）— 运行时覆盖

- Toggle / Slider / Button 的标题、窗口标题等，是 prefab 内 `TMP_Text` 组件的初始文本
- 依据：[ImpToggle.cs](file:///d:/WorkSpace/repo/imperium-repo/Imperium/src/Interface/Common/ImpToggle.cs#L66-L67) —— 仅当显式传 `label` 参数才覆盖，而绝大多数调用未传
- **改代码字符串无法汉化这一层**，需运行时遍历替换 Text 组件

### 2.2 代码硬编码文本 — 源码改造

- `TooltipDefinition.Title / Description`（如 [PlayerSettings.cs](file:///d:/WorkSpace/repo/imperium-repo/Imperium/src/Interface/ImperiumUI/Windows/ControlCenter/Widgets/PlayerSettings.cs#L36-L38)）
- 下拉选项、控制台命令输出、事件日志消息、可视化标题、通知消息

### 2.3 保留英文（不翻译）

- 控制台命令标识（`spawn` / `level` / `toggle`，用于输入）
- 游戏实体名（敌人 / 物品 / 贵重品，来自游戏资产）
- 事件日志类型键、`LaunchMode` 枚举值

## 3. 架构设计

### 3.1 语言状态（复用 Binding 模式）

```
enum ImpLanguage { English, Chinese }

ImpBinding<ImpLanguage>  // 静态单例，Preferences 切换时 Set
```

### 3.2 翻译核心 `ImpLanguage`

```csharp
internal static class ImpLanguage
{
    // 代码文本层：短 key 查询，未命中回退英文表 → 再回退 key
    internal static string Get(string key);

    // 语言切换触发：遍历所有已注册文本并刷新
    internal static void RefreshAllTexts();
}
```

- **key 约定（代码文本层）**：短 key 按模块分层命名，如 `player.invisibility.desc`、`objectExplorer.despawnEnemy`
- **字典**：内置 `Dictionary<string, LocEntry>`，`LocEntry { string en; string zh; }`
  - `en` 存英文原文（fallback + 供 prefab 层反查）
  - `zh` 存中文译文（空则回退英文）
  - 语言表加载时构建 `原文 → 短 key` 反向索引，供 prefab 覆盖层使用

### 3.3 Prefab 文本覆盖层（关键）

```
Prefab 文本（英文原文）→ 原文→短key 索引 → 当前语言文本（en/zh）
```

- 缓存结构：`Dictionary<Text, string originalText>`（组件 → 原始英文）
- 触发时机：
  - 语言切换：`RefreshAllTexts()` 全量刷新
  - 窗口打开：`OpenWindow` 时刷新该窗口（保证即时生效）

### 3.4 代码文本改造

所有硬编码 UI 文本调用点改为：

```csharp
// 改造前
Title = "Invisibility",
Description = "Makes the local player invisible to entities.",

// 改造后
Title = ImpLanguage.Translate("Invisibility"),
Description = ImpLanguage.Translate("Makes the local player invisible to entities."),
```

### 3.5 中文字体注入（绕不开）

- 现状：代码无任何 `font` 设置，字体在 prefab 内（默认英文字体不含中文字形）
- 方案：运行时注入——加载中文字体（TMP Font Asset）资源，`RefreshAllTexts` 时一并替换 `TMP_Text.font`
- 资源来源：中文字体随 mod 分发（新增资源加载入口，复用 [ImpAssets.LoadAsset](file:///d:/WorkSpace/repo/imperium-repo/Imperium/src/Util/ImpAssets.cs#L241-L255) 模式）

## 4. 设置入口

- [PreferencesWindow.cs](file:///d:/WorkSpace/repo/imperium-repo/Imperium/src/Interface/ImperiumUI/Windows/Preferences/PreferencesWindow.cs) 新增"Language 语言"下拉（复用 `launchModeDropdown` 的 TMP_Dropdown 绑定模式）
- 切换 → `ImpLanguage` 语言 Binding `Set` → `RefreshAllTexts()` → 即时生效

## 5. 文件改动清单

| 文件 | 改动 |
|---|---|
| `src/Core/ImpLanguage.cs`（新增） | 语言枚举、翻译核心、文本覆盖层、字典 |
| `src/Core/Settings/PreferenceSettings.cs` | 新增 `Language` 配置项（BepInEx config 持久化） |
| `src/Util/ImpAssets.cs` | 中文字体资源加载入口 |
| `src/Interface/ImperiumUI/Windows/Preferences/PreferencesWindow.cs` | 语言下拉 UI |
| `src/Interface/ImpWindow.cs` / `ImpWidget.cs` | 窗口打开时触发文本刷新钩子 |
| 各 Widget / Window（约 40 文件） | tooltip / 下拉等代码文本走 `ImpLanguage.Translate` |
| 资源 | 中文字体（TMP Font Asset）加入分发包 |

## 6. 阶段划分

| 阶段 | 内容 | 验收 |
|---|---|---|
| 1 | 语言系统 + 字体注入 + Preferences 语言选项 | 中文界面能正常显示（无方框），可切换 |
| 2 | Prefab 文本覆盖层 + 核心窗口（Control Center / Object Explorer / Teleport）翻译 | 主界面双语完整 |
| 3 | Console / 事件日志 / 可视化 + 全量字典 | 全 UI 双语，构建发布 |

## 7. 规范与约定

1. **新增 UI 文本一律走 `ImpLanguage.Get(短 key)`**，禁止硬编码英文 UI 文本
2. 短 key 命名规范：`模块.控件.字段`（如 `player.invisibility.title` / `.desc`），小写点分
3. 中文为翻译层，英文为基准；翻译缺失回退英文（不阻塞 UI）
4. 语言切换即时刷新；刷新仅替换已缓存原文的组件（防重复翻译）
5. 控制台命令标识、游戏实体名等"保留英文"项不进入字典
6. 中文字体与字典资源随 mod 分发，不依赖游戏本地化

## 8. 已确认决策

| 决策点 | 结论 |
|---|---|
| 字典存储 | **内置 Dictionary**（随代码编译进 dll，简单可靠） |
| 中文字体 | **打包分发**（中文字体随 mod 分发，离线可用） |
| 切换即时性 | **即时刷新**（切换后全量刷新已打开窗口文本） |

> 状态：设计稿已确认，进入阶段 1 实施。
