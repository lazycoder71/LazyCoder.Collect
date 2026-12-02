using DG.Tweening;
using LazyCoder.Core;
using LazyCoder.Inspector;
using System;
using UnityEngine;

namespace LazyCoder.Collect
{
    [System.Serializable]
    public abstract class CollectStepActionMove : CollectStepAction
    {
        [Serializable]
        public enum Journey
        {
            Spawn = 0,
            Return = 1,
        }

        [SerializeField] protected Journey _journey;

        [ShowIf(nameof(IsSpawn))]
        [SerializeField] protected bool _spawnAtCenter;

        [ShowIf(nameof(IsSpawn))]
        [SerializeField] protected Vector3 _spawnOffset;

        private bool IsSpawn => _journey == Journey.Spawn;

        public override string DisplayName => $"{base.DisplayName} ({_journey})";

        protected Vector3 GetStartPosition(CollectItem item)
        {
            switch (_journey)
            {
                case Journey.Spawn:
                    if (_spawnAtCenter)
                        return item.TransformCached.parent.position +
                               _spawnOffset * item.RectTransform.GetUnitPerPixel();

                    return item.SpawnPosition + _spawnOffset * item.RectTransform.GetUnitPerPixel();
                
                case Journey.Return:
                    return item.SpawnPosition;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        protected Vector3 GetEndPosition(CollectItem item)
        {
            switch (_journey)
            {
                case Journey.Spawn:
                    return item.SpawnPosition;
                
                case Journey.Return:
                    return item.DestinationPosition;
                
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}