using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using MemoryPack;

public class TestingMP : MonoBehaviour
{
    [MenuItem("QuickTest/Test1")]
    private static void Test1()
    {
        // 在这里写你想要在非Play模式下执行的逻辑
        Dictionary<string, IMyValue> dict = new Dictionary<string, IMyValue>();
        byte[] serializedData = MemoryPackSerializer.Serialize(dict);
        Debug.Log(Convert.ToBase64String(serializedData));
        var deserializedDict = MemoryPackSerializer.Deserialize<Dictionary<string, IMyValue>>(serializedData);
        foreach (var pair in deserializedDict)
        {
            Debug.Log($"Key: {pair.Key}, Value Type: {pair.Value.GetType().Name}");
        }

        Dictionary<string, PackUnit> units = new Dictionary<string, PackUnit>();
    }
}

[MemoryPackable]
public partial class PackUnit
{
    [MemoryPackOrder(0)] public string name;
    // [MemoryPackOrder(1)] public object value;
    [MemoryPackOrder(2)] public int tag;
}


// 2. 为每个可能的类型创建一个实现类，并标记对应的Union索引
[MemoryPackable]
[MemoryPackUnion(0, typeof(IntValue))]
[MemoryPackUnion(1, typeof(StringValue))]
[MemoryPackUnion(2, typeof(BoolValue))]
public partial interface IMyValue
{
}

[MemoryPackable]
public partial class IntValue : IMyValue
{
    public int Value { get; set; }
}

[MemoryPackable]
public partial class StringValue : IMyValue
{
    public string Value { get; set; }
}

[MemoryPackable]
public partial class BoolValue : IMyValue
{
    public bool Value { get; set; }
}