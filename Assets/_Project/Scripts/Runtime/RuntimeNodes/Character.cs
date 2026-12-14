using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = FILE_NAME, menuName = Endpoints.FILE_PATH + FILE_NAME)]
[Serializable]
public abstract class Character : ScriptableObject
{
    public const string FILE_NAME = "Character";

    public List<ExpressionWrapper> expresssionsData = new();

    public abstract PoseId DefaultPose { get; }
    public abstract ExpressionId DefaultExpression { get; }

    public virtual void SetExpression(ExpressionId id)
    {
        foreach (var item in expresssionsData)
        {
            if (item.Id == id)
            {
                //do something
            }
        }
    }
}