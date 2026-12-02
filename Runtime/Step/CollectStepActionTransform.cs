using LazyCoder.Inspector;
using UnityEngine;

namespace LazyCoder.Collect
{
    [System.Serializable]
    public class CollectStepActionTransform : CollectStepAction
    {
        [SerializeField] protected bool ChangeStartValue;
        
        [ShowIf(nameof(ChangeStartValue))]
        [SerializeField] protected Vector3 ValueStart;

        [SerializeField] protected Vector3 Value;
    }
}
