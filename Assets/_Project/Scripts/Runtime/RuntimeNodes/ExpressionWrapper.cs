using System;
using UnityEngine;

[Serializable]
public class ExpressionWrapper
{
    [field: SerializeField] public Sprite Sprite { get; private set; }
    [field: SerializeField] public ExpressionId Id { get; private set; }
}
