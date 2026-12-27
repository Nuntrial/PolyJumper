using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GhostFrameData
{
    public float time;
    public Vector3 position;
    public bool faceRight;
}

[Serializable]
public class GhostRunData
{
    public string playerName;
    public float clearTime;
    public float height;
    public List<GhostFrameData> frames = new List<GhostFrameData>();
}