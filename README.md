# Last War Alliance Planner · 同盟作战室

## 同盟作战室 · 离线排班与地图

右上角可切换 **中文 / Tiếng Việt / English**。浏览器会记住语言。地图、出勤和复制的名单会随语言切换，成员昵称、UID 和排班不会改变。旧版升级请先在原路径打开 LW_R4.html 并导出 JSON，再在 AlliancePlanner.html 中选择「恢复」。浏览器可能按文件路径隔离数据。

**Tiếng Việt** — Mở AlliancePlanner.html trong Edge hoặc Chrome, chọn Tiếng Việt ở góc trên bên phải rồi nhấn **Nhập Excel**. Tên người chơi được giữ nguyên.

**English** — Open AlliancePlanner.html in Edge or Chrome, select English at the top right and click **Import Excel**. Player names stay unchanged.

下载仓库 ZIP 并解压，用新版 Edge 或 Chrome 打开 [AlliancePlanner.html](./AlliancePlanner.html)。无需服务器或联网。先点「试用 100 人」可在独立示例中演练，退出示例会回到正式数据。

1. 运行下方导出工具，点击页面右上角「导入 Excel」，选择 exports 下生成的原始 .xlsx。按文本保留 UID，同一 UID 取最高 THP。不要用 Excel 把 UID 转成数字。未缓存的 THP 显示为「未缓存」，排序按 0 处理。
2. 在「报名名单」为沙漠和峡谷分别选 A、B、均可或未报名。新成员默认未报名。可按昵称或 UID 批量粘贴，每行一人。勾选核心成员后到「联合排班」选择规则，点击「一键排班」。
3. 检查四队席位与覆盖人数。每队最多 20 正选和 10 候补，按顺序排列，可用箭头调整，同一战场不重复入队。重新排班会重置本轮出勤及地图，请先备份。
4. 在「地图部署」切换队伍，选择阵营和阶段，点「应用推荐」生成该阶段分配，或先选据点再点击成员，也可以拖放。再点已选成员可撤回。每人每场一个目标，候补也可提前安排。复制部署时会附上 THP，M 表示百万。切换阶段只改变预览和当前显示的部署，不会自动覆盖其他方案。
5. 两场结束后逐队核对「出勤记录」。默认正常出战，候补未上场要改为「到场未上」。无故缺席跳过下次本可入选的一场，未报名不消耗停赛。结算后保留最近四轮历史、核心标记和待执行停赛，清空本轮报名与部署。

### 本轮报名与历史缺席核对

1. 在游戏内分别打开沙漠、峡谷的报名或编队页，等名单加载后再打开同盟成员页。运行 AllianceRosterExporter.exe。导出的 Excel 增加沙漠报名、峡谷报名、沙漠编队、峡谷编队四列。
2. 在原位置打开 AlliancePlanner.html。如果更换浏览器或文件路径，请先恢复之前的 JSON 备份，再导入新 Excel。导入会清空未结算的排班、部署和出勤，请先备份。已结算历史和同 UID 的核心、停赛标记保留。
3. 在「报名名单」选择「报名且曾缺席」。按 UID 对照最近四轮已结算的出勤，红色行表示本轮报名且曾无故缺席，显示次数、轮次和队伍。到场未上、提前请假均不计入。提醒不会产生新的停赛，也不会附在公开复制的名单中。
4. 若以前没有使用出勤结算，可以点「补录历史缺席」，选择距今第几轮、对应场次，逐行粘贴 UID 或唯一昵称。重复录入同一人同场只计一次。选「撤销补录」可移除补录项，不能改写已结算记录。补录只用于提醒。
5. 「沿用游戏编队」按缓存中的正选和候补载入，不重新选拔或应用停赛。同一档内按名单 THP 排序。缺少编队的场次留空，不能用来推断缺席。要按报名重新选拔时才用「一键排班」。已结束的场次仍可能保留报名时段，重新排班会把这些人纳入模拟，请勿将模拟名单当作实际出勤。

**读数说明**　A、B、AB 表示选择的时段，- 表示未记录选择，? 表示缓存不足、冲突或无法识别。编队 A1、B1 为推定正选，A2、B2 为推定候补。橙色 ≠ 提醒检查报名与编队差异，不代表违规。未知项和旧 Excel 不覆盖已有手动报名；首次导入未知项需要人工确认。时段按当前客户端观察到的沙漠 1/3、峡谷 1/2 解析，活动时间和版本变化后请与游戏核对。缓存不提供可靠的历史出勤，无法从报名或编队缺失倒推出无故缺席。

**English** — Open both event sign-up pages and the alliance roster before exporting. Restore your earlier JSON first, then import Excel. Returning no-shows are highlighted by UID over four rounds. Excused absences and unused reserves do not count. Orange marks a lineup mismatch only.

**Tiếng Việt** — Mở trang đăng ký của cả hai sự kiện và danh sách liên minh trước khi xuất. Khôi phục JSON cũ rồi nhập Excel. Người đã đăng ký và từng vắng không phép trong 4 vòng được tô đỏ theo UID. Không tính người xin phép hoặc dự bị có mặt chưa ra trận. Màu cam chỉ báo khác đội.

### 轮换规则

固定时间优先，选「均可」的人按两队人数、总 THP 分配。沙漠先排，峡谷轮换席优先给没有入选沙漠的人，再考虑上轮到场未上、报名落选、未出战、近四轮实际出战次数少和 THP 较高的成员。

| 模式 | 正选 | 候补 | 100 人示例的首轮覆盖人数 |
| --- | --- | --- | --- |
| 前 20 优先正选 | 每队按 THP 取前 20 | 其余报名者错峰轮换 | 80 |
| 10 核心优先 + 10 轮换 | 每队优先 10 名核心，不足按 THP 补齐，再轮换 10 人 | 继续轮换 | 100 |

示例假设 100 人两场均可，其中前 20 人标为核心。覆盖人数包含候补，实际覆盖取决于报名时间和停赛情况。

### 分阶段部署和峡谷双阵营

- **沙漠风暴**按 0–10、10–20 和 20–30 分钟拆分。开局优先两座炼油厂，中段争核井和增益点，末段根据比分调整。
- **峡谷风暴**按开局、第一批和最后一批解锁拆分。守方 Rulebringers 以能源塔和数据中心为基础，攻方 Dawnbreakers 可按友盟约定选择左路或右路。左右路是战术分工，与报名 A/B 队无关。展开「查看全阶段攻略」可对照双方打法。
- 数字表示推荐的正选人数 + 候补人数。每个阶段以 20 名正选为基准，人数变化时按各据点权重分配整数席位。正选和候补各自按 THP 从高到低排队，先给各目标分配领队，再依次补人。候补作为接替力量，不计作同时在场的正选。出勤标为到场未上、缺席、请假的成员不参与自动推荐。
- 推荐是可调整的战术预案。点击「应用推荐」只替换当前方案，手动调动后可复制当前阶段的部署。切换阶段或阵营时可分别保存；调整出勤后需重新应用。旧备份中的部署保留在开局页，峡谷默认放在守方。重新排班或结算会清空本轮方案。

**English** — Choose a phase and, in Canyon Storm, your faction and lane. Suggested counts show starters + reserves. Apply the recommendation to the active plan only. Expand the guide for both sides.

**Tiếng Việt** — Chọn giai đoạn và phe ở Bão Hẻm Núi. Số đề xuất gồm đội chính + dự bị. Chỉ áp dụng cho phương án hiện tại. Mở hướng dẫn để xem chiến thuật của cả hai phe.

### 地图与数据

据点位置及解锁阶段参考 Alliance Ops 的 [沙漠风暴常规地图](https://alliance-ops.com/zh/desert-storm) 和 [峡谷风暴地图](https://alliance-ops.com/zh/canyon-storm#building-virus_lab)。页面用内嵌 SVG 和按钮绘制示意图，虚线不代表实际行军路线。作战安排只供线下协调。

浏览器会在本地保存数据。移动 HTML、切换浏览器、清理缓存或使用隐私窗口可能无法恢复。请定期点「备份」导出 JSON，其他 R4 可通过「恢复」导入，恢复会覆盖正式数据。更新 Excel 会按 UID 保留现有成员的报名和设置，重置本轮排班与部署。换盟前请先备份。Excel 和 JSON 含玩家信息，请勿上传到公共仓库。

## 第一次使用导出工具

1. 在 64 位 Windows 上将 ZIP 完整解压到有写入权限的文件夹。无需 UID.txt，单独复制 EXE 也可使用。需要 .NET Framework 4.5 或更高版本，无需安装 Excel、Python 或 Node.js。
2. 登录要统计的游戏角色。换人或换同盟时无需改配置，建议重启客户端后再登录，避免上个角色的缓存残留。
3. 只启动一个 Last War PC 客户端，进入「同盟 → 成员」。等名单加载完毕，保持页面打开。
4. 双击 AllianceRosterExporter.exe。可以先开工具再开游戏。登录后依次打开沙漠和峡谷报名页，再停在同盟成员页。导出后轮询立即停止，按回车关闭结果窗口。
5. 打开同目录下 exports 文件夹，查看按本机时间命名的 THP_年月日_时分秒_毫秒.xlsx。每次运行生成新文件。请先核对游戏显示的总人数及自己的昵称。

## 读数来源与规则

程序只读访问本机 LastWar 进程，通过本机角色状态字段识别 UID 和同盟 ID。如果未找到完整成员集合，只有两场活动的 UID 集合一致、能逐一匹配成员记录且多数有同盟归属佐证，才会采用交叉匹配。筛选包含本角色的名单，利用可用的成员同盟资料排除明显冲突的集合，再选择人数最多的候选并按 UID 去重。请核对窗口显示的角色和同盟。人数不固定。程序不截图、不修改游戏内存、不注入代码、不联网，也不保存内存转储。

- UID 以文本写入，保留完整数字。昵称、职级和名单总战力来自成员记录。
- 按 UID 关联客户端已加载的 heroPower。所有正整数读数一律取最高值，按 THP 降序排列。其他不同读数在 G 列。
- THP 是本次能读到的缓存最高值，可能来自不同时间或活动。它不保证是实时战力，也不代表历史最高纪录。名单总战力与 THP 可能来自不同快照。
- 未匹配的成员保留在表内，THP 留空并标注“未缓存”。不会用总战力代填。

## 常见问题

- 未找到名单或人数不符时，确认当前角色正确，退出成员页再重新打开，等待下一轮自动检查。切换过角色或联盟时，先重启客户端，避免旧缓存干扰。
- 缺少 THP 时，可先查看游戏中显示英雄战力的成员详情或活动名单，再回到同盟成员页重跑。游戏未加载的数据无法导出。
- 读取失败时，请检查是否只运行了一个 LastWar.exe，以及游戏是否允许读取。请勿关闭安全防护或绕过客户端限制。使用前请确认游戏规则允许。
- 文件写入失败时，将 EXE 放入可写目录。游戏更新可能改变内存结构，导致读取失败或结果不准。
- Excel 含成员 ID 和战力，分享前请核对范围。程序不会自动上传文件。

### 等待与自动导出

启动后立即检查，默认每 10 秒检查一次，最长等待 15 分钟。游戏未启动、角色尚未加载、名单或活动数据不全时会继续等待。每轮重新检查进程和缓存，不拼接不同轮次的数据。单次扫描若跨过下个检查时刻，会跳过该时刻，不会并行扫描。到达时限后不再开始新检查，已经开始的扫描会执行完。

完整条件为本次识别到的同盟名单内 UID 唯一，每人有正数 THP，且沙漠和峡谷的报名、编队都没有未知标记（?）。未报名、无编队记录（-）属于有效状态，不要求每支队都满员。完整仅指本次缓存字段齐全，请与游戏核对人数和场次。满足条件后只生成一份 Excel。超时不写入残缺表格。按 Ctrl+C 可中止。

- 默认双击即可。窗口显示缺项人数，成功后不再访问游戏。
- 每 15 秒一次，不限时等待：` .\AllianceRosterExporter.exe --interval 15 --timeout 0 `
- 最长等 30 分钟，结束后自动关闭：` .\AllianceRosterExporter.exe --timeout 1800 --no-pause `
- 活动未开放或只需当前名单时，使用单次模式：` .\AllianceRosterExporter.exe --once `。已识别名单时允许输出部分字段未知的表格。

参数单位均为秒。--interval 支持 5 至 3600，--timeout 为非负整数。--no-pause 只控制窗口关闭，不改变轮询条件。

## 命令行与源码

在解压目录打开 PowerShell 后运行

    .\AllianceRosterExporter.exe --no-pause

退出码 0 表示数据齐全且已导出，1 表示运行失败，2 表示单次模式已导出部分数据，3 表示超时未导出。即使返回 0，也请对照游戏人数核实是否完整。

附带 AllianceRosterExporter.cs 源码。需要自行编译时，在装有 .NET Framework 4.x C# 编译器的电脑上，从解压目录运行以下 PowerShell 命令。普通使用无需编译。

    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /platform:x64 /optimize+ /r:System.IO.Compression.dll /out:AllianceRosterExporter-local.exe AllianceRosterExporter.cs

旧版在 2026-12-17 的 PC 客户端上验证，读取 98 个不同 UID，98 人均匹配到 THP。此结果仅对应当次缓存。

## 使用范围

程序未绑定账号、战区或同盟。已在一个账号、一个同盟验证，其他客户端版本和不同账号尚未实测。无法唯一识别角色时停止导出。只支持单开，需识别到至少两名成员。同盟简称或名称未缓存时请自行核对角色和名单。程序未作数字签名，可查看源码自行编译。分享时只发送原始压缩包，不要附带 exports 文件夹。
