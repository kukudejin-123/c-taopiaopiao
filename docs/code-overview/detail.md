# 元宝电影院系统 — 代码详解文档

## 1. 项目概述

**项目名称**：元宝电影院（YUANBAO CINEMA）在线选座购票系统

**技术栈**：
- **框架**：.NET 10.0 WinForms（Windows 桌面应用）
- **数据库**：MySQL 8.x（通过 `MySql.Data 9.6.0` NuGet 包连接）
- **语言**：C# 13（启用 Nullable、ImplicitUsings）
- **UI 模式**：无边框窗口 + 自定义主题系统（`Theme.cs` 统一管理）

**项目文件**：`zb2026.csproj`，解决方案 `WinFormsApp1.slnx`

---

## 2. 系统架构

### 2.1 整体分层

```
┌─────────────────────────────────────────────────────┐
│                    UI 层（WinForms 窗体）             │
│  FrmEntry → FrmCustomerLogin / FrmLogin             │
│  FrmCustomerMain → FrmSeatSelection → FrmOrderConfirm│
│  FrmAdminMain → FrmAddMovie / FrmAddScreening       │
├─────────────────────────────────────────────────────┤
│                  业务逻辑层                          │
│  MovieService（自动上下架）  PosterGenerator（海报生成）│
│  CurrentUser（当前用户状态）                          │
├─────────────────────────────────────────────────────┤
│                  数据访问层                          │
│  DBHelper（MySQL 连接 + CRUD）                       │
├─────────────────────────────────────────────────────┤
│                  数据模型层                          │
│  Models.cs（Movie, Cinema, Screening, Seat, Order...）│
├─────────────────────────────────────────────────────┤
│                  基础设施层                          │
│  Theme.cs（统一设计系统：颜色、字体、尺寸、复用组件）   │
└─────────────────────────────────────────────────────┘
```

### 2.2 窗体导航流程

```
FrmEntry（入口选择页）
  ├─→ [顾客购票] → FrmCustomerLogin（顾客登录）
  │                    ├─→ FrmRegister（注册）
  │                    └─→ FrmCustomerMain（顾客主界面）
  │                          ├─ 正在热映（电影海报 + 场次列表）
  │                          ├─ 即将上映
  │                          ├─ 影院浏览（影院 → 场次）
  │                          ├─ 我的订单 → FrmMyOrders
  │                          ├─ 我的优惠券 → FrmMyCoupons
  │                          └─ 选座购票 → FrmSeatSelection
  │                                          └─→ FrmOrderConfirm
  │                                                └─→ FrmCouponSelect（选优惠券）
  │
  └─→ [后台管理] → FrmLogin（管理员登录）
                      └─→ FrmMain（管理入口）
                            ├─→ 职工管理 → FrmzgInfo → frmAddZgInfo
                            └─→ FrmAdminMain（管理后台）
                                  ├─ 电影管理（增删改 + 上下架）
                                  ├─ 场次管理（增删改）
                                  └─ 订单管理（查看）
```

---

## 3. 核心文件详解

### 3.1 `Program.cs` — 程序入口

```csharp
Application.Run(new FrmEntry());
```

- 程序启动时直接显示 `FrmEntry`（入口选择页）
- 使用 `[STAThread]` 标记，WinForms 单线程模型要求

---

### 3.2 `Theme.cs` — 统一设计系统

这是整个 UI 的"设计规范文件"，集中定义了所有视觉元素。

#### 颜色体系

| 分类 | 字段 | 色值 | 用途 |
|------|------|------|------|
| **主色调** | `DarkNavy` | `RGB(28,30,58)` | 顶栏/深色背景 |
| | `NavBar` | `RGB(48,50,78)` | 导航栏背景 |
| | `BgLight` | `RGB(242,243,248)` | 主背景浅色 |
| **品牌金色** | `Gold` | `RGB(255,190,40)` | 主按钮/强调色 |
| | `GoldHover` | `RGB(240,170,20)` | 按钮悬浮态 |
| | `GoldLight` | `RGB(255,215,60)` | Logo/品牌文字 |
| **功能色** | `Danger` | `RGB(240,70,60)` | 删除/取消 |
| | `Success` | `RGB(46,204,113)` | 确认/成功 |
| | `Info` | `RGB(52,152,219)` | 信息/刷新 |
| **文字色** | `TextDark` | `RGB(34,36,58)` | 标题 |
| | `TextBody` | `RGB(62,64,82)` | 正文 |
| | `TextMuted` | `RGB(140,142,158)` | 辅助文字 |
| **座位色** | `SeatAvail` | `RGB(80,190,110)` | 可选座位（绿色） |
| | `SeatSelected` | `RGB(80,160,255)` | 已选座位（蓝色） |
| | `SeatSold` | `RGB(180,182,190)` | 已售座位（灰色） |
| | `SeatVip` | `RGB(255,210,120)` | VIP 座位（金色） |
| **订单状态色** | `StatusPending` | `RGB(255,150,30)` | 待支付（橙色） |
| | `StatusPaid` | `RGB(50,180,80)` | 已支付（绿色） |
| | `StatusCancelled` | `RGB(160,162,170)` | 已取消（灰色） |
| | `StatusRefunded` | `RGB(52,152,219)` | 已退款（蓝色） |

#### 字体体系

| 字段 | 字体 | 大小 | 样式 | 用途 |
|------|------|------|------|------|
| `FrmDefault` | 微软雅黑 | 9pt | Regular | 窗体默认 |
| `Heading14` | 微软雅黑 | 14pt | Bold | 大标题 |
| `Heading12` | 微软雅黑 | 12pt | Bold | 中标题 |
| `DgvHeader` | 微软雅黑 | 9pt | Bold | 表格列头 |
| `DgvCell` | 微软雅黑 | 9pt | Regular | 表格单元格 |

#### 尺寸常量

| 字段 | 值 | 说明 |
|------|-----|------|
| `TitleBarH` | 50 | 自定义标题栏高度 |
| `NavBarH` | 42 | 导航栏高度 |
| `TopBarH` | 55 | 主顶栏高度 |
| `DgvRowH` | 34 | 表格行高 |
| `BtnPrimaryH` | 42 | 主按钮高度 |

#### 复用组件工厂方法

| 方法 | 说明 |
|------|------|
| `CreateTitleBar(width, title, showClose)` | 创建深色自定义标题栏，支持拖拽移动和关闭按钮 |
| `CreatePrimaryButton(text, w, h)` | 创建金色主按钮，自带悬浮变色效果 |
| `CreateSecondaryButton(text, w, h)` | 创建灰色次要按钮 |
| `CreateDangerButton(text, w, h)` | 创建红色危险操作按钮 |
| `CreateCard(x, y, w, h)` | 创建白色卡片面板，带统一边框 |
| `PaintBorder(panel)` | 为 Panel 添加统一边框绘制 |
| `StyleDataGridView(dgv, compact)` | 应用标准表格样式（列头、单元格、选中行等） |

---

### 3.3 `DBHelper.cs` — 数据库访问层

**命名空间**：`FrmLogin`（历史命名，全局使用）

**连接字符串**：
```
Server=127.0.0.1;Port=3306;Database=c#;Uid=root;Pwd=asdf785709076@
```
- 连接本地 MySQL，数据库名为 `c#`

#### 核心 API

| 方法 | 签名 | 说明 |
|------|------|------|
| `GetDataTable` | `(string sql) → DataTable` | 执行 SELECT 查询，返回结果表 |
| `GetDataTable` | `(string sql, Dictionary params) → DataTable` | 参数化查询（防 SQL 注入） |
| `ExecuteNonQuery` | `(string sql) → int` | 执行 INSERT/UPDATE/DELETE，返回受影响行数 |
| `ExecuteNonQuery` | `(string sql, Dictionary params) → int` | 参数化增删改 |
| `ExecuteScalar` | `(string sql, Dictionary params) → object` | 执行标量查询（如 `LAST_INSERT_ID()`） |
| `ExpireTimedOutOrders` | `() → void` | **订单超时自动取消**（核心业务逻辑） |

#### `ExpireTimedOutOrders()` 详解

此方法在每次加载订单或进入选座页时自动调用，处理超过 30 分钟未支付的订单：

1. **查询**所有 `order_status=0` 且下单时间距现在 ≥ 30 分钟的订单
2. 对每个超时订单：
   - 将 `order_status` 改为 2（已取消）
   - **恢复场次余座**：`remaining_seats += seat_count`
   - **回退积分**：`points -= earnedPoints`（积分 = 总金额 / 10，最少 1）
   - **恢复优惠券**：将关联的 `user_coupons` 状态重置为可用

---

### 3.4 `Models.cs` — 数据模型

**命名空间**：`CinemaBooking`

#### 模型类一览

| 类名 | 主要字段 | 说明 |
|------|----------|------|
| `Movie` | Id, Title, Genre, Duration, PosterUrl, Description, Status, ReleaseDate | 电影 |
| `Cinema` | Id, Name, Address, City, Phone, BusinessHours, Facilities | 影院 |
| `CinemaHall` | Id, HallNumber, HallName, CinemaId, HallType, TotalSeats | 影厅 |
| `Screening` | Id, HallId, MovieId, ShowDate, StartTime, EndTime, BasePrice, Status, RemainingSeats, TotalSeats, MovieTitle, HallName, CinemaId, CinemaName, HallType | 场次（含关联信息） |
| `Seat` | Id, HallId, SeatCode, RowNum, ColNum, SeatType, SeatStatus, PriceMultiplier | 座位 |
| `OrderInfo` | Id, OrderNo, UserId, ScreeningId, TotalAmount, PayAmount, OrderStatus, OrderTime, MovieTitle, CinemaName, HallName, ShowDate, StartTime, SeatInfo | 订单（含显示信息） |
| `Coupon` | Id, Name, Type, Value, MinAmount, ExpireDays | 优惠券模板 |
| `UserCoupon` | Id, UserId, CouponId, Status, GetTime, CouponName, Type, Value, MinAmount, UseTime | 用户持有的优惠券 |
| `CurrentUser` | UserId, Username, Phone, Points, IsLoggedIn | **静态类**：当前登录用户全局状态 |

#### 关键设计点

- `Screening` 和 `OrderInfo` 的 `FromDataRow` 方法使用 `Columns.Contains()` 检查列是否存在，因为不同 SQL 查询返回的列集不同
- `CurrentUser` 是静态全局状态，登录后设置，整个应用共享
- `Seat.PriceMultiplier`：座位价格乘数，VIP 座位 > 1.0，普通座位 = 1.0

---

### 3.5 `MovieService.cs` — 电影自动上下架服务

**命名空间**：`CinemaBooking`

#### `AutoUpdateStatus() → (int published, int unpublished)`

根据当前日期自动更新电影状态：

| 条件 | 新状态 | 含义 |
|------|--------|------|
| `release_date > 今天` | 0 | 即将上映 |
| `release_date <= 今天 <= show_end_date` | 1 | 上映中 |
| `show_end_date < 今天` | 2 | 已下架 |

返回值：`(上线数量, 下架数量)` 元组

#### `CloseExpiredScreenings() → int`

将已下架电影（`movies.status=2`）的**未来场次**自动关闭（`screenings.status=0`），返回关闭的场次数。

---

### 3.6 `PosterGenerator.cs` — 电影海报生成器

**命名空间**：`CinemaBooking`

#### 工作原理

为每部电影生成 300×450 像素的精美海报占位图，保存为 JPG 文件。

#### 海报内容（从上到下）

1. **背景渐变**：从 `BgColor` 到略亮的色调
2. **光晕装饰**：两个半透明椭圆
3. **顶部装饰线**：AccentColor 色的横线
4. **电影图标**：Segoe MDL2 Assets 字体的图标
5. **主标题**：白色粗体 22pt
6. **副标题**：AccentColor 色 10pt
7. **类型标签**：AccentColor 色背景矩形 + 白色文字
8. **星级评分**：★★★★☆ 8.5
9. **底部分隔线** + "YUANBAO CINEMA" 品牌文字
10. **细边框**

#### 内置电影样式（`MovieStyles` 字典）

| ID | 电影名 | 类型 | 副标题 | 背景色 | 强调色 |
|----|--------|------|--------|--------|--------|
| 1 | 星际穿越2 | 科幻·冒险 | 时空回响 | 深蓝 | 天蓝 |
| 2 | 长安三万里 | 动画·历史 | 诗酒长安 | 棕色 | 金色 |
| 3 | 无间道 | 犯罪·悬疑 | 新秩序 | 深灰 | 红色 |
| 4 | 流浪地球3 | 科幻·灾难 | 归途 | 深蓝 | 蓝 |
| 5 | 封神演义 | 奇幻·动作 | 天命之战 | 深棕 | 金色 |
| 6 | 速度与激情12 | 动作·犯罪 | 终极狂飙 | 灰色 | 橙色 |
| 7 | 我不是药神2 | 剧情·家庭 | 希望之光 | 深绿 | 绿色 |
| 8 | 机器人总动员 | 动画·科幻 | 重生 | 蓝灰 | 浅蓝 |
| 9 | 唐人街探案4 | 喜剧·悬疑 | 伦敦迷案 | 紫色 | 粉色 |
| 10 | 孤注一掷2 | 犯罪·剧情 | 数字货币 | 暗红 | 红色 |

#### 使用方式

```csharp
string path = PosterGenerator.GetPosterPath(movieId);
// 自动检查文件是否存在，不存在则生成
// 保存到 Posters/movie_XX.jpg
```

---

## 4. 窗体详解

### 4.1 `FrmEntry.cs` — 入口选择页

**功能**：系统启动后的第一个界面，选择"顾客购票"或"后台管理"。

**UI 结构**：
- 无边框窗口（480×380），深色背景
- 大标题 "🎬 元宝电影院" + 英文副标题 "YUANBAO CINEMA"
- 两个大按钮：
  - **顾客购票**（金色主按钮）→ 打开 `FrmCustomerLogin`
  - **后台管理**（蓝灰色按钮）→ 打开 `FrmLogin`（管理员登录）
- 底部标语 "在线选座 · 优惠购票 · 积分好礼"
- 右上角 ✕ 关闭按钮
- 支持拖拽移动窗口

**交互逻辑**：
- 点击按钮后 `Hide()` 当前窗体，显示登录对话框
- 登录成功（`DialogResult.OK`）→ 打开对应主界面
- 登录取消 → `Show()` 恢复入口页
- 主界面关闭 → 整个应用退出

---

### 4.2 `FrmCustomerLogin.cs` — 顾客登录

**功能**：顾客用户登录界面。

**UI 结构**：
- 无边框窗口（420×430）
- 深色标题栏（90px 高），含 "元宝电影院" Logo 和 ✕ 关闭
- 白色卡片区域：
  - 🎬 图标
  - 账号输入框（PlaceholderText: "输入姓名"）
  - 密码输入框（PasswordChar: ●，PlaceholderText: "输入密码"）
  - 金色"登录"按钮
  - "还没有账户？注册新用户 →" 链接
- 底部提示文字

**登录逻辑**（`BtnLogin_Click`）：
1. 验证账号密码非空
2. 对单引号进行转义（`Replace("'", "''")`）防止 SQL 注入
3. 查询 `users` 表：`WHERE username=? AND password=? AND status=1`
4. 登录成功 → 设置 `CurrentUser` 全局状态 + 更新 `last_login_time`
5. 登录失败 → 提示"账号或密码错误"

**快捷键**：
- 账号框按 Enter → 跳到密码框
- 密码框按 Enter → 触发登录

---

### 4.3 `FrmRegister.cs` — 用户注册

**功能**：新用户注册，注册成功自动登录。

**UI 结构**：
- 无边框窗口（420×470）
- 自定义标题栏 "注册新用户"
- 白色卡片：
  - 姓名输入框
  - 手机号输入框
  - 密码输入框（6-20位）
  - 确认密码输入框
  - 金色"注册"按钮
- 底部 "注册即送新人优惠券 + 100积分"

**注册逻辑**（`BtnRegister_Click`）：
1. 验证：姓名非空、手机号非空、密码 ≥ 6位、两次密码一致
2. 检查手机号是否已注册（`users` 表查 `phone`）
3. INSERT 到 `users` 表，初始 `points=100`, `status=1`
4. 获取 `LAST_INSERT_ID()` 作为新用户 ID
5. 自动设置 `CurrentUser` 全局状态
6. **赠送 3 张优惠券**：从 `coupons` 表中选取 `status=1` 的前 3 张，插入到 `user_coupons`
7. 提示 "注册成功！赠送100积分 + 3张优惠券"
8. `DialogResult = OK`，自动完成登录

---

### 4.4 `FrmCustomerMain.cs` — 顾客主界面（核心页面）

**功能**：顾客购票的核心操作界面，包含 5 个导航页签。

**窗口尺寸**：1060×720

#### UI 布局

```
┌──────────────────────────────────────────────────────┐
│ 顶栏 (55px): 🎬 元宝电影院 | 👤 用户信息 | ⭐ 积分  │
├──────────────────────────────────────────────────────┤
│ 导航栏 (42px): 🎬正在热映 | 📅即将上映 | 🏢影院浏览 │
│               | 📋我的订单 | 🎫优惠券               │
├──────────────────────────────────────────────────────┤
│                                                      │
│              页面内容区 (623px)                       │
│                                                      │
└──────────────────────────────────────────────────────┘
```

#### 导航页签

| 页签 | 变量 | 说明 |
|------|------|------|
| 🎬 正在热映 | `pageMovies` | 电影海报 + 场次列表 + 选座按钮 |
| 📅 即将上映 | `pageUpcoming` | 即将上映电影展示（不可购票） |
| 🏢 影院浏览 | `pageCinemas` | 影院列表 → 该影院场次 → 选座 |
| 📋 我的订单 | 弹窗 `FrmMyOrders` | 以对话框形式打开 |
| 🎫 优惠券 | 弹窗 `FrmMyCoupons` | 以对话框形式打开 |

#### "正在热映"页面布局

```
┌────────────────────────────┬──────────────────┐
│  电影海报区域 (730×610)     │  场次面板 (300)   │
│  ┌────┐ ┌────┐ ┌────┐     │  电影详情         │
│  │海报│ │海报│ │海报│     │  📅 日期筛选      │
│  │卡片│ │卡片│ │卡片│     │  场次列表 (dgv)   │
│  └────┘ └────┘ └────┘     │  🎫 选座购票按钮  │
│  （FlowLayoutPanel 自动换行）│                   │
└────────────────────────────┴──────────────────┘
```

#### 电影海报卡片（`CreateMovieCard`）

- 尺寸 168×260
- 包含：海报图片（`PosterGenerator` 生成）、电影标题、类型+时长
- 点击选中效果：边框变为橙色（`CardSelectedBorder`），背景变为淡金色
- 悬浮效果：背景变为淡黄色

#### 场次加载逻辑（`LoadScreenings`）

SQL 查询条件：
- `movie_id` = 选中的电影
- `status = 1`（开放场次）
- `show_date >= 筛选日期`
- `CONCAT(show_date, ' ', start_time) > NOW()`（已过时间的场次不显示）
- 按 `show_date, start_time` 排序

#### 选座购票流程

1. 用户点击电影海报 → 加载场次列表
2. 用户选择场次 → "选座购票"按钮激活
3. 点击"选座购票" → 打开 `FrmSeatSelection(screeningId, movieTitle)`
4. 选座成功返回 → 刷新场次列表和积分

---

### 4.5 `FrmSeatSelection.cs` — 选座页面

**功能**：可视化选座界面，展示影厅座位图，支持多选。

**窗口尺寸**：880×660

#### UI 布局

```
┌──────────────────────────────────────────────────────┐
│ 顶栏: 元宝电影院 | 影院·影厅·时间信息               │
├───────────────────────────────┬──────────────────────┤
│  座位区域 (610×540)           │  信息面板 (225×490)  │
│  ┌──────────────────────┐    │  📋 选座信息         │
│  │  SCREEN  银  幕       │    │  ● 可选座位          │
│  ├──────────────────────┤    │  ● 已选座位          │
│  │  1  [A1][A2]  [A3]   │    │  ● 已售座位          │
│  │  2  [B1][B2]  [B3]   │    │  ● VIP座位           │
│  │  ...                  │    │  已选座位列表        │
│  └──────────────────────┘    │  ¥合计金额           │
│                               │  [确认选座]          │
│                               │  [返回]              │
├───────────────────────────────┴──────────────────────┤
│ 💡 提示：最多可选6个座位                              │
└──────────────────────────────────────────────────────┘
```

#### 座位加载逻辑（`LoadSeats`）

1. 调用 `DBHelper.ExpireTimedOutOrders()` 先清理超时订单
2. 查询 `seats` 表获取影厅所有座位（按 `row_num, col_num` 排序）
3. 查询已售座位：`order_items JOIN orders WHERE screening_id=? AND order_status IN (0,1)`
   - 待支付(0)和已支付(1)的订单座位都视为已售
4. 为每个座位创建按钮：
   - **已售**：灰色，不可点击
   - **VIP**：金橙色
   - **普通可选**：绿色
   - **已选**：蓝色
5. 中间走廊：每行座位在中间位置留 16px 间隙

#### 选座交互（`SeatBtn_Click`）

- 点击座位：切换选中/取消
- 最多选择 6 个座位
- 实时更新：已选座位列表、票数、合计金额
- 金额计算：`basePrice × priceMultiplier`（VIP 座位乘数 > 1）

#### 确认选座（`BtnConfirm_Click`）

- 计算每个选中座位的详细价格
- 打开 `FrmOrderConfirm` 确认订单
- 确认成功 → `DialogResult = OK`，关闭选座页

---

### 4.6 `FrmOrderConfirm.cs` — 订单确认页

**功能**：确认订单信息、选择优惠券、下单/支付。

**窗口尺寸**：480×620

#### UI 结构

```
┌──────────────────────────────┐
│ 标题栏: ✓ 订单确认           │
├──────────────────────────────┤
│ 订单详情卡片 (440×200):      │
│   电影: xxx                  │
│   影院: xxx                  │
│   影厅: xxx                  │
│   时间: xxx                  │
│   用户: xxx                  │
│   座位: A1(¥60.00)、A2(...)  │
├──────────────────────────────┤
│ 金额卡片 (440×100):         │
│   原价：¥xxx                 │
│   优惠：-¥xxx               │
│   实付：¥xxx （大号红色）    │
├──────────────────────────────┤
│ 🎫 选择优惠券 / [选券 >]    │
├──────────────────────────────┤
│ ⭐ 积分：xxx | 本单可得 +xxx │
├──────────────────────────────┤
│ [✓ 确认下单]  [返回修改]     │
├──────────────────────────────┤
│ 放映前可退款，30分钟内支付    │
└──────────────────────────────┘
```

#### 优惠券选择（`OpenCouponSelect`）

- 打开 `FrmCouponSelect` 对话框
- 选择优惠券后：
  - 计算折扣金额
  - 更新实付金额 = 原价 - 折扣
  - 按钮变为 "已选 ✓" 绿色

#### 下单逻辑（`CreateOrder`）

1. 生成订单号：`OD + yyyyMMddHHmmss + 随机2位数`
2. INSERT `orders` 表（`order_status=0` 待支付）
3. 获取 `LAST_INSERT_ID()` 作为订单 ID
4. 逐个 INSERT `order_items`（座位明细）
5. UPDATE `screenings.remaining_seats -= 座位数`
6. 如果使用了优惠券：UPDATE `user_coupons` 标记为已使用
7. 弹窗提示"订单创建成功"，询问是否立即支付
8. 如果立即支付 → 调用 `PayOrder()`

#### 支付逻辑（`PayOrder`）

1. UPDATE `orders` 设 `order_status=1`, `pay_time=NOW()`
2. 计算获得积分：`max(1, totalAmount / 10)`
3. UPDATE `users.points += 积分`
4. 更新 `CurrentUser.Points`
5. 提示支付成功 + 获得积分

---

### 4.7 `FrmCouponSelect.cs` — 优惠券选择

**功能**：在订单确认时选择使用哪张优惠券。

**窗口尺寸**：500×450

**属性**：
- `SelectedUserCouponId`：选中的用户优惠券 ID
- `DiscountAmount`：折扣金额
- `UseCoupon`：是否使用了优惠券

**优惠券类型**：
- `discount`：折扣券，折扣金额 = `totalAmount × (1 - value)`
- 其他：满减券，折扣金额 = `value`

**限制**：订单金额必须 ≥ `min_amount` 才能使用

---

### 4.8 `FrmMyOrders.cs` — 我的订单

**功能**：查看个人所有订单，支持取消、支付、退款操作。

**窗口尺寸**：880×600

#### 订单状态流转

```
待支付(0) ──支付──→ 已支付(1) ──退款──→ 已退款(3)
   │                    │
   ├──取消──→ 已取消(2)  │
   └──超时──→ 已取消(2)  └──放映后不可退──→ 无法退款
```

#### 操作按钮逻辑

| 按钮 | 可用条件 | 操作 |
|------|----------|------|
| 取消订单 | `order_status=0` | 标记已取消 + 恢复余座 + 回退积分 + 恢复优惠券 |
| 去支付 | `order_status=0` | 标记已支付 + 增加积分 |
| 申退 | `order_status=1` 且放映时间未到 | 标记已退款 + 恢复余座 + 回退积分 + 恢复优惠券 |

#### 积分计算规则

- 获得积分 = `max(1, totalAmount / 10)`（每 10 元得 1 积分，最少 1）
- 取消/退款时回退相同数量的积分

---

### 4.9 `FrmMyCoupons.cs` — 我的优惠券

**功能**：查看个人所有优惠券及状态统计。

**窗口尺寸**：560×520

**优惠券状态**：
- 0：可用（绿色）
- 1：已使用（灰色）
- 2：已过期（暗金色）

**显示信息**：优惠券名称、面值、最低消费、状态、领取时间、优惠说明

---

### 4.10 `FrmAdminMain.cs` — 管理后台主界面

**功能**：管理员操作界面，使用 TabControl 分三个页签。

**窗口尺寸**：1100×700

#### Tab 1：电影管理

| 按钮 | 功能 |
|------|------|
| 刷新 | 重新加载电影列表 |
| 自动上下架 | 调用 `MovieService.AutoUpdateStatus()` + `CloseExpiredScreenings()` |
| 添加电影 | 打开 `FrmAddMovie()` |
| 编辑电影 | 打开 `FrmAddMovie(movieRow)` 编辑模式 |
| 下架选中 | 设置 `status=2`，同时关闭该电影的未来场次 |
| 上架选中 | 设置 `status=1` |
| 删除电影 | 删除电影 + 关联场次（级联删除） |

#### Tab 2：场次管理

| 按钮 | 功能 |
|------|------|
| 刷新 | 重新加载场次列表 |
| 添加场次 | 打开 `FrmAddScreening()` |
| 编辑场次 | 打开 `FrmAddScreening(scrRow)` 编辑模式 |
| 删除场次 | 删除选中场次 |

#### Tab 3：订单管理

| 按钮 | 功能 |
|------|------|
| 刷新订单 | 先调用 `ExpireTimedOutOrders()`，再加载订单列表 |

---

### 4.11 `FrmAddMovie.cs` — 添加/编辑电影

**功能**：电影信息的添加和编辑表单。

**字段**：
- 电影名称（TextBox）
- 类型（TextBox，如"科幻,冒险"）
- 时长（NumericUpDown，1-600 分钟，默认 120）
- 剧情简介（多行 TextBox，最多 500 字）
- 上映日期（DateTimePicker）
- 下映日期（DateTimePicker）
- 初始状态（ComboBox：即将上映/上映中/已下架）

**保存逻辑**：
- 编辑模式：`UPDATE movies SET ... WHERE id=@id`
- 添加模式：`INSERT INTO movies ...`

---

### 4.12 `FrmAddScreening.cs` — 添加/编辑场次

**功能**：场次信息的添加和编辑表单。

**字段**：
- 选择电影（ComboBox，从 `movies` 表加载 `status IN (0,1)` 的电影）
- 选择影院/影厅（ComboBox，格式 "影院名 - 影厅名"）
- 放映日期（DateTimePicker）
- 开始时间（DateTimePicker，Time 格式，默认 19:00）
- 结束时间（DateTimePicker，Time 格式，默认 21:30）
- 票价（NumericUpDown，1-999，默认 60）
- 总座位数（NumericUpDown，1-999，默认 100）
- 状态（ComboBox：开放/关闭）

**辅助类**：`ComboItem`（Value + Text），用于 ComboBox 存储键值对

---

### 4.13 `FrmLogin.cs` — 管理员登录

**功能**：管理员（职工）登录，使用 `zg_info` 表验证。

**登录逻辑**：
- 查询 `zg_info WHERE zg_code=? AND zg_pwd=?`
- 使用参数化查询（防 SQL 注入）
- 登录成功 → `DialogResult = OK`

---

### 4.14 `FrmMain.cs` — 管理入口页

**功能**：管理员登录后的入口界面，提供两个按钮：
- 职工管理 → `FrmzgInfo`
- 管理后台 → `FrmAdminMain`

---

### 4.15 `FrmzgInfo.cs` — 职工信息管理

**功能**：职工信息的 CRUD 操作界面。

**操作**：
- 添加 → `frmAddZgInfo`（添加模式）
- 修改 → `frmAddZgInfo.SetEditMode()`（编辑模式，职工号不可改）
- 删除 → 确认后 DELETE

---

### 4.16 `frmAddZgInfo.cs` — 添加/编辑职工

**功能**：职工信息的添加和编辑表单。

**字段**：职工号、职工姓名、密码

**编辑模式**（`SetEditMode`）：
- 职工号设为只读
- 按钮文字改为"修改"
- UPDATE `zg_info SET zg_name=?, zg_pwd=? WHERE zg_code=?`

---

## 5. 数据库表结构推断

根据代码中的 SQL 语句，推断数据库表结构如下：

### 5.1 `movies` — 电影表

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INT PK | 电影 ID |
| title | VARCHAR | 电影名称 |
| genre | VARCHAR | 类型 |
| duration | INT | 时长（分钟） |
| poster_url | VARCHAR | 海报 URL |
| description | TEXT | 剧情简介 |
| status | INT | 0=即将上映, 1=上映中, 2=已下架 |
| release_date | DATE | 上映日期 |
| show_end_date | DATE | 下映日期 |

### 5.2 `cinemas` — 影院表

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INT PK | 影院 ID |
| name | VARCHAR | 影院名称 |
| address | VARCHAR | 地址 |
| city | VARCHAR | 城市 |
| phone | VARCHAR | 电话 |
| business_hours | VARCHAR | 营业时间 |
| facilities | VARCHAR | 设施 |
| status | INT | 状态 |

### 5.3 `cinema_halls` — 影厅表

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INT PK | 影厅 ID |
| hall_number | VARCHAR | 影厅编号 |
| hall_name | VARCHAR | 影厅名称 |
| cinema_id | INT FK | 所属影院 |
| hall_type | VARCHAR | 厅类型（如 IMAX、杜比） |
| total_seats | INT | 总座位数 |

### 5.4 `screenings` — 场次表

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INT PK | 场次 ID |
| movie_id | INT FK | 电影 ID |
| hall_id | INT FK | 影厅 ID |
| show_date | DATE | 放映日期 |
| start_time | TIME | 开始时间 |
| end_time | TIME | 结束时间 |
| base_price | DECIMAL | 基础票价 |
| total_seats | INT | 总座位数 |
| remaining_seats | INT | 剩余座位数 |
| status | INT | 0=关闭, 1=开放 |

### 5.5 `seats` — 座位表

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INT PK | 座位 ID |
| hall_id | INT FK | 所属影厅 |
| seat_code | VARCHAR | 座位编号（如 A1, B3） |
| row_num | VARCHAR | 行号 |
| col_num | INT | 列号 |
| seat_type | VARCHAR | 座位类型（普通/VIP） |
| seat_status | INT | 座位状态 |
| price_multiplier | DECIMAL | 价格乘数（VIP > 1.0） |

### 5.6 `users` — 用户表

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INT PK | 用户 ID |
| username | VARCHAR | 用户名 |
| phone | VARCHAR | 手机号 |
| password | VARCHAR | 密码 |
| avatar_url | VARCHAR | 头像 URL |
| status | INT | 状态（1=正常） |
| points | INT | 积分 |
| register_time | DATETIME | 注册时间 |
| last_login_time | DATETIME | 最后登录时间 |
| created_at | DATETIME | 创建时间 |
| updated_at | DATETIME | 更新时间 |

### 5.7 `orders` — 订单表

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INT PK | 订单 ID |
| order_no | VARCHAR | 订单号（OD+时间+随机数） |
| user_id | INT FK | 用户 ID |
| screening_id | INT FK | 场次 ID |
| total_amount | DECIMAL | 原价总额 |
| pay_amount | DECIMAL | 实付金额 |
| discount_amount | DECIMAL | 折扣金额 |
| order_status | INT | 0=待支付, 1=已支付, 2=已取消, 3=已退款 |
| pay_method | VARCHAR | 支付方式 |
| order_time | DATETIME | 下单时间 |
| pay_time | DATETIME | 支付时间 |
| created_at | DATETIME | 创建时间 |
| updated_at | DATETIME | 更新时间 |

### 5.8 `order_items` — 订单明细表

| 字段 | 类型 | 说明 |
|------|------|------|
| order_id | INT FK | 订单 ID |
| seat_id | INT FK | 座位 ID |
| seat_price | DECIMAL | 座位价格 |
| seat_code | VARCHAR | 座位编号 |
| created_at | DATETIME | 创建时间 |

### 5.9 `coupons` — 优惠券模板表

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INT PK | 优惠券 ID |
| name | VARCHAR | 名称 |
| type | VARCHAR | 类型（discount=折扣, 其他=满减） |
| value | DECIMAL | 值（折扣券为比例如0.8，满减券为金额） |
| min_amount | DECIMAL | 最低消费金额 |
| expire_days | INT | 有效天数 |
| status | INT | 状态（1=启用） |

### 5.10 `user_coupons` — 用户优惠券表

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INT PK | 记录 ID |
| user_id | INT FK | 用户 ID |
| coupon_id | INT FK | 优惠券模板 ID |
| status | INT | 0=可用, 1=已使用, 2=已过期 |
| get_time | DATETIME | 领取时间 |
| use_time | DATETIME | 使用时间 |
| order_id | INT FK | 关联订单 ID |

### 5.11 `zg_info` — 职工信息表

| 字段 | 类型 | 说明 |
|------|------|------|
| zg_code | VARCHAR PK | 职工号 |
| zg_name | VARCHAR | 职工姓名 |
| zg_pwd | VARCHAR | 密码 |
| zg_status | INT | 状态 |

---

## 6. 核心业务流程

### 6.1 完整购票流程

```
1. FrmEntry → 选择"顾客购票"
2. FrmCustomerLogin → 输入账号密码登录
   └─ 新用户 → FrmRegister → 注册并自动登录
3. FrmCustomerMain → 浏览电影海报，点击选中
4. 查看场次列表 → 选择日期筛选 → 选中一个场次
5. 点击"选座购票" → FrmSeatSelection
6. 在座位图上选择座位（最多6个）
7. 点击"确认选座" → FrmOrderConfirm
8. 查看订单详情 → 可选择优惠券（FrmCouponSelect）
9. 点击"确认下单" → 创建订单（待支付）
10. 选择"立即支付" → 订单变为已支付 + 获得积分
    或 不支付 → 30分钟内可在"我的订单"中支付
11. 超时未支付 → 自动取消（ExpireTimedOutOrders）
```

### 6.2 订单状态机

```
                    ┌──────────┐
                    │  待支付   │ (order_status=0)
                    │  (初始)   │
                    └────┬─────┘
                         │
            ┌────────────┼────────────┐
            │ 支付       │ 取消       │ 超时(30min)
            ▼            ▼            ▼
     ┌──────────┐  ┌──────────┐  ┌──────────┐
     │  已支付   │  │  已取消   │  │  已取消   │
     │ (status=1)│  │(status=2)│  │(status=2)│
     └────┬─────┘  └──────────┘  └──────────┘
          │
          │ 退款（放映前）
          ▼
     ┌──────────┐
     │  已退款   │
     │(status=3)│
     └──────────┘
```

### 6.3 积分规则

- **获得**：支付成功时，积分 = `max(1, totalAmount / 10)`（每消费 10 元得 1 积分）
- **回退**：取消订单或退款时，扣除相同数量的积分（不低于 0）
- **注册赠送**：新用户注册送 100 积分

### 6.4 优惠券规则

- **类型**：折扣券（`type=discount`，如打 8 折）或满减券（如立减 20 元）
- **门槛**：订单金额须 ≥ `min_amount` 才能使用
- **注册赠送**：新用户注册时从可用优惠券中自动领取 3 张
- **使用**：下单时选择优惠券，折扣金额从原价中扣除
- **恢复**：取消订单或退款时，优惠券状态恢复为可用

---

## 7. 设计特点与注意事项

### 7.1 UI 设计特点

- **无边框窗口**：所有窗体使用 `FormBorderStyle.None`，通过自定义标题栏实现拖拽和关闭
- **统一主题**：所有颜色、字体、尺寸通过 `Theme.cs` 集中管理，保证视觉一致性
- **卡片式布局**：登录、注册、订单确认等页面使用白色卡片 + 浅灰背景
- **深色顶栏**：`DarkNavy` 色顶栏 + 金色 Logo，营造品牌感
- **交互反馈**：按钮悬浮变色、卡片选中高亮、座位点击切换

### 7.2 安全注意事项

- **SQL 注入**：部分查询使用参数化（`Dictionary<string, object>`），但仍有部分使用字符串拼接（如 `"WHERE id=" + id`），对于数字 ID 影响较小，但用户输入处已做单引号转义
- **密码存储**：明文存储（生产环境应使用哈希）
- **连接字符串**：硬编码在代码中（生产环境应使用配置文件）

### 7.3 业务逻辑注意

- **超时订单**：每次加载订单或进入选座页都会调用 `ExpireTimedOutOrders()`，确保超时订单及时取消
- **余座一致性**：下单时减少余座，取消/退款时恢复余座，使用 `remaining_seats >= count` 条件防止超卖
- **场次过滤**：只显示 `status=1` 且时间未过的场次，避免用户选到无效场次
- **退款限制**：只允许在放映时间之前退款，放映开始后不可退
