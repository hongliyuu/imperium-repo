# AGENTS.md 智能体工作规范

本文件是本仓库智能体（AI agent）的工作规范，每次会话开始时自动加载。内容分通用规范与项目规范两部分。

## 通用规范

### 沟通与语言
- 与用户沟通一律使用中文
- 提交信息、代码注释使用中文

### 提交规范
- 提交信息格式：`类型: 描述`，如 `update: 修复小地图在聊天时误触发`
- 类型：`update`（默认/常规修改）、`feat`（新功能）、`fix`（修复）、`docs`（文档）、`refactor`（重构）、`test`（测试）、`chore`（构建/杂项）
- 一条提交只做一件事，不做无关改动
- 描述说明"做了什么/为什么"，简洁

### Git 安全
- 不修改 git config（user.name/user.email 等）
- 不执行强制操作（`push --force`、`reset --hard`、`checkout .`、`clean -f`），除非用户明确要求
- **不自动提交（commit）、不 push**：任何 `git add` / `commit` / `push` 前，先向用户展示改动清单并等待明确确认
- 添加文件按需指定，禁止无差别 `git add -A`
- 提交前检查 `git status` / `git diff`，不误提交 secrets、构建产物

### 工作协议
- 修改代码前先读取目标文件
- 最小改动，不做超出任务范围的修改
- 复杂任务分阶段执行，每阶段完成向用户确认后再继续
- git 写操作（add / commit / push）必须先经用户确认

## 项目规范

### 项目概述
R.E.P.O. 游戏的 BepInEx 调试/管理 Mod（Unity 2022.3.62 + Harmony），fork 自 giosuel/imperium-repo，已品牌化为 hongliyuu。
`librarium` 是子模块依赖（原作者 giosuel 的库，稳定不变，勿随意改动）。

### 技术栈
- C#（netstandard2.1，LangVersion latest）、BepInEx 5、Harmony
- 版本号由 MinVer 从 git tag（`vX.Y.Z`）自动生成
- 文档：mkdocs（部署到 gh-pages）；CI：GitHub Actions（build / publish / docs）

### 常用命令
- 构建：`dotnet restore && dotnet build -c Release`
- 初始化子模块：`git submodule update --init`
- 发布：打 tag `vX.Y.Z` 触发 publish 工作流（Thunderstore + NuGet）

### 代码风格与架构
- using 语句组织在 `#region` / `#endregion` 内
- 状态使用 Binding（`ImpBinding` / `ImpNetworkBinding`），UI 响应绑定而非轮询
- 功能分层：`Core`（管理器）+ `Patches`（Harmony 补丁）+ `Interface`（UI）+ `Visualizers`（可视化）
- 游戏类型来自 Publicize 的游戏程序集（R.E.P.O.GameLibs）

### 注意事项
- 修改 `AssemblyName` 会联动 BepInEx 插件 GUID、dll 文件名、thunderstore 打包路径
- 不用 `dotnet restore --locked-mode`（仓库无 packages.lock.json）
- 保留原作者 Credits 致谢与 CHANGELOG 历史
- 游戏版本更新后需验证 Publicize 程序集兼容性

### 避免事项
- 不把原作者的 giosuel 链接改写成自己的（Credits、原版项目链接除外）
- 不创建冗余的文档/规范文件
