好的，这里是一份完整的 **Buff 系统开发指南（ScriptableObject 配置版）** Markdown 文件，你可以直接复制到项目文档或仓库中使用：

```markdown
# Buff 系统开发指南（ScriptableObject 配置版）

## 🎯 设计目标
- **低侵入性**：目标类只需实现接口或挂载组件即可接入 Buff 系统。
- **高性能**：避免全局轮询，采用事件驱动和范围更新机制。
- **数据驱动**：Buff 定义通过 ScriptableObject 配置，支持灵活扩展。
- **可扩展性**：支持全局光环、局部光环、条件 Buff 等多种效果。
- **可调试性**：提供 Buff 状态可视化和日志追踪，方便定位数值异常。

---

## 🏗️ 架构概览
- **IBuffTarget**：目标类接口，暴露 BuffManager。
- **BuffManager**：管理 Buff 列表，统一入口。
- **Buff**：Buff 实例，包含数据和生命周期。
- **BuffDataSO**：Buff 配置 ScriptableObject，支持在 Unity 编辑器中配置。
- **Aura**：光环组件，负责范围检测和 Buff 应用。

---

## ⚙️ 核心接口与类

### IBuffTarget
```csharp
public interface IBuffTarget {
    BuffManager BuffManager { get; }
}
```

### BuffDataSO
```csharp
using UnityEngine;

public enum ModifierType { Additive, Multiplicative, Override }
public enum StatType { Attack, Defense, Speed, Cost }

[CreateAssetMenu(fileName = "BuffData", menuName = "Game/BuffData")]
public class BuffDataSO : ScriptableObject {
    public string Id;
    public float Duration;
    public StatType TargetStat;
    public float ModifierValue;
    public ModifierType ModifierType;
    public string ConditionExpression; // 可选：条件表达式字符串
}
```

### Buff
```csharp
public class Buff {
    public BuffDataSO Data { get; }
    private float remainingTime;

    public Buff(BuffDataSO data) {
        Data = data;
        remainingTime = data.Duration;
    }

    public void Update(float deltaTime) => remainingTime -= deltaTime;
    public bool IsExpired => remainingTime <= 0;

    public float Modify(float baseValue, object context) {
        // 可扩展：解析 ConditionExpression
        return Data.ModifierType switch {
            ModifierType.Additive => baseValue + Data.ModifierValue,
            ModifierType.Multiplicative => baseValue * Data.ModifierValue,
            ModifierType.Override => Data.ModifierValue,
            _ => baseValue
        };
    }
}
```

### BuffManager
```csharp
public class BuffManager {
    private Dictionary<StatType, List<Buff>> buffs = new();

    public void AddBuff(Buff buff) {
        if (!buffs.ContainsKey(buff.Data.TargetStat))
            buffs[buff.Data.TargetStat] = new List<Buff>();
        buffs[buff.Data.TargetStat].Add(buff);
    }

    public void Update(float deltaTime) {
        foreach (var list in buffs.Values) {
            foreach (var buff in list) buff.Update(deltaTime);
            list.RemoveAll(b => b.IsExpired);
        }
    }

    public float GetFinalStat(StatType type, float baseValue, object context) {
        if (!buffs.ContainsKey(type)) return baseValue;
        float value = baseValue;
        foreach (var buff in buffs[type]) value = buff.Modify(value, context);
        return value;
    }
}
```

### Aura 示例
```csharp
using UnityEngine;

public class Aura : MonoBehaviour {
    public BuffDataSO buffData;

    private void OnTriggerEnter(Collider other) {
        var unit = other.GetComponent<IBuffTarget>();
        unit?.BuffManager.AddBuff(new Buff(buffData));
    }

    private void OnTriggerExit(Collider other) {
        var unit = other.GetComponent<IBuffTarget>();
        // 移除逻辑可通过 Buff Id 匹配
    }
}
```

---

## 📦 配置示例（ScriptableObject）
在 Unity 编辑器中创建 Buff 配置文件：

- **SpellCostReduction.asset**
  - Id: `SpellCostReduction`
  - Duration: `9999`
  - TargetStat: `Cost`
  - ModifierValue: `-1`
  - ModifierType: `Additive`

- **DoubleBattlecry.asset**
  - Id: `DoubleBattlecry`
  - Duration: `9999`
  - TargetStat: `Attack`
  - ModifierValue: `2`
  - ModifierType: `Multiplicative`

---

## 🧪 调试与测试
- **日志输出**：BuffManager 提供 `GetActiveBuffs()` 方法，输出当前 Buff 列表。
- **可视化工具**：在开发模式下显示 Buff 来源和数值变化。
- **单元测试**：为每种 Buff 编写测试用例，验证数值是否正确叠加。

---

## ✅ 最佳实践
- 使用 **事件驱动** 更新 Buff，避免每帧全局重算。
- 将 Buff 定义放在 **ScriptableObject 配置文件**中，保证灵活配置。
- 提供 **统一接口**，目标类只需实现 `IBuffTarget`。
- 为光环效果使用 **范围检测**，避免全局扫描。
- 在调试模式下启用 **Buff 可视化**，方便开发和测试。
```

