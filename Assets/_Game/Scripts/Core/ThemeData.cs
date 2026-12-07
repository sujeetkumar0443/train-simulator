using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Level Theme")]
public class ThemeData : ScriptableObject
{
    [Serializable] public struct Pair { public Material from; public Material to; }
    public List<Pair> pairs = new List<Pair>();
}
