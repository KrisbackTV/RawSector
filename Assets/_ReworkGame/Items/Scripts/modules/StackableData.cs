
using System;
using UnityEngine;

[Serializable]
public class StackableData : ItemModule
{
    [Min(1)] public int maxStack = 30;
}
