using UnityEngine;
using Unity.Scripting.LifecycleManagement;

public partial class AreaManager : MonoBehaviour
{
    [AutoStaticsCleanup]
    public static AreaManager Instance { get; private set; }

    //[SerializeField] private bool isTriggered = false; // One Time Activation
}
