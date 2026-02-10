# Buff → Payoff FPS 节奏验证原型（Unity）

## 引擎版本
- **Unity 6000.3.7f1**
- 使用 Built-in Render Pipeline（不依赖 URP/HDRP）

## 这个 Demo 要验证什么
这个极小型原型用于验证以下设计假设：

> 在不强制切换、不分阶段锁定的前提下，玩家是否会自然形成“先 Buff Gun 叠层，再切 Payoff Gun 收割”的节奏？

## 场景说明
- 主场景：`Assets/Scenes/Demo_Arena.unity`
- 运行后由 `DemoBootstrap` 自动生成：
  - 平地地板
  - 四周围墙
  - 少量掩体方块
  - 5 个敌人

## 操作说明
- **WASD**：移动
- **鼠标**：视角
- **鼠标左键**：开火
- **1**：切到 Buff Gun（默认 1 号位）
- **2**：切到 Payoff Gun（默认 2 号位）
- **鼠标滚轮**：切枪
- **R**：重开当前场景
- **ESC**：解锁/锁定鼠标（在构建版本里，解锁时会退出）

## 武器设计（可快速调参）
所有核心参数都暴露在 Inspector / ScriptableObject（`WeaponConfigSO`）上：
- `baseDamage`
- `fireRate`
- `debuffPerHit`
- `stackCap`
- `stackDecayInterval`
- `payoffBonusPerStack`
- `consumeStacksOnPayoff`

若未绑定 ScriptableObject，会使用默认参数：
- **Buff Gun (1)**：4 伤害、10 发/秒、每次命中 +1 层、上限 10 层、每 1.5 秒衰减 1 层
- **Payoff Gun (2)**：35 伤害、1.2 发/秒、每层额外 +10 伤害、命中后消耗全部层数

## Debuff 与 Payoff 反馈
- Debuff 可视化：
  - 敌人头顶显示 `Vuln X`
  - 敌人颜色随层数加深
- Payoff 命中反馈：
  - 红色 hit marker
  - 短暂红色全屏闪烁

## 采集指标（用于行为验证）
每局会记录：
- 两把枪各自开火次数
- 两把枪各自击杀数
- 每个敌人的 TTK（生成到死亡耗时）
- 切枪次数
- 切枪后短时间窗口内的击杀次数

当所有敌人死亡后：
- 屏幕显示 `Test Complete` + 指标摘要
- 同时写入 JSON 到：
  - `Application.persistentDataPath/buff_payoff_metrics_YYYYMMDD_HHMMSS.json`

## 目录结构
- `Assets/Scripts/`
- `Assets/ScriptableObjects/`
- `Assets/Prefabs/`
- `Assets/Scenes/`

## 快速调参流程（不改代码）
1. 在 Unity 中创建两个配置：`Create > Demo > Weapon Config`
2. 命名示例：`BuffGun_Config`、`PayoffGun_Config`
3. 运行场景后选中 `DemoBootstrap`（或在场景里预放置一个同名对象）
4. 绑定：
   - `buffGunConfig`
   - `payoffGunConfig`
5. 直接在 Inspector 调整参数并重跑

## 备注
- 原型刻意保持极小规模，优先用于快速验证行为趋势。
- 不包含背包、掉落、词条、程序化生成、附件系统等复杂功能。
