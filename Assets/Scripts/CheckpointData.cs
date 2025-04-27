using System.Collections.Generic;
using UnityEngine;

public class CheckpointData
{
    public static Vector3 _currentCheckpoint;
    public static int _numOfCheckpointsCaptured = 3;
    public static int _numOfCheckpoints;
    public static bool _hasInstantiate = false;
    public static List<Vector3> _checkpoints = new List<Vector3>();
}
