# 成员 API

> 组织成员的邀请、创建、查询、名称和角色更新、统计、配额与 Add-On Cap 等接口说明。

## 文档说明

本文面向需在组织外系统化管理成员与配额的集成方。调用前请完成 **[获取 API Key](/zh/account/teams/openapi/get-api-key)**，并阅读 **[约定与规范](/zh/account/teams/openapi/conventions)**。

### 权限要求

- 使用有效的 API Key（`Authorization: Bearer`）。
- API Key 必须属于目标组织，且调用者权限需覆盖相应操作（以产品为准）。

## 概述

成员管理 API 提供组织成员的邀请、创建、查询、名称和角色更新、统计、用量查看、移除以及 Add-On Cap 管理功能。所有接口通过 API Key 进行鉴权，需将 Key 对应到目标组织。

### 主要功能

- **邀请成员**: 批量创建邀请、查询邀请状态，以及撤销、重发和删除邀请

- **列出成员**: 支持按用户 ID 或邮箱精确匹配和游标分页，可选包含已删除成员

- **创建成员**: 创建企业邮箱用户并加入组织，自动分配席位

- **获取成员详情**: 按成员 ID 查询单个成员

- **更新成员名称**: 更新组织成员的当前显示名称

- **更新成员角色**: 设置组织管理员、组织成员、Config Admin 或 Directory 角色

- **成员统计**: 获取组织成员数量、席位使用等统计数据

- **成员用量查询**: 查询单个或批量成员的额度与使用情况（Plan、资源包、总计）

- **移除成员**: 将成员从组织中移除

- **Add-On Cap 管理**: 设置成员个人或批量的 Shared Add-On 额度上限

## API 列表

### 1. 列出成员

`GET /v1/organizations/{organization_id}/members`

分页获取组织下的成员列表，支持按用户 ID 或邮箱精确匹配。

#### 路径参数

| 参数                | 类型     | 必填 | 说明    |
| ----------------- | ------ | -- | ----- |
| `organization_id` | string | 是  | 组织 ID |

#### 查询参数

| 参数               | 类型      | 必填 | 说明                             |
| ---------------- | ------- | -- | ------------------------------ |
| `userId`         | string  | 否  | 按用户 UUID 精确匹配，不能与 `email` 同时使用 |
| `email`          | string  | 否  | 邮箱精准查询                         |
| `includeDeleted` | string  | 否  | 设为 `true` 可包含已移除的成员            |
| `maxResults`     | integer | 否  | 每页数量（默认 20，最大 100）             |
| `nextToken`      | string  | 否  | 分页游标                           |

`userId` 必须是非空的标准 UUID。按 `userId` 或 `email` 精确匹配时，最多返回一个成员且不返回新的 `nextToken`；没有匹配成员时返回 `200 OK` 和空 `members` 数组。

#### 成功响应 (200 OK)

**默认查询（仅活跃成员）：**

```json
{
  "members": [
    {
      "id": "member_abc123",
      "userId": "550e8400-e29b-41d4-a716-446655440000",
      "name": "张三",
      "email": "zhangsan@example.com",
      "role": "org_admin",
      "status": "ENABLED",
      "joinedAt": "2025-06-01T08:00:00Z"
    },
    {
      "id": "member_ghi789",
      "userId": "550e8400-e29b-41d4-a716-446655440001",
      "name": "王五",
      "role": "org_member",
      "status": "ENABLED",
      "joinedAt": "2025-07-10T14:30:00Z"
    }
  ],
  "maxResults": 20,
  "nextToken": "eyJwYWdlIjogMn0="
}
```

> 部分成员记录可能**不返回** `email` 字段，集成时请按可选字段处理。

**包含已删除成员（**`**includeDeleted=true**`**）：**

```json
{
  "members": [
    {
      "id": "member_abc123",
      "userId": "550e8400-e29b-41d4-a716-446655440000",
      "name": "张三",
      "email": "zhangsan@example.com",
      "role": "org_admin",
      "status": "ENABLED",
      "joinedAt": "2025-06-01T08:00:00Z"
    },
    {
      "id": "member_def456",
      "userId": "550e8400-e29b-41d4-a716-446655440002",
      "name": "李四",
      "email": "lisi@example.com",
      "role": "org_member",
      "status": "DELETED",
      "joinedAt": "2025-03-15T10:00:00Z",
      "deletedAt": "2026-02-01T12:00:00Z"
    }
  ],
  "maxResults": 20
}
```

> `deletedAt` 仅在成员已被删除时返回，活跃成员不包含此字段。未返回 `nextToken` 表示已到最后一页。

#### 响应字段说明

| 字段                    | 类型            | 说明                                                                                                                   |
| --------------------- | ------------- | -------------------------------------------------------------------------------------------------------------------- |
| `members`             | array         | 成员列表                                                                                                                 |
| `members[].id`        | string        | 成员 ID                                                                                                                |
| `members[].userId`    | string        | 用户 ID                                                                                                                |
| `members[].name`      | string        | 成员名称                                                                                                                 |
| `members[].email`     | string        | 成员邮箱（可能为空）                                                                                                           |
| `members[].role`      | string        | 角色名称（如 `org_admin`、`org_member`）                                                                                     |
| `members[].status`    | string        | 成员状态：`ENABLED`（正常）、`DISABLED`（已停用）、`UNACTIVATED`（未激活）、`APPROVE_PENDING`（待审批）、`APPROVE_DECLINED`（审批拒绝）、`DELETED`（已移除） |
| `members[].joinedAt`  | string        | 加入时间（ISO 8601）                                                                                                       |
| `members[].deletedAt` | string 或 null | 删除时间（ISO 8601），未删除时不返回                                                                                               |
| `maxResults`          | int32         | 本次请求的每页数量                                                                                                            |
| `nextToken`           | string        | 下一页游标，最后一页不返回                                                                                                        |

### 2. 获取成员详情

`GET /v1/organizations/{organization_id}/members/{member_id}`

获取单个成员的详细信息。

#### 路径参数

| 参数                | 类型     | 必填 | 说明    |
| ----------------- | ------ | -- | ----- |
| `organization_id` | string | 是  | 组织 ID |
| `member_id`       | string | 是  | 成员 ID |

#### 成功响应 (200 OK)

**活跃成员：**

```json
{
  "id": "member_abc123",
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "name": "张三",
  "email": "zhangsan@example.com",
  "role": "org_admin",
  "status": "ENABLED",
  "joinedAt": "2025-06-01T08:00:00Z"
}
```

**已删除成员（**`**GetMember**` **会自动包含已删除成员）：**

```json
{
  "id": "member_def456",
  "userId": "550e8400-e29b-41d4-a716-446655440002",
  "name": "李四",
  "email": "lisi@example.com",
  "role": "org_member",
  "status": "DELETED",
  "joinedAt": "2025-03-15T10:00:00Z",
  "deletedAt": "2026-02-01T12:00:00Z"
}
```

#### 响应字段说明

同「列出成员」中的 `members[]` 字段。

### 3. 创建成员

`POST /v1/organizations/{organization_id}/members`

创建新用户并加入当前组织。邮箱未注册时创建新账号；邮箱已注册且当前未加入任何组织时，复用已有账号，不修改已有账号的密码。通过邮件邀请用户自行注册或登录并加入组织，请使用[批量创建邮件邀请](#invitations)。

#### 路径参数

| 参数                | 类型     | 必填 | 说明    |
| ----------------- | ------ | -- | ----- |
| `organization_id` | string | 是  | 组织 ID |

#### 请求体（JSON）

```json
{
  "email": "alice@example.com",
  "name": "Alice",
  "password": "StrongPassword123!",
  "role": "org_member"
}
```

| 字段         | 类型     | 必填 | 说明                                                                                    |
| ---------- | ------ | -- | ------------------------------------------------------------------------------------- |
| `email`    | string | 是  | 新用户邮箱，邮箱域名必须已在组织中验证并启用                                                                |
| `name`     | string | 是  | 用户和成员展示名                                                                              |
| `password` | string | 是  | 初始密码，必须满足密码强度要求且不会在响应中返回                                                              |
| `role`     | string | 否  | 成员角色，可选 `org_member`、`org_admin`、`org_config_admin` 或 `org_directory`，默认 `org_member` |

#### 成功响应（200 OK）

```json
{
  "member": {
    "id": "member_abc123",
    "userId": "550e8400-e29b-41d4-a716-446655440000",
    "name": "Alice",
    "email": "alice@example.com",
    "role": "org_member",
    "status": "ENABLED",
    "joinedAt": "2026-05-23T08:00:00Z"
  }
}
```

#### 错误响应

| 错误码                             | HTTP 状态码 | 说明                                                                 |
| ------------------------------- | -------- | ------------------------------------------------------------------ |
| `InvalidParameter`              | 400      | `email` 或 `name` 缺失或非法                                             |
| `InvalidPassword`               | 400      | 密码缺失或不符合强度要求                                                       |
| `InvalidRole`                   | 400      | 角色不是 `org_member`、`org_admin`、`org_config_admin` 或 `org_directory` |
| `EmailDomainRequired`           | 400      | 组织未配置已验证且启用的邮箱域名                                                   |
| `EmailDomainNotSupported`       | 400      | 邮箱域名未在组织中启用                                                        |
| `InsufficientSeats`             | 400      | 组织没有可用席位                                                           |
| `EmailAlreadyExists`            | 409      | 邮箱已经注册                                                             |
| `OrgInvitationUserAlreadyInOrg` | 409      | 用户已是本组织成员                                                          |
| `OrgInvitationUserInOtherOrg`   | 409      | 用户已是其他组织成员                                                         |

### 4. 获取成员统计

`GET /v1/organizations/{organization_id}/members/statistics`

获取组织成员相关的统计数据。

#### 路径参数

| 参数                | 类型     | 必填 | 说明    |
| ----------------- | ------ | -- | ----- |
| `organization_id` | string | 是  | 组织 ID |

#### 成功响应 (200 OK)

```json
{
  "totalMembers": 50,
  "billableMembers": 45,
  "adminMembers": 3,
  "purchasedSeats": 100,
  "remainingSeats": 55
}
```

#### 响应字段说明

| 字段                | 类型    | 说明     |
| ----------------- | ----- | ------ |
| `totalMembers`    | int32 | 总成员数   |
| `billableMembers` | int32 | 计费成员数  |
| `adminMembers`    | int32 | 管理员数量  |
| `purchasedSeats`  | int32 | 已购买席位数 |
| `remainingSeats`  | int32 | 剩余席位数  |

<a id="member-removal" />

### 5. 删除成员

`DELETE /v1/organizations/{organization_id}/members/{member_id}`

将成员从组织中移除。移除前会检查成员在当前计费周期内是否有使用量。

#### 路径参数

| 参数                | 类型     | 必填 | 说明    |
| ----------------- | ------ | -- | ----- |
| `organization_id` | string | 是  | 组织 ID |
| `member_id`       | string | 是  | 成员 ID |

#### 成功响应 (200 OK)

**成员在本周期有使用量（席位释放需等到周期结束）：**

```json
{
  "id": "member_abc123",
  "hasBillingCycleUsage": true
}
```

**成员在本周期无使用量（席位可立即释放）：**

```json
{
  "id": "member_abc123",
  "hasBillingCycleUsage": false
}
```

#### 响应字段说明

| 字段                     | 类型     | 说明                          |
| ---------------------- | ------ | --------------------------- |
| `id`                   | string | 被删除成员的 ID                   |
| `hasBillingCycleUsage` | bool   | 该成员在当前计费周期内是否有使用量（影响席位释放时间） |

#### 错误响应

**成员不属于该团队 (404)**

```json
{
  "requestId": "req_abc123",
  "code": "UserNotTeamMember",
  "message": "User is not a member of this team"
}
```

**成员数量不足 (400)**

```json
{
  "requestId": "req_abc123",
  "code": "InsufficientMembers",
  "message": "The number of organization members cannot be less than the minimum requirement"
}
```

### 6. 获取成员用量

`GET /v1/organizations/{organization_id}/members/{member_id}/quota`

查询指定成员的完整使用情况，包括 Plan 配额、资源包配额、总计配额，以及成员共享额度上限和用量。

#### 路径参数

| 参数                | 类型     | 必填 | 说明    |
| ----------------- | ------ | -- | ----- |
| `organization_id` | string | 是  | 组织 ID |
| `member_id`       | string | 是  | 成员 ID |

#### 成功响应 (200 OK)

**有组织共享包、状态正常：**

```json
{
  "userId": "user_abc123",
  "planQuota": {
    "quotaSummary": {
      "usedValue": 350.5,
      "limitValue": 1000.0,
      "unit": "credits"
    }
  },
  "resourcePackageQuota": {
    "quotaSummary": {
      "usedValue": 100.0,
      "limitValue": 500.0,
      "unit": "credits"
    }
  },
  "totalQuota": {
    "quotaSummary": {
      "usedValue": 450.5,
      "limitValue": 1500.0,
      "unit": "credits"
    }
  },
  "sharedQuota": {
    "quotaSummary": {
      "usedValue": 200.0,
      "limitValue": 1000.0,
      "unit": "credits"
    }
  },
  "lastResetAt": "2026-03-01T00:00:00Z",
  "nextResetAt": "2026-04-01T00:00:00Z",
  "status": "active"
}
```

**成员用量受限：**

```json
{
  "userId": "user_def456",
  "planQuota": {
    "quotaSummary": {
      "usedValue": 1000.0,
      "limitValue": 1000.0,
      "unit": "credits"
    }
  },
  "totalQuota": {
    "quotaSummary": {
      "usedValue": 1000.0,
      "limitValue": 1000.0,
      "unit": "credits"
    }
  },
  "lastResetAt": "2026-03-01T00:00:00Z",
  "nextResetAt": "2026-04-01T00:00:00Z",
  "status": "restricted"
}
```

> `sharedQuota` 表示成员共享额度上限和用量。`status` 为 `restricted` 表示成员使用受限。成员没有资源包时，`resourcePackageQuota` 不返回。

#### 响应字段说明

| 字段                     | 类型            | 说明                           |
| ---------------------- | ------------- | ---------------------------- |
| `userId`               | string        | 用户 ID                        |
| `planQuota`            | object        | Plan 配额信息                    |
| `resourcePackageQuota` | object        | 资源包配额信息                      |
| `totalQuota`           | object        | 总计配额信息（Plan + 资源包）           |
| `sharedQuota`          | object 或 null | 成员共享额度上限和用量，`-1` 表示不限制       |
| `lastResetAt`          | string        | 上次重置时间（ISO 8601）             |
| `nextResetAt`          | string        | 下次重置时间（ISO 8601）             |
| `status`               | string        | 用户状态：`active` 或 `restricted` |

**Quota Summary 字段说明**

| 字段           | 类型      | 说明              |
| ------------ | ------- | --------------- |
| `usedValue`  | float64 | 已使用量            |
| `limitValue` | float64 | 配额上限            |
| `unit`       | string  | 单位（如 `credits`） |

### 7. 批量获取成员用量

`POST /v1/organizations/{organization_id}/members/batchGetQuota`

一次查询多个成员的额度与使用情况。查询范围与[获取成员用量](#6-获取成员用量)一致。

#### 路径参数

| 参数                | 类型     | 必填 | 说明    |
| ----------------- | ------ | -- | ----- |
| `organization_id` | string | 是  | 组织 ID |

#### 请求体（JSON）

| 字段          | 类型        | 必填 | 校验规则           | 说明          |
| ----------- | --------- | -- | -------------- | ----------- |
| `memberIds` | string\[] | 是  | 1–100 个非空成员 ID | 需要查询用量的成员列表 |

```json
{
  "memberIds": ["member_abc123", "member_def456"]
}
```

#### 成功响应（200 OK）

```json
{
  "quotas": [
    {
      "memberId": "member_abc123",
      "userId": "user_abc123",
      "planQuota": {
        "quotaSummary": {
          "usedValue": 350.5,
          "limitValue": 1000.0,
          "unit": "credits"
        }
      },
      "resourcePackageQuota": {
        "quotaSummary": {
          "usedValue": 100.0,
          "limitValue": 500.0,
          "unit": "credits"
        }
      },
      "totalQuota": {
        "quotaSummary": {
          "usedValue": 450.5,
          "limitValue": 1500.0,
          "unit": "credits"
        }
      },
      "sharedQuota": {
        "quotaSummary": {
          "usedValue": 200.0,
          "limitValue": 1000.0,
          "unit": "credits"
        }
      },
      "lastResetAt": "2026-03-01T00:00:00Z",
      "nextResetAt": "2026-04-01T00:00:00Z",
      "status": "active"
    },
    {
      "memberId": "member_def456",
      "userId": "user_def456"
    }
  ]
}
```

`quotas` 数组与 `memberIds` 的顺序一致，重复的成员 ID 也会按原顺序返回。成员没有额度记录时，该项仅返回 `memberId` 和 `userId`。只要有任一成员不属于该组织，整个请求返回 `404 NotFound`，不会部分成功。

#### 响应字段说明

| 字段                              | 类型     | 说明                                |
| ------------------------------- | ------ | --------------------------------- |
| `quotas`                        | array  | 成员用量结果列表                          |
| `quotas[].memberId`             | string | 成员 ID                             |
| `quotas[].userId`               | string | 用户 ID                             |
| `quotas[].planQuota`            | object | Plan 配额信息；无数据时不返回                 |
| `quotas[].resourcePackageQuota` | object | 资源包配额信息；无数据时不返回                   |
| `quotas[].totalQuota`           | object | 总计配额信息；无数据时不返回                    |
| `quotas[].sharedQuota`          | object | 成员共享额度上限和用量，无数据时不返回               |
| `quotas[].lastResetAt`          | string | 上次重置时间（ISO 8601）；无数据时不返回          |
| `quotas[].nextResetAt`          | string | 下次重置时间（ISO 8601）；无数据时不返回          |
| `quotas[].status`               | string | `active` 或 `restricted`；无额度数据时不返回 |

### 8. 更新成员 Add-On Cap

`PUT /v1/organizations/{organization_id}/members/{member_id}/addon-cap`

更新成员的 Shared Add-On 额度上限（基于 Big Model Credits 配额）。

#### 路径参数

| 参数                | 类型     | 必填 | 说明    |
| ----------------- | ------ | -- | ----- |
| `organization_id` | string | 是  | 组织 ID |
| `member_id`       | string | 是  | 成员 ID |

#### 请求参数 (JSON)

| 字段         | 类型           | 必填 | 校验规则       | 说明                         |
| ---------- | ------------ | -- | ---------- | -------------------------- |
| `addOnCap` | int64 或 null | 是  | 非负整数或 null | 额度上限，`null` 表示不限制，`0` 表示禁用 |

#### 请求示例

**设置额度上限：**

```json
{
  "addOnCap": 1000
}
```

**设置为不限制：**

```json
{
  "addOnCap": null
}
```

#### 成功响应 (200 OK)

```json
{
  "memberId": "member_abc123",
  "email": "zhangsan@example.com",
  "addOnCap": 1000
}
```

**不限制时：**

```json
{
  "memberId": "member_abc123",
  "email": "zhangsan@example.com",
  "addOnCap": null
}
```

#### 响应字段说明

| 字段         | 类型           | 说明                  |
| ---------- | ------------ | ------------------- |
| `memberId` | string       | 成员 ID               |
| `email`    | string       | 成员邮箱                |
| `addOnCap` | int64 或 null | 当前额度上限，`null` 表示不限制 |

#### 错误响应

**addOnCap 格式无效 (400)**

```json
{
  "requestId": "req_abc123",
  "code": "InvalidAddOnCapFormat",
  "message": "Invalid addOnCap format"
}
```

**成员不属于该团队 (404)**

```json
{
  "requestId": "req_abc123",
  "code": "UserNotTeamMember",
  "message": "User is not a member of this team"
}
```

### 9. 批量更新成员 Add-On Cap

`POST /v1/organizations/{organization_id}/batchUpdateAddOnCap`

批量更新指定成员的 Shared Add-On 额度上限（基于 Big Model Credits 配额）。单次请求最多 100 个成员，所有成员设置为相同的额度上限。

#### 路径参数

| 参数                | 类型     | 必填 | 说明    |
| ----------------- | ------ | -- | ----- |
| `organization_id` | string | 是  | 组织 ID |

#### 请求参数 (JSON)

| 字段          | 类型           | 必填 | 校验规则         | 说明                         |
| ----------- | ------------ | -- | ------------ | -------------------------- |
| `addOnCap`  | int64 或 null | 是  | 非负整数或 null   | 额度上限，`null` 表示不限制，`0` 表示禁用 |
| `memberIds` | string\[]    | 是  | 1～100 个非空字符串 | 需要更新的成员 ID 列表              |

#### 请求示例

**批量设置额度上限：**

```json
{
  "addOnCap": 1000,
  "memberIds": ["member_abc123", "member_def456"]
}
```

**批量设置为不限制：**

```json
{
  "addOnCap": null,
  "memberIds": ["member_abc123"]
}
```

#### 成功响应 (200 OK)

```json
{
  "members": [
    {
      "memberId": "member_abc123",
      "previousAddOnCap": 500
    },
    {
      "memberId": "member_def456"
    }
  ]
}
```

> 成员之前未设置限制（无限制）时，不返回 `previousAddOnCap`。

#### 响应字段说明

| 字段                           | 类型     | 说明                           |
| ---------------------------- | ------ | ---------------------------- |
| `members`                    | array  | 更新结果列表，与请求中 `memberIds` 顺序一致 |
| `members[].memberId`         | string | 成员 ID                        |
| `members[].previousAddOnCap` | int64  | 更新前的额度上限；之前无限制时不返回           |

#### 错误响应

**addOnCap 格式无效 (400)**

```json
{
  "requestId": "req_abc123",
  "code": "InvalidAddOnCapFormat",
  "message": "Invalid addOnCap format"
}
```

**memberIds 为空 (400)**

```json
{
  "requestId": "req_abc123",
  "code": "EmptyMemberIDs",
  "message": "memberIds must not be empty"
}
```

**memberIds 超过 100 个 (400)**

```json
{
  "requestId": "req_abc123",
  "code": "TooManyMemberIDs",
  "message": "memberIds must not exceed 100"
}
```

### 10. 更新成员角色

`PUT /v1/organizations/{organization_id}/members/{member_id}/role`

将组织成员的角色设置为组织管理员、组织成员、Config Admin 或 Directory。适用于 CN / Global、Teams / Enterprise，复用管理台使用的 IAM 角色变更能力。

#### 认证与权限

使用目标组织的 API Key：`Authorization: Bearer <api_key>`。API Key 必须属于路径指定的组织；服务账号凭证不能调用此接口。`member_id` 必须属于该组织。

#### 路径参数

| 参数                | 类型     | 必填 | 说明                        |
| ----------------- | ------ | -- | ------------------------- |
| `organization_id` | string | 是  | 组织 ID                     |
| `member_id`       | string | 是  | 成员 ID，可通过成员查询接口获取，不是用户 ID |

#### 请求体

```json
{
  "role": "org_admin"
}
```

| 字段     | 类型     | 必填 | 说明                                                                                            |
| ------ | ------ | -- | --------------------------------------------------------------------------------------------- |
| `role` | string | 是  | `org_admin`：组织管理员；`org_member`：组织成员；`org_config_admin`：Config Admin；`org_directory`：Directory |

`role` 不可省略、为 `null` 或为空字符串。不支持已废弃的 `org_free_member` 或其他角色。重复设置非计费角色时仍会执行 IAM 权益回收，可用于重试未完成的回收。

#### 成功响应（200 OK）

直接返回更新后的成员详情，字段与获取成员详情接口一致。

```json
{
  "id": "member_abc123",
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "name": "Alice",
  "email": "alice@example.com",
  "role": "org_admin",
  "status": "ENABLED",
  "joinedAt": "2026-09-01T08:00:00Z"
}
```

#### 业务限制

- 至少保留一名管理员（包括组织管理员和 Config Admin），具体角色切换限制与 Dashboard 共用 IAM 校验。
- 已移除的成员不能变更角色；其他不可用成员状态由 IAM 拒绝。
- Teams 升级 Enterprise 待生效期间禁止变更角色。
- Config Admin 和 Directory 的新分配要求组织已开启 DirectoryRole 灰度，未开启时返回 403。两者为非计费角色，切换后沿用 IAM 释放席位、清理计费权益及撤销会话的流程；转回计费角色需有可用席位，失败时沿用 IAM 补偿流程。特殊账号限制与 Dashboard 一致。

#### 错误响应

| 错误码                          | HTTP 状态码 | 说明                            |
| ---------------------------- | -------- | ----------------------------- |
| `BadRequest`                 | 400      | 请求体格式错误、成员 ID 无效或成员状态不允许变更    |
| `InvalidRole`                | 400      | 角色缺失或不在允许范围内                  |
| `OrgMemberAdminCountLacked`  | 400      | 不能移除最后一名管理员角色                 |
| `OrganizationPendingUpgrade` | 400      | 组织正在等待 Teams 升级 Enterprise 生效 |
| `Unauthorized`               | 401      | 凭证缺失或无效                       |
| `Forbidden`                  | 403      | 凭证无权限，或目标新角色未开启组织灰度           |
| `UserNotTeamMember`          | 404      | 成员不存在、已移除或不属于该组织              |
| `InternalError`              | 500      | 服务内部错误                        |

其他 IAM 业务错误沿用标准 OpenAPI 错误响应，包含 `requestId`、`code`、`message`。

```json
{
  "requestId": "req_abc123",
  "code": "InvalidRole",
  "message": "role must be org_admin, org_member, org_config_admin or org_directory"
}
```

#### 调用示例

```bash
curl -X PUT 'https://api.qoder.com/v1/organizations/org_xxx/members/member_abc123/role' \
  -H 'Authorization: Bearer <api_key>' \
  -H 'Content-Type: application/json' \
  -d '{"role":"org_member"}'
```

### 11. 更新成员名称

`PUT /v1/organizations/{organization_id}/members/{member_id}/profile`

更新组织成员的当前显示名称。

#### 路径参数

| 参数                | 类型     | 必填 | 说明                                     |
| ----------------- | ------ | -- | -------------------------------------- |
| `organization_id` | string | 是  | API Key 所属组织 ID                        |
| `member_id`       | string | 是  | 成员 ID，可通过成员查询接口返回的 `id` 获取，不是 `userId` |

#### 请求体

```json
{
  "name": "Alice"
}
```

| 字段     | 类型     | 必填 | 说明               |
| ------ | ------ | -- | ---------------- |
| `name` | string | 是  | 新显示名称，最多 100 个字符 |

#### 成功响应（200 OK）

返回本次修改的成员 ID、关联用户 ID 和修改后的显示名称。

```json
{
  "memberId": "member_abc123",
  "userId": "user_abc123",
  "name": "Alice"
}
```

| 字段         | 类型     | 说明               |
| ---------- | ------ | ---------------- |
| `memberId` | string | 本次修改的组织成员 ID     |
| `userId`   | string | 该成员关联的用户 ID      |
| `name`     | string | 修改后的显示名称，已去除首尾空白 |

#### 业务限制

- 仅支持修改该组织中未移除的成员；已停用成员仍可修改名称。
- 名称允许重复。提交与当前名称相同的值仍返回 `200 OK`。
- 仅修改关联账号的显示名称，不修改头像、邮箱、登录方式、角色或席位。
- 启用名称内容审核时，明确违反内容策略的名称会被拒绝。

#### 错误响应

| 错误码             | HTTP 状态码 | 说明                                                 |
| --------------- | -------- | -------------------------------------------------- |
| `BadRequest`    | 400      | 请求体格式错误、包含未知字段、请求体超过 16 KiB、ID 无效、名称不符合要求或名称内容违反策略 |
| `Unauthorized`  | 401      | 凭证缺失、无效、已撤销或已过期                                    |
| `Forbidden`     | 403      | 路径组织与 API Key 所属组织不一致，或凭证类型不支持                     |
| `NotFound`      | 404      | 成员不存在、已移除或不属于该组织                                   |
| `InternalError` | 500      | 服务内部错误                                             |

错误沿用标准 OpenAPI 响应，包含 `requestId`、`code`、`message`。

```json
{
  "requestId": "req_abc123",
  "code": "BadRequest",
  "message": "name must contain 1 to 100 characters"
}
```

#### 调用示例

```bash
curl -X PUT 'https://api.qoder.com/v1/organizations/org_xxx/members/member_abc123/profile' \
  -H 'Authorization: Bearer <api_key>' \
  -H 'Content-Type: application/json' \
  -d '{"name":"Alice"}'
```

<a id="invitations" />

<a id="11-批量创建邮件邀请" />

### 12. 批量创建邮件邀请

`POST /v1/organizations/{organization_id}/members/emailInvitations`

邀请用户加入组织。当前通过邮件发送邀请，被邀请人通过邮件链接注册或登录后接受邀请。

#### 路径参数

| 参数                | 类型     | 必填 | 说明       |
| ----------------- | ------ | -- | -------- |
| `organization_id` | string | 是  | 组织 UUID。 |

<a id="invitation-requirements" />

#### 邮件邀请前置条件

- 创建、撤销、重发和删除邀请均受组织套餐限制。套餐过期、暂停、取消，或当前为已生效的免费套餐时，写操作会被拒绝；列表查询仍可使用。
- 创建邀请时还需有可分配的席位。发送邀请不会预留席位，接受邀请时仍会检查并分配席位。
- 邮箱域名已由其他组织管理时，不能向该邮箱发送邀请。若部署启用了邮箱域名校验（默认关闭），目标组织还须有已验证且启用的邮箱域名，受邀邮箱须与之匹配。

支持部分成功。每个邮箱的失败原因放在 `failedEmails` 中；即使所有邮箱都失败，也可能返回 `200 OK`。请求参数或组织前置条件不满足时，整个请求返回错误。

#### 请求体

| 字段               | 类型        | 必填 | 说明                                                                                                         |
| ---------------- | --------- | -- | ---------------------------------------------------------------------------------------------------------- |
| `emails`         | string\[] | 是  | 每批 1 至 3000 个邮箱。去除首尾空白并转为小写；空字符串被忽略，处理后为空则报错。                                                              |
| `role`           | string    | 否  | `org_member` 或 `org_admin`，默认 `org_member`。                                                                |
| `inviterId`      | string    | 否  | 邀请人的用户 UUID，须为本组织有效管理员（`org_admin` 或 `org_config_admin`），使用成员的 `userId`。省略时使用组织创建者；创建者信息缺失或不符合管理员资格时须显式提供。 |
| `expiresInHours` | int32     | 否  | 有效期小时数，24 至 720；省略或超出该范围的 int32 值使用 168（7 天）；小数或超出 int32 范围的值会使请求体解析失败。                                    |

#### 请求示例

```json
{
  "emails": ["zhangsan@example.com", "invalid-email"],
  "role": "org_member"
}
```

#### 成功响应（200 OK）

```json
{
  "invitations": [
    {
      "id": "660e8400-e29b-41d4-a716-446655440001",
      "organizationId": "550e8400-e29b-41d4-a716-446655440000",
      "email": "zhangsan@example.com",
      "role": "org_member",
      "status": "PENDING",
      "expiresAt": "2026-10-22T08:00:00Z",
      "batchId": "770e8400-e29b-41d4-a716-446655440002",
      "createdAt": "2026-10-15T08:00:00Z",
      "updatedAt": "2026-10-15T08:00:00Z"
    }
  ],
  "failedEmails": [
    {
      "email": "invalid-email",
      "reason": "invalid email format"
    }
  ],
  "totalSent": 1,
  "totalFailed": 1
}
```

#### 响应字段说明

| 字段             | 类型    | 说明                                                            |
| -------------- | ----- | ------------------------------------------------------------- |
| `invitations`  | array | 创建成功的[邮件邀请对象](#invitation-object)，同一批次共享 `batchId`。无成功项时为空数组。 |
| `failedEmails` | array | 失败项，每项包含 `email` 和 `reason`；无失败项时为空数组。                        |
| `totalSent`    | int32 | 创建成功的邀请数。邮件异步发送，此值不表示送达数量。                                    |
| `totalFailed`  | int32 | 失败项数量，包括校验失败和写入失败。                                            |

#### 单个邮箱的失败原因

`failedEmails[].reason` 可能是错误码或文本，请保留原值以便排查。

| reason                                             | 说明                         |
| -------------------------------------------------- | -------------------------- |
| `invalid email format`                             | 邮箱格式无效。                    |
| `duplicate email in batch`                         | 规范化后在同一批次中重复。              |
| `pending invitation already exists for this email` | 已有待接受的邀请。                  |
| `this email has already joined the organization`   | 已有已接受的邀请记录。                |
| `OrgEmailInvitationUserInAnotherOrg`               | 用户已有组织成员关系，也可能已在当前组织中。     |
| `OrgEmailInvitationDomainOwnedByAnotherOrg`        | 邮箱域名由其他组织管理。               |
| `OrgEmailInvitationDomainNotMatched`               | 启用域名校验时，邮箱不匹配本组织的已验证域名。    |
| `internal_error_batch_write_failed`                | 批量写入失败。保留已成功项，仅针对失败项排查或重试。 |

根据 `reason` 解决失败原因后，通过创建接口重新提交需要重试的邮箱。不要重复提交已成功项；已有待接受邀请时，使用重发接口。

<a id="list-invitations" />

<a id="12-列出邮件邀请" />

### 13. 列出邮件邀请

`GET /v1/organizations/{organization_id}/members/emailInvitations`

#### 路径参数

| 参数                | 类型     | 必填 | 说明       |
| ----------------- | ------ | -- | -------- |
| `organization_id` | string | 是  | 组织 UUID。 |

#### 查询参数

| 参数           | 类型      | 必填 | 说明                                                                |
| ------------ | ------- | -- | ----------------------------------------------------------------- |
| `status`     | string  | 否  | `PENDING`、`JOINED`、`EXPIRED` 或 `CANCELLED`。省略时查询全部状态。             |
| `batchId`    | string  | 否  | 按创建响应中的批次 UUID 筛选。                                                |
| `maxResults` | integer | 否  | 默认 20，最大 100。可解析为 int32 的正整数超过 100 时取 100；非正数或无法解析为 int32 时使用 20。 |
| `nextToken`  | string  | 否  | 上一页返回的分页标记，首页不传。                                                  |

`status` 不在上述枚举中，或 `batchId` 不是有效 UUID 时，返回 `400 BadRequest`。

#### 成功响应（200 OK）

以下为最后一页：

```json
{
  "invitations": [
    {
      "id": "660e8400-e29b-41d4-a716-446655440001",
      "organizationId": "550e8400-e29b-41d4-a716-446655440000",
      "email": "zhangsan@example.com",
      "role": "org_member",
      "status": "PENDING",
      "expiresAt": "2026-10-22T08:00:00Z",
      "batchId": "770e8400-e29b-41d4-a716-446655440002",
      "createdAt": "2026-10-15T08:00:00Z",
      "updatedAt": "2026-10-15T08:00:00Z"
    }
  ],
  "maxResults": 20
}
```

`invitations` 是邀请数组，`maxResults` 是本次采用的每页数量。有下一页时返回 `nextToken`，后续请求原样传回；最后一页省略该字段。空列表返回 `invitations: []`。无效的 `nextToken` 会回到第一页。

<a id="invitation-object" />

#### 邮件邀请对象

创建和列表响应中的 `invitations[]`、重发响应中的 `invitation` 使用相同结构。时间字段为 RFC 3339 字符串。

| 字段               | 类型     | 说明                                                            |
| ---------------- | ------ | ------------------------------------------------------------- |
| `id`             | string | 邀请 UUID，用于后续撤销、重发或删除。                                         |
| `organizationId` | string | 组织 ID。                                                        |
| `email`          | string | 受邀邮箱。                                                         |
| `role`           | string | 预分配角色，`org_member` 或 `org_admin`。                             |
| `status`         | string | `PENDING`（待接受）、`JOINED`（已加入）、`EXPIRED`（已过期）、`CANCELLED`（已撤销）。 |
| `expiresAt`      | string | 过期时间。                                                         |
| `joinedUserId`   | string | 加入后的用户 ID，无值时省略。                                              |
| `joinedAt`       | string | 加入时间，无值时省略。                                                   |
| `emailSentAt`    | string | 已记录的邮件发送时间，无值时省略。当前发送流程不保证更新此字段，不能用它判断邮件是否送达。                 |
| `cancelledAt`    | string | 撤销时间，无值时省略。                                                   |
| `batchId`        | string | 批次 ID，无值时省略。                                                  |
| `createdAt`      | string | 创建时间。                                                         |
| `updatedAt`      | string | 更新时间。                                                         |

<a id="cancel-invitation" />

<a id="13-撤销邮件邀请" />

### 14. 撤销邮件邀请

`POST /v1/organizations/{organization_id}/members/emailInvitations/{invitation_id}/cancel`

#### 路径参数

| 参数                | 类型     | 必填 | 说明                   |
| ----------------- | ------ | -- | -------------------- |
| `organization_id` | string | 是  | 组织 UUID。             |
| `invitation_id`   | string | 是  | 邀请 UUID，取邀请对象的 `id`。 |

撤销、重发和删除邀请同样受[组织套餐限制](#invitation-requirements)。

仅可撤销 `PENDING` 邀请。撤销后邀请失效，记录保留为 `CANCELLED`。无需请求体。

#### 成功响应（200 OK）

`id` 为被撤销的邀请 ID：

```json
{
  "id": "660e8400-e29b-41d4-a716-446655440001"
}
```

<a id="resend-invitation" />

<a id="14-重发邮件邀请" />

### 15. 重发邮件邀请

`POST /v1/organizations/{organization_id}/members/emailInvitations/{invitation_id}/resend`

#### 路径参数

| 参数                | 类型     | 必填 | 说明                   |
| ----------------- | ------ | -- | -------------------- |
| `organization_id` | string | 是  | 组织 UUID。             |
| `invitation_id`   | string | 是  | 邀请 UUID，取邀请对象的 `id`。 |

撤销、重发和删除邀请同样受[组织套餐限制](#invitation-requirements)。

无需请求体，仅支持 `EXPIRED` 状态。

- `EXPIRED`：创建新邀请，保留邮箱、角色和邀请人，重新检查创建前置条件。新邀请有新的 ID、链接和批次 ID，有效期为默认 168 小时。创建成功后尝试删除旧记录；旧记录删除失败不影响成功响应。后续操作使用响应中的新 ID。

重发依据邀请的 `status` 分支处理，状态刷新可能有延迟。若 `expiresAt` 已过但仍返回 `PENDING`，不能重发；需要新邀请时，先通过列表查询确认状态已变为 `EXPIRED`。

发送失败不会作为该接口的错误返回，`200 OK` 不代表邮件已送达。

#### 成功响应（200 OK）

`invitation` 为本次使用的邀请对象：

```json
{
  "invitation": {
    "id": "660e8400-e29b-41d4-a716-446655440004",
    "organizationId": "550e8400-e29b-41d4-a716-446655440000",
    "email": "zhangsan@example.com",
    "role": "org_member",
    "status": "PENDING",
    "expiresAt": "2026-10-22T08:00:00Z",
    "batchId": "770e8400-e29b-41d4-a716-446655440002",
    "createdAt": "2026-10-15T08:00:00Z",
    "updatedAt": "2026-10-15T08:00:00Z"
  }
}
```

<a id="delete-invitation" />

<a id="15-删除邮件邀请" />

### 16. 删除邮件邀请

`DELETE /v1/organizations/{organization_id}/members/emailInvitations/{invitation_id}`

#### 路径参数

| 参数                | 类型     | 必填 | 说明                   |
| ----------------- | ------ | -- | -------------------- |
| `organization_id` | string | 是  | 组织 UUID。             |
| `invitation_id`   | string | 是  | 邀请 UUID，取邀请对象的 `id`。 |

撤销、重发和删除邀请同样受[组织套餐限制](#invitation-requirements)。

无需请求体，可删除任意状态的邀请记录。待接受的邀请同时失效。删除 `JOINED` 记录不会移除组织成员；移除成员请使用[删除成员](#member-removal)。

#### 成功响应（200 OK）

`id` 为被删除的邀请 ID：

```json
{
  "id": "660e8400-e29b-41d4-a716-446655440001"
}
```

以下链接邀请和审批接口适用于 Global。请使用目标组织的 API Key，服务账号凭证不能调用。组织套餐须支持邀请功能。

### 17. 获取邀请链接设置

`GET /v1/organizations/{organization_id}/settings/invitationLink`

查询邀请链接开关。未配置时，`enabled` 为 `false`。

#### 路径参数

| 参数                | 类型     | 必填 | 说明      |
| ----------------- | ------ | -- | ------- |
| `organization_id` | string | 是  | 组织 UUID |

#### 成功响应（200 OK）

```json
{"enabled":false}
```

### 18. 更新邀请链接设置

`PUT /v1/organizations/{organization_id}/settings/invitationLink`

启用或关闭邀请链接。关闭后，已有邀请码和申请仍保留。

#### 路径参数

| 参数                | 类型     | 必填 | 说明      |
| ----------------- | ------ | -- | ------- |
| `organization_id` | string | 是  | 组织 UUID |

#### 请求体

| 字段        | 类型      | 必填 | 说明                 |
| --------- | ------- | -- | ------------------ |
| `enabled` | boolean | 是  | 必须显式传入，不接受 `null`。 |

#### 请求示例

```json
{"enabled":true}
```

#### 成功响应（200 OK）

```json
{"enabled":true}
```

#### 错误响应

| 错误码          | HTTP 状态码 | 说明                           |
| ------------ | -------- | ---------------------------- |
| `BadRequest` | 400      | `enabled` 缺失、为 `null` 或格式无效。 |

### 19. 创建邀请码

`POST /v1/organizations/{organization_id}/invitationCode`

创建邀请码。需先开启邀请链接，最多可保留 20 个有效邀请码。

#### 路径参数

| 参数                | 类型     | 必填 | 说明      |
| ----------------- | ------ | -- | ------- |
| `organization_id` | string | 是  | 组织 UUID |

#### 请求体

| 字段               | 类型            | 必填 | 说明                                                     |
| ---------------- | ------------- | -- | ------------------------------------------------------ |
| `operatorUserId` | string        | 是  | 本组织有效管理员的用户 UUID，角色为 `org_admin` 或 `org_config_admin`。 |
| `expiresAt`      | string 或 null | 否  | 未来的 RFC 3339 时间戳。省略或传 `null` 表示永不过期。                   |

#### 请求示例

```json
{"operatorUserId":"550e8400-e29b-41d4-a716-446655440020","expiresAt":"2027-01-01T00:00:00Z"}
```

#### 成功响应（200 OK）

```json
{"invitationCode":{"id":"code_id","code":"example-code","link":"https://qoder.com/organization/invitation/example-code","expiresAt":"2027-01-01T00:00:00Z","createdAt":"2026-11-06T00:00:00Z"}}
```

#### 响应字段说明

| 字段                         | 类型     | 说明          |
| -------------------------- | ------ | ----------- |
| `invitationCode.id`        | string | 邀请码记录 ID    |
| `invitationCode.code`      | string | 撤销时使用的邀请码   |
| `invitationCode.link`      | string | 邀请页面 URL    |
| `invitationCode.expiresAt` | string | 过期时间，未设置时省略 |
| `invitationCode.createdAt` | string | 创建时间        |

#### 错误响应

| 错误码                            | HTTP 状态码 | 说明                      |
| ------------------------------ | -------- | ----------------------- |
| `InvalidParameter`             | 400      | `operatorUserId` 缺失或无效。 |
| `BadRequest`                   | 400      | `expiresAt` 无效或不是未来时间。  |
| `OrgInvitationCodeLimitExceed` | 400      | 有效邀请码数量已达上限。            |
| `Forbidden`                    | 403      | 用户不是本组织有效管理员。           |

### 20. 列出有效邀请码

`GET /v1/organizations/{organization_id}/invitationCodes`

查询该组织的有效邀请码。

#### 路径参数

| 参数                | 类型     | 必填 | 说明      |
| ----------------- | ------ | -- | ------- |
| `organization_id` | string | 是  | 组织 UUID |

#### 查询参数

| 参数           | 类型      | 必填 | 说明                |
| ------------ | ------- | -- | ----------------- |
| `maxResults` | integer | 否  | 默认 20，最大 100      |
| `nextToken`  | string  | 否  | 上一页返回的游标，无效时返回第一页 |

#### 成功响应（200 OK）

```json
{"invitationCodes":[],"maxResults":20}
```

`invitationCodes[]` 使用上述邀请码对象。最后一页不返回 `nextToken`。

### 21. 撤销邀请码

`PUT /v1/organizations/{organization_id}/invitationCodes/{code}/revoke`

撤销邀请码，已有申请和成员不受影响。

#### 路径参数

| 参数                | 类型     | 必填 | 说明                              |
| ----------------- | ------ | -- | ------------------------------- |
| `organization_id` | string | 是  | 组织 UUID                         |
| `code`            | string | 是  | 完整邀请码，作为路径段进行 URL 编码。请勿使用记录 ID。 |

无需请求体。

#### 成功响应（200 OK）

```json
{}
```

#### 错误响应

| 错误码        | HTTP 状态码 | 说明             |
| ---------- | -------- | -------------- |
| `NotFound` | 404      | 邀请码不存在或属于其他组织。 |

### 22. 列出加入申请

`GET /v1/organizations/{organization_id}/invitations`

查询加入该组织的申请。

#### 路径参数

| 参数                | 类型     | 必填 | 说明      |
| ----------------- | ------ | -- | ------- |
| `organization_id` | string | 是  | 组织 UUID |

#### 查询参数

| 参数           | 类型      | 必填 | 说明                                           |
| ------------ | ------- | -- | -------------------------------------------- |
| `status`     | string  | 否  | `PENDING`、`APPROVED` 或 `REJECTED`。省略时查询全部状态。 |
| `maxResults` | integer | 否  | 默认 20，最大 100                                 |
| `nextToken`  | string  | 否  | 上一页返回的游标，无效时返回第一页                            |

#### 成功响应（200 OK）

```json
{"invitations":[{"id":"application_id","invitee":{"userId":"user_id","name":"Alice","email":"alice@example.com"},"status":"PENDING","createdAt":"2026-11-06T00:00:00Z"}],"maxResults":20}
```

#### 响应字段说明

| 字段                           | 类型     | 说明                             |
| ---------------------------- | ------ | ------------------------------ |
| `invitations[].id`           | string | 申请 ID                          |
| `invitations[].invitee`      | object | 申请人的 `userId`、`name` 和 `email` |
| `invitations[].status`       | string | 申请状态                           |
| `invitations[].createdAt`    | string | 申请时间                           |
| `invitations[].assignedRole` | string | 分配的角色，未设置时省略                   |
| `invitations[].processedAt`  | string | 处理时间，未设置时省略                    |
| `invitations[].processorId`  | string | 记录的管理员用户 ID，未设置时省略             |
| `nextToken`                  | string | 下一页游标，最后一页不返回                  |

### 23. 通过加入申请

`POST /v1/organizations/{organization_id}/invitations/{invitation_id}/approve`

通过状态为 `PENDING` 的申请并创建组织成员。

#### 路径参数

| 参数                | 类型     | 必填 | 说明        |
| ----------------- | ------ | -- | --------- |
| `organization_id` | string | 是  | 组织 UUID   |
| `invitation_id`   | string | 是  | 加入申请 UUID |

#### 请求体

| 字段               | 类型     | 必填 | 说明                                                            |
| ---------------- | ------ | -- | ------------------------------------------------------------- |
| `role`           | string | 是  | `org_member`、`org_admin`、`org_config_admin` 或 `org_directory` |
| `operatorUserId` | string | 是  | 本组织有效管理员的用户 UUID，角色为 `org_admin` 或 `org_config_admin`。        |

#### 请求示例

```json
{"role":"org_member","operatorUserId":"550e8400-e29b-41d4-a716-446655440020"}
```

#### 成功响应（200 OK）

```json
{"invitation":{"id":"application_id","invitee":{"userId":"user_id","name":"Alice","email":"alice@example.com"},"status":"APPROVED","createdAt":"2026-11-06T00:00:00Z","assignedRole":"org_member","processorId":"550e8400-e29b-41d4-a716-446655440020"}}
```

`invitation` 对象的字段与「列出加入申请」一致。

#### 错误响应

| 错误码                              | HTTP 状态码 | 说明              |
| -------------------------------- | -------- | --------------- |
| `InvalidRole`                    | 400      | 角色缺失或无效。        |
| `InvalidParameter`               | 400      | 管理员用户 ID 缺失或无效。 |
| `OrgInvitationRequestNotPending` | 400      | 申请已处理。          |
| `Forbidden`                      | 403      | 用户不是本组织有效管理员。   |

审批和成员创建均成功时才返回 200。若响应提示 `approval may already be recorded` 或 `approval recorded but member creation is incomplete`，请先查询申请和成员状态，再决定是否重试。遇到这些错误或请求超时时，请勿自动重试。

### 24. 拒绝加入申请

`POST /v1/organizations/{organization_id}/invitations/{invitation_id}/reject`

拒绝状态为 `PENDING` 的申请。

#### 路径参数

| 参数                | 类型     | 必填 | 说明        |
| ----------------- | ------ | -- | --------- |
| `organization_id` | string | 是  | 组织 UUID   |
| `invitation_id`   | string | 是  | 加入申请 UUID |

#### 请求体

| 字段               | 类型     | 必填 | 说明                                                     |
| ---------------- | ------ | -- | ------------------------------------------------------ |
| `operatorUserId` | string | 是  | 本组织有效管理员的用户 UUID，角色为 `org_admin` 或 `org_config_admin`。 |

#### 请求示例

```json
{"operatorUserId":"550e8400-e29b-41d4-a716-446655440020"}
```

#### 成功响应（200 OK）

```json
{"invitation":{"id":"application_id","invitee":{"userId":"user_id","name":"Alice","email":"alice@example.com"},"status":"REJECTED","createdAt":"2026-11-06T00:00:00Z","processorId":"550e8400-e29b-41d4-a716-446655440020"}}
```

`invitation` 对象的字段与「列出加入申请」一致。

#### 错误响应

| 错误码                              | HTTP 状态码 | 说明              |
| -------------------------------- | -------- | --------------- |
| `InvalidParameter`               | 400      | 管理员用户 ID 缺失或无效。 |
| `OrgInvitationRequestNotPending` | 400      | 申请已处理。          |
| `Forbidden`                      | 403      | 用户不是本组织有效管理员。   |

### 25. 重置成员密码

`POST /v1/organizations/{organization_id}/members/resetPassword`

重置成员密码，并使旧会话和令牌失效。使用目标组织的 API Key；服务账号凭证不能调用。

#### 路径参数

| 参数                | 类型     | 必填 | 说明      |
| ----------------- | ------ | -- | ------- |
| `organization_id` | string | 是  | 组织 UUID |

#### 请求体

| 字段            | 类型     | 必填 | 说明                                                  |
| ------------- | ------ | -- | --------------------------------------------------- |
| `email`       | string | 是  | 成员实际使用的登录邮箱，精确匹配                                    |
| `newPassword` | string | 是  | 8～72 个 ASCII 字符，包含大写、小写、数字和特殊字符；仅允许 `!` 至 `~`，不允许空格 |

#### 请求示例

```json
{"email":"alice@example.com","newPassword":"NewStrongPass1!"}
```

#### 成功响应（200 OK）

```json
{"requestId":"req_abc123"}
```

仅支持本组织未删除且状态有效的成员。登录邮箱域名须由本组织验证并启用；账号须已设置本地密码，且当前策略允许密码登录。不发送密码邮件。

#### 错误响应

| 错误码                           | HTTP 状态码 | 说明                 |
| ----------------------------- | -------- | ------------------ |
| `BadRequest`                  | 400      | 参数无效或密码强度不足        |
| `OrgEmailDomainNotVerified`   | 403      | 邮箱域名不属于本组织、未验证或未启用 |
| `PasswordLoginUnsupported`    | 403      | 账号不支持本地密码登录        |
| `MemberNotFound`              | 404      | 成员不存在、已移除或不属于该组织   |
| `SessionRevocationIncomplete` | 409      | 密码已更新，但旧会话或令牌撤销不完整 |
| `PasswordResetResultUnknown`  | 503      | 无法确认重置结果           |

遇到 409、503 或请求超时，不要自动重试；请记录 `requestId` 并联系技术支持核实结果。

## 错误码

| 错误码                                         | HTTP 状态码 | 说明                                                                                                                                               |
| ------------------------------------------- | -------- | ------------------------------------------------------------------------------------------------------------------------------------------------ |
| `BadRequest`                                | 400      | 请求参数无效（如 member\_id 为空）；邀请接口：请求体无效、`status` / `batchId` 无效，或缺少组织订阅记录。                                                                            |
| `InvalidParameter`                          | 400      | 创建成员的 `email` 或 `name` 缺失或非法，或 `userId` 非法、与 `email` 同时使用；邀请接口：邮箱列表为空，或邀请人 / 邀请 ID 无效。`inviterId is required` 表示组织缺少创建者信息或创建者不符合管理员资格，需要显式传入邀请人。 |
| `InvalidPassword`                           | 400      | 密码缺失或不符合强度要求                                                                                                                                     |
| `InvalidRole`                               | 400      | 成员角色非法                                                                                                                                           |
| `EmailDomainRequired`                       | 400      | 组织未配置已验证且启用的邮箱域名                                                                                                                                 |
| `EmailDomainNotSupported`                   | 400      | 邮箱域名未在组织中启用                                                                                                                                      |
| `InsufficientSeats`                         | 400      | 组织没有可用席位                                                                                                                                         |
| `InvalidBatchQuotaRequest`                  | 400      | 批量用量查询的 JSON 请求体格式无效                                                                                                                             |
| `InvalidAddOnCapFormat`                     | 400      | addOnCap 格式无效                                                                                                                                    |
| `InvalidBatchAddOnCapRequest`               | 400      | 批量 Add-On Cap 的 JSON 请求体格式无效                                                                                                                     |
| `EmptyMemberIDs`                            | 400      | `memberIds` 为空                                                                                                                                   |
| `TooManyMemberIDs`                          | 400      | `memberIds` 超过 100 个                                                                                                                             |
| `EmptyMemberIDAtIndex`                      | 400      | `memberIds` 中存在空字符串                                                                                                                              |
| `InsufficientMembers`                       | 400      | 组织成员数量不能低于最低要求                                                                                                                                   |
| `OrgEmailInvitationInviterNotFound`         | 400      | 邀请人用户不存在。                                                                                                                                        |
| `OrgEmailInvitationBatchSizeExceeded`       | 400      | 批量邀请数量超过 3000。                                                                                                                                   |
| `OrgInvitationInsufficientSeats`            | 400      | 创建邀请时组织没有可用席位。                                                                                                                                   |
| `OrgEmailInvitationNoVerifiedDomain`        | 400      | 启用域名校验时，组织没有已验证且启用的域名。                                                                                                                           |
| `OrgEmailInvitationDomainOwnedByAnotherOrg` | 400      | 重发邀请的邮箱域名由其他组织管理。                                                                                                                                |
| `OrgEmailInvitationOrgMismatch`             | 400      | 邀请不属于指定组织。                                                                                                                                       |
| `OrgEmailInvitationCannotCancel`            | 400      | 邀请不是 `PENDING` 状态。                                                                                                                               |
| `OrgEmailInvitationStatusNotResendable`     | 400      | 邀请不是 `EXPIRED` 状态。                                                                                                                               |
| `OrgEmailInvitationCannotResend`            | 400      | 过期邀请重建时未创建成功；订阅、席位等请求级失败会直接返回对应错误码。                                                                                                              |
| `Unauthorized`                              | 401      | API Key 缺失或无效                                                                                                                                    |
| `Forbidden`                                 | 403      | 无权限访问该组织，或传入的管理员用户 ID 不符合资格                                                                                                                      |
| `OrganizationPlanExpired`                   | 403      | 组织套餐过期、暂停、取消，或当前为已生效的免费套餐，禁止创建、撤销、重发和删除邀请。                                                                                                       |
| `NotFound`                                  | 404      | 成员或邀请不存在。                                                                                                                                        |
| `UserNotTeamMember`                         | 404      | 用户不是该团队的成员                                                                                                                                       |
| `EmailAlreadyExists`                        | 409      | 邮箱已经注册                                                                                                                                           |
| `OrgInvitationUserAlreadyInOrg`             | 409      | 用户已是本组织成员                                                                                                                                        |
| `OrgInvitationUserInOtherOrg`               | 409      | 用户已是其他组织成员                                                                                                                                       |
| `InternalError`                             | 500      | 服务器内部错误                                                                                                                                          |

请求级错误使用 `requestId`、`code` 和 `message`，与 `200 OK` 响应中的 `failedEmails` 分开处理。例如过期重发时，原邀请人不存在则返回 400：

```json
{
  "requestId": "req_abc123",
  "code": "OrgEmailInvitationInviterNotFound",
  "message": "Inviter user does not exist, please provide a valid user id as inviter"
}
```

错误响应结构见 [约定与规范](/zh/account/teams/openapi/conventions) 中的「错误响应」一节。

## 使用示例

### 列出成员

```bash
curl -X GET "https://api.qoder.com/v1/organizations/org_xxx/members?maxResults=20" \
  -H "Authorization: Bearer <api_key>"
```

### 按邮箱精准搜索成员

```bash
curl -X GET "https://api.qoder.com/v1/organizations/org_xxx/members?email=zhangsan@example.com" \
  -H "Authorization: Bearer <api_key>"
```

### 按用户 ID 精确搜索成员

```bash
curl -X GET "https://api.qoder.com/v1/organizations/org_xxx/members?userId=550e8400-e29b-41d4-a716-446655440000" \
  -H "Authorization: Bearer <api_key>"
```

### 列出成员（包含已移除）

```bash
curl -X GET "https://api.qoder.com/v1/organizations/org_xxx/members?includeDeleted=true" \
  -H "Authorization: Bearer <api_key>"
```

### 获取成员详情

```bash
curl -X GET "https://api.qoder.com/v1/organizations/org_xxx/members/member_abc123" \
  -H "Authorization: Bearer <api_key>"
```

### 创建成员

```bash
curl -X POST "https://api.qoder.com/v1/organizations/org_xxx/members" \
  -H "Authorization: Bearer <api_key>" \
  -H "Content-Type: application/json" \
  -d '{"email":"alice@example.com","name":"Alice","password":"StrongPassword123!","role":"org_member"}'
```

### 获取成员统计

```bash
curl -X GET "https://api.qoder.com/v1/organizations/org_xxx/members/statistics" \
  -H "Authorization: Bearer <api_key>"
```

### 删除成员

```bash
curl -X DELETE "https://api.qoder.com/v1/organizations/org_xxx/members/member_abc123" \
  -H "Authorization: Bearer <api_key>"
```

### 更新成员 Add-On Cap

```bash
curl -X PUT "https://api.qoder.com/v1/organizations/org_xxx/members/member_abc123/addon-cap" \
  -H "Authorization: Bearer <api_key>" \
  -H "Content-Type: application/json" \
  -d '{
    "addOnCap": 1000
  }'
```

### 获取成员用量

```bash
curl -X GET "https://api.qoder.com/v1/organizations/org_xxx/members/member_abc123/quota" \
  -H "Authorization: Bearer <api_key>"
```

### 批量获取成员用量

```bash
curl -X POST "https://api.qoder.com/v1/organizations/org_xxx/members/batchGetQuota" \
  -H "Authorization: Bearer <api_key>" \
  -H "Content-Type: application/json" \
  -d '{
    "memberIds": ["member_abc123", "member_def456"]
  }'
```

### 批量更新成员 Add-On Cap

```bash
curl -X POST "https://api.qoder.com/v1/organizations/org_xxx/batchUpdateAddOnCap" \
  -H "Authorization: Bearer <api_key>" \
  -H "Content-Type: application/json" \
  -d '{
    "addOnCap": 1000,
    "memberIds": ["member_abc123", "member_def456"]
  }'
```

### 批量创建邮件邀请

```bash
curl -X POST "https://api.qoder.com/v1/organizations/org_xxx/members/emailInvitations" \
  -H "Authorization: Bearer <api_key>" \
  -H "Content-Type: application/json" \
  -d '{"emails":["zhangsan@example.com","invalid-email"],"role":"org_member"}'
```

### 列出邮件邀请

```bash
curl --get "https://api.qoder.com/v1/organizations/org_xxx/members/emailInvitations" \
  -H "Authorization: Bearer <api_key>" \
  --data-urlencode "status=PENDING" \
  --data-urlencode "maxResults=20"
```

### 撤销邮件邀请

```bash
curl -X POST "https://api.qoder.com/v1/organizations/org_xxx/members/emailInvitations/660e8400-e29b-41d4-a716-446655440001/cancel" \
  -H "Authorization: Bearer <api_key>"
```

### 重发邮件邀请

各操作示例独立使用。将下面的 ID 替换为实际处于 `EXPIRED` 状态的邀请 ID；已撤销的邀请不能重发。

```bash
curl -X POST "https://api.qoder.com/v1/organizations/org_xxx/members/emailInvitations/660e8400-e29b-41d4-a716-446655440004/resend" \
  -H "Authorization: Bearer <api_key>"
```

### 删除邮件邀请

```bash
curl -X DELETE "https://api.qoder.com/v1/organizations/org_xxx/members/emailInvitations/660e8400-e29b-41d4-a716-446655440001" \
  -H "Authorization: Bearer <api_key>"
```
