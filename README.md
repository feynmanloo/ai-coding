# AI Coding 企业管理 CLI

面向 **Agent** 的企业席位管理命令行工具。每个 CLI 都配有一个 SKILL，供 Agent 精细化管理企业的席位、成员、License、用量等。

| CLI | 产品 | 状态 |
|---|---|---|
| `qoder-admin-cli` | [Qoder](https://qoder.com) 团队/企业版 OpenAPI（101 个接口） | ✅ 可用 |
| `trae-admin-cli` | Trae 企业版（旗舰版）OpenAPI | 🚧 规范已整理，开发中 |
| `workbuddy-admin-cli` | WorkBuddy（腾讯云代码助手）API | 🗓 计划中 |

特点：

- **单文件原生可执行**（.NET Native AOT），无需安装运行时，启动快。
- **默认只读**：写操作必须显式传 `--allow-write`，防止 Agent 误改企业数据。
- **面向机器的输出**：stdout 只输出结果 JSON，stderr 输出结构化错误，退出码有稳定含义（见下文）。
- 支持的平台：Linux x64/arm64（glibc 与 musl/Alpine）、macOS x64/arm64、Windows x64/arm64。

---

## 安装

### 方式一：让 Agent 安装（推荐）

把下面这段话发给你的 Agent（Claude Code、Codex、Cursor 等），它会安装 CLI 和配套的 SKILL，并完成验证：

```text
请帮我安装 qoder-admin-cli 及其 SKILL：
1. 在 https://github.com/feynmanloo/ai-coding/releases 选择一个已发布的 v0.1.x 正式版本，记下完整标签。
   从该版本下载 SHA256SUMS 和 install.sh（macOS/Linux）或 install.ps1（Windows）。核对脚本 SHA-256 与清单一致，并审阅脚本后再运行本地副本；不要直接执行网络响应。如果尚无正式版，停止并告知我。
   指定产品 qoder、刚才选定的版本和你的 skills 目录（Claude Code 为 ~/.claude/skills）。
2. 确认安装目录在 PATH 中，然后运行 `qoder-admin-cli --version` 验证。
3. 阅读安装好的 SKILL.md，之后管理 Qoder 企业数据时按其中的规则使用 qoder-admin-cli。
4. 不要替我设置或打印 API Key；告诉我需要设置哪些环境变量即可。
```

> 安装脚本会按平台下载对应的可执行文件，用 Release 中的 `SHA256SUMS` 校验，默认装到 `~/.local/bin`（Windows 为 `%LOCALAPPDATA%\Programs\ai-coding\bin`，并自动加入用户 PATH）。

### 方式二：手动安装

从 [Releases](https://github.com/feynmanloo/ai-coding/releases) 下载同一版本的安装脚本和 `SHA256SUMS`。核对脚本哈希与清单中对应文件的一行，审阅脚本，再运行本地副本。下面的 `v0.1.0` 请替换为实际版本。

**macOS / Linux**

```bash
shasum -a 256 install.sh   # Linux 也可用 sha256sum install.sh
# 核对并审阅后：
sh ./install.sh qoder --version v0.1.0 --skill-dir "$HOME/.claude/skills"
```

**Windows（PowerShell）**

```powershell
Get-FileHash .\install.ps1 -Algorithm SHA256
# 核对并审阅后：
.\install.ps1 -Product qoder -Version v0.1.0 -SkillDir "$HOME\.claude\skills"
```

**直接下载**：在 [Releases](https://github.com/feynmanloo/ai-coding/releases/latest) 页面下载对应平台的压缩包（解压后为单个可执行文件），并用 `SHA256SUMS` 校验。

| 平台 | 文件 |
|---|---|
| Linux x64 / arm64（glibc ≥ 2.35） | `qoder-admin-cli-linux-x64.tar.gz` / `qoder-admin-cli-linux-arm64.tar.gz` |
| Linux x64 / arm64（musl，如 Alpine） | `qoder-admin-cli-linux-musl-x64.tar.gz` / `qoder-admin-cli-linux-musl-arm64.tar.gz` |
| macOS Intel / Apple Silicon | `qoder-admin-cli-osx-x64.tar.gz` / `qoder-admin-cli-osx-arm64.tar.gz` |
| Windows x64 / arm64 | `qoder-admin-cli-win-x64.zip` / `qoder-admin-cli-win-arm64.zip` |
| SKILL | `qoder-admin-cli-skill.tar.gz`（解压到 skills 目录） |

> macOS 二进制目前未经 Apple 签名和公证。请遵循组织的软件安装策略。

---

## 配置

| 配置 | 环境变量 | 命令行选项 | 说明 |
|---|---|---|---|
| API Key | `QODER_API_KEY` | —（仅支持环境变量） | 在 Qoder 组织管理后台创建，Key 与组织绑定 |
| 组织 ID | `QODER_ORG_ID` | `--org-id` | 所有组织接口都需要 |
| API 地址 | `QODER_BASE_URL` | `--base-url` | 默认 `https://api.qoder.com` |

```bash
export QODER_API_KEY=...        # 不要写进脚本或提交到仓库
export QODER_ORG_ID=org_xxx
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
