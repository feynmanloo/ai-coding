# AI Coding 企业管理 CLI

面向 **Agent** 的企业席位管理命令行工具。每个 CLI 都配有一个 SKILL，供 Agent 精细化管理企业的席位、成员、License、用量等。

| CLI | 产品 | `<product>` | 状态 |
|---|---|---|---|
| `qoder-admin-cli` | [Qoder](https://qoder.com) 团队/企业版 OpenAPI（101 个操作） | `qoder` | ✅ 可用 |
| `trae-admin-cli` | TRAE 企业版（仅旗舰版）OpenAPI（32 个命令） | `trae` | ✅ 可用 |
| `workbuddy-admin-cli` | WorkBuddy（腾讯云代码助手）API（107 个操作） | `workbuddy` | ✅ 可用 |

特点：

- **单文件原生可执行**（.NET Native AOT），无需安装运行时，启动快。
- **默认只读**：写操作必须显式传 `--allow-write`，防止 Agent 误改企业数据。
- **面向机器的输出**：stdout 只输出结果 JSON，stderr 输出结构化错误，退出码有稳定含义（见下文）。
- 支持的平台：Linux x64/arm64（glibc 与 musl/Alpine）、macOS x64/arm64、Windows x64/arm64。

---

## 安装

三个 CLI 共用同一套安装脚本和同一个 Release，只是产品参数不同。下文用 `<product>` 表示 `qoder`、`trae` 或 `workbuddy`（见上表），对应的可执行文件为 `<product>-admin-cli`。需要几个就装几个，可装到同一目录。

### 方式一：让 Agent 安装（推荐）

把下面这段话发给你的 Agent（Claude Code、Codex、Cursor 等），它会安装 CLI 和配套的 SKILL，并完成验证。第一行按需保留要安装的产品：

```text
请帮我安装以下企业管理 CLI 及其 SKILL：qoder、trae、workbuddy（对应 qoder-admin-cli、trae-admin-cli、workbuddy-admin-cli）。
1. 在 https://github.com/feynmanloo/ai-coding/releases 选择一个已发布的 v0.1.x 正式版本，记下完整标签。
   从该版本下载 SHA256SUMS 和 install.sh（macOS/Linux）或 install.ps1（Windows）。核对脚本 SHA-256 与清单一致，并审阅脚本后再运行本地副本；不要直接执行网络响应。如果尚无正式版，停止并告知我。
   对每个产品分别运行一次安装脚本，指定产品名、刚才选定的版本和你的 skills 目录（Claude Code 为 ~/.claude/skills）。
2. 确认安装目录在 PATH 中，然后对每个已安装的 CLI 运行 `<cli> --version` 验证。
3. 阅读安装好的各个 SKILL.md，之后管理对应产品的企业数据时按其中的规则使用该 CLI。
4. 不要替我设置或打印 API Key、App Secret 等凭据；告诉我每个 CLI 需要设置哪些环境变量即可。
```

> 安装脚本会按平台下载对应的可执行文件，用 Release 中的 `SHA256SUMS` 校验，默认装到 `~/.local/bin`（Windows 为 `%LOCALAPPDATA%\Programs\ai-coding\bin`，并自动加入用户 PATH）。传了 skills 目录时，SKILL 装到 `<skills 目录>/<product>-admin-cli/`。

### 方式二：手动安装

从 [Releases](https://github.com/feynmanloo/ai-coding/releases) 下载同一版本的安装脚本和 `SHA256SUMS`。核对脚本哈希与清单中对应文件的一行，审阅脚本，再运行本地副本。下面的 `v0.1.0` 请替换为实际版本，不需要的产品删掉对应行即可。

**macOS / Linux**

```bash
shasum -a 256 install.sh   # Linux 也可用 sha256sum install.sh
# 核对并审阅后：
for p in qoder trae workbuddy; do
  sh ./install.sh "$p" --version v0.1.0 --skill-dir "$HOME/.claude/skills"
done
```

**Windows（PowerShell）**

```powershell
Get-FileHash .\install.ps1 -Algorithm SHA256
# 核对并审阅后：
foreach ($p in 'qoder', 'trae', 'workbuddy') {
  .\install.ps1 -Product $p -Version v0.1.0 -SkillDir "$HOME\.claude\skills"
}
```

**直接下载**：在 [Releases](https://github.com/feynmanloo/ai-coding/releases/latest) 页面下载对应平台的压缩包（解压后为单个可执行文件），并用 `SHA256SUMS` 校验。文件名中的 `<product>` 替换为 `qoder` / `trae` / `workbuddy`：

| 平台 | 文件 |
|---|---|
| Linux x64 / arm64（glibc ≥ 2.35） | `<product>-admin-cli-linux-x64.tar.gz` / `<product>-admin-cli-linux-arm64.tar.gz` |
| Linux x64 / arm64（musl，如 Alpine） | `<product>-admin-cli-linux-musl-x64.tar.gz` / `<product>-admin-cli-linux-musl-arm64.tar.gz` |
| macOS Intel / Apple Silicon | `<product>-admin-cli-osx-x64.tar.gz` / `<product>-admin-cli-osx-arm64.tar.gz` |
| Windows x64 / arm64 | `<product>-admin-cli-win-x64.zip` / `<product>-admin-cli-win-arm64.zip` |
| SKILL | `<product>-admin-cli-skill.tar.gz`（解压到 skills 目录） |

> macOS 二进制目前未经 Apple 签名和公证。请遵循组织的软件安装策略。

---

## 配置

凭据**只能**通过环境变量提供（不要写进脚本或提交到仓库）；其余配置也可用命令行选项覆盖，选项写在命令之后。

| CLI | 环境变量 | 命令行选项 | 说明 |
|---|---|---|---|
| `qoder-admin-cli` | `QODER_API_KEY` | — | 在 Qoder 组织管理后台创建，Key 与组织绑定 |
| | `QODER_ORG_ID` | `--org-id` | 组织 ID，所有组织接口都需要 |
| | `QODER_BASE_URL` | `--base-url` | 可选，默认 `https://api.qoder.com` |
| `trae-admin-cli` | `TRAE_APP_ID` / `TRAE_APP_SECRET` | — | 控制台「企业配置 > 开放平台 > 应用凭据」创建；CLI 自动换取并刷新 access_token |
| | `TRAE_BASE_URL` | `--base-url` | 可选，默认 `https://console.enterprise.trae.cn`；专属域名企业改用自己的域名 |
| `workbuddy-admin-cli` | `WORKBUDDY_API_KEY` | — | 管理后台「开放平台」创建的企业应用 Key（`pt_` 前缀），个人 Key 无效 |
| | `WORKBUDDY_ENTERPRISE_ID` | `--enterprise-id` | 企业 ID，所有接口都需要 |
| | `WORKBUDDY_BASE_URL` | `--base-url` | 可选，默认 `https://api.copilot.tencent.com/api/v1`（标准版）；专享版 `https://{enterpriseId}.copilot.qq.com/api/v1`，私有化部署为自定义域名 |

```bash
# Qoder
export QODER_API_KEY=...
export QODER_ORG_ID=org_xxx
# TRAE（仅旗舰版）
export TRAE_APP_ID=...
export TRAE_APP_SECRET=...
# WorkBuddy
export WORKBUDDY_API_KEY=pt_...
export WORKBUDDY_ENTERPRISE_ID=...
```

## 使用

命令格式为 `<cli> <资源> <动作> [选项]`，**全局选项写在命令之后**：

```bash
qoder-admin-cli --help                         # 全部命令
qoder-admin-cli members list --help            # 某个命令的选项
qoder-admin-cli members list --all             # 自动翻页取全部
qoder-admin-cli members quota get --member-id m_xxx
qoder-admin-cli usage events --start-date 2026-11-01T00:00:00Z --end-date 2026-11-07T00:00:00Z

# 写操作：默认被拦截（退出码 5），需显式 --allow-write
qoder-admin-cli members delete --member-id m_xxx --allow-write

# 复杂请求体：--body 传 JSON 字符串或 @文件
qoder-admin-cli models update-policy --body @policies.json --allow-write

# 机器可读的完整命令/选项清单（供 Agent 使用）
qoder-admin-cli cli-schema
```

`trae-admin-cli`、`workbuddy-admin-cli` 用法相同（如 `trae-admin-cli users list --all`、`workbuddy-admin-cli members list --all`），先用 `--help` 或 `cli-schema` 查看各自的资源与选项；各 CLI 的 SKILL.md 中有更多示例与注意事项。

### 退出码

| 退出码 | 含义 |
|---|---|
| 0 | 成功 |
| 1 | 内部错误 |
| 2 | 用法或参数错误 |
| 3 | 网络或传输错误 |
| 4 | 认证或授权失败 |
| 5 | 写操作被只读门控拦截（需要 `--allow-write`） |
| 6 | API 业务错误（stderr 中含厂商 `code` 与 `requestId`） |
| 7 | 批量操作部分成功（结果仍输出到 stdout） |

---

## 豆包 Plugin（内测）

`doubao-qoder-admin-plugin` 使用受限的 `qoder-admin-doubao`，只开放现有席位查询与登录命令。Plugin ZIP 仅包含 `plugin.json`、CLI 安装配置、Skill 和图标；Native AOT 二进制单独交付为 npm tarball，不随 ZIP 上传。

本地全功能版可用下列命令构建。它直接复用 `qoder-admin-cli` 的业务命令、选项、输出和退出码，并额外提供 `login`、`status`、`logout`。用 `cli-schema` 查看完整清单。写操作默认拦截，只有显式传 `--allow-write` 才会发起请求，且仍受 Qoder Key 权限约束。通过 Casdoor 投递的凭据只用于绑定组织和 Qoder 官方地址；手工环境变量模式保留主 CLI 的组织和 URL 参数。全功能制品不要放入豆包 Plugin 打包目录。

```bash
dotnet publish src/Qoder.Admin.Cli -c Release -r osx-arm64 \
  -p:DoubaoConnector=true -p:DoubaoFullCommands=true \
  --artifacts-path artifacts/doubao-full-aot-build -o artifacts/doubao-full-osx-arm64
```

下文的 Plugin 打包流程仍使用默认的受限构建，不添加 `DoubaoFullCommands`。

在 macOS arm64 上本地构建并验证打包（需 .NET 10、Node.js 22.13+ 和 npm）：

```bash
npm ci --prefix scripts
dotnet publish src/Qoder.Admin.Cli -c Release -r osx-arm64 \
  -p:DoubaoConnector=true -p:Version=0.1.0 \
  --artifacts-path artifacts/doubao-build -o artifacts/doubao-rids/osx-arm64
node scripts/doubao-qoder-pack.mjs npm --version 0.1.0 \
  --binaries artifacts/doubao-rids --smoke-rid osx-arm64 --out artifacts/doubao-plugin
node scripts/doubao-qoder-pack.mjs zip --version 0.1.0 --test --out artifacts/doubao-plugin
unzip -t artifacts/doubao-plugin/doubao-qoder-admin-plugin-0.1.0-test.zip
```

`-test.zip` 使用保留的 `.invalid` 安装地址，只用于本地结构验证，不能在豆包中安装；`-smoke-<rid>.tgz` 只含一个平台的二进制，用于本地安装测试。生成器会给每个产物写出 `.sha256` 校验文件。

要生成用于豆包内测的 ZIP，先用相同版本构建 `linux-x64`（glibc ≥ 2.35）、`osx-arm64`、`win-x64` 三个目标的受限二进制，放到 `artifacts/doubao-rids/<rid>/` 下。运行上面的 `npm` 打包命令但省略 `--smoke-rid`，得到 `qoder-admin-doubao-0.1.0.tgz`。经批准将它放到豆包执行环境可访问的不可变 HTTPS 制品地址，核对校验和，再运行 `zip` 命令，把 `--test` 换成 `--tarball-url <该版本的 HTTPS .tgz 地址>`。升级时构建新版本、使用新地址、重新生成 ZIP，不覆盖旧制品。提审时额外传入 `--review --privacy-policy-url <真实的 HTTPS 隐私政策地址>`。

也可在 GitHub Actions 手动运行 **Build Doubao Plugin artifacts** (`.github/workflows/doubao-plugin.yml`)，构建并冒烟验证三个目标，并生成完整 `.tgz`、本地验证 ZIP 和校验文件。工作流只保存 Actions 制品，不会发布 Release、托管 tarball 或上传到豆包。

在豆包 `dbx` `1.0.0-rc.31` 上，用 `dbx preview --plugin` 做单次测试版同步。已有工程就沿用；企业试点可用 `dbx init doubao-qoder-test --source enterprise --type plugin` 初始化普通插件工程。将不带 `-test` 的 ZIP 内容放入工程根目录（保留 `dbx init` 生成的 `project.json`），从该目录执行 `dbx preview --plugin`，不执行 `upload` 或 `audit`。在同一企业身份的豆包客户端先确认插件实际执行 `qoder-admin-doubao --version`，把插件同步、npm 安装和业务鉴权分别验收。

从当前源码构建的联调版（不同于已发布的 0.1.0）支持 `qoder-admin-doubao login`，以默认浏览器和 loopback PKCE 登录；无本机浏览器时使用设备短轮询，也可用 `login --device` 显式验证。纯认证只返回 `authenticated`，不获取或保存资源。`login --with-apikey` 每次都用本次账号向 ManagedAgent 获取 `qoder/primary`；`--force` 也走同一路径。登录退出码：0 成功、1 认证失败/超时、2 参数不合法或资源获取失败。成功只返回凭据摘要，不在 stdout 返回 Key 或令牌。

管理员录入 `qoder/primary` 时需同时填写官方 Key 和 Qoder 组织 ID（`org_id`，不是 Casdoor 组织）。凭据投递暂限于 macOS/Linux，并要求连接器使用独立运行账户，且通用 Agent Shell 无法读取该账户的文件或环境；确认后才设置 `QODER_DOUBAO_ISOLATED_RUNTIME=1`。CLI 原子保存 Key 和组织 ID 到同一个文件 `~/.qoder-admin-doubao/key`（0600），不会用 `QODER_ORG_ID` 补齐或覆盖投递的组织 ID。早期只保存 Key 的联调版需在管理员补齐绑定后重新登录。手工环境变量模式仍需成对设置 `QODER_API_KEY` 和 `QODER_ORG_ID`；凭据投递前请移除 `QODER_API_KEY` 覆盖。`status` 只在凭据能通过 Qoder 只读探活时输出 `{"logged_in":true}`；`logout` 只删除该本地副本，不登出 Casdoor 浏览器或吊销服务端绑定。Windows 暂仅验证纯认证，资源持久化不启用。不要把 Key 填进 ZIP、命令行或对话。打包校验通过不等于豆包验收通过。

---

## 开发

技术栈：.NET 10（Native AOT）、[AutoSDK](https://github.com/tryAGI/AutoSDK)（由 OpenAPI 预生成客户端）、[ConsoleAppFramework](https://github.com/Cysharp/ConsoleAppFramework) v5。设计原则见 [`docs/design-principles.md`](docs/design-principles.md)，开发命令与约定见 [`CLAUDE.md`](CLAUDE.md)。

```bash
dotnet build src/Qoder.Admin.Cli -c Release
dotnet test --project tests/AdminCli.Core.Tests
dotnet publish src/Qoder.Admin.Cli -c Release -r osx-arm64 -o artifacts/qoder-osx-arm64
tests/smoke/qoder-smoke.sh artifacts/qoder-osx-arm64/qoder-admin-cli
```

### CI/CD

- **CI**（`.github/workflows/ci.yml`，push 到 main / PR）：检查合并后的规范与命令清单是否和源文件一致、Redocly lint、Release 构建（警告即错误）、单元测试、linux-x64 AOT 冒烟。
- **Release**（`.github/workflows/release.yml`）：版本固定为 `v0.1.x`，只递增第三位。在 GitHub 的 **Actions → Release → Run workflow** 选择 `main`，工作流读取已有正式标签：没有则从 `v0.1.0` 开始，否则将最大补丁号加一（例如 `v0.1.9` → `v0.1.10`）。也支持推送明确指定的 `v0.1.x` 标签触发发布。
- 八个平台的 AOT 制品全部通过各自的冒烟检查后，才创建 GitHub Release 并附上可执行文件压缩包、SKILL、安装脚本和 `SHA256SUMS`。普通提交和 PR 不会发布，也不会覆盖已有 Release。
