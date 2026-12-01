using DG.Tweening;
using Alchemy.Inspector;
using UnityEngine;

namespace LazyCoder.Collect
{
    [System.Serializable]
    public abstract class CollectStepAction : CollectStep
    {
        [SerializeField]
        [HorizontalGroup("AddType")]
        private AddType _addType = AddType.Append;

        [SerializeField]
        [HorizontalGroup("AddType"), LabelWidth(75), Tooltip("In seconds.")]
        [ShowIf(nameof(IsInsert)), Min(0)]
        private float _insertTime = 0.0f;

        [SerializeField]
        protected float _duration = 1.0f;

        [SerializeField]
        protected Ease _ease = Ease.Linear;

        [SerializeField]
        protected UpdateType _updateType = UpdateType.Normal;

        // Was toggled by Odin inline buttons next to Update Type; Alchemy has none, so it is a plain toggle.
        [SerializeField, LabelText("Independent Update")]
        protected bool _isIndependentUpdate = false;

        [SerializeField]
        [Min(0), HorizontalGroup("Loop")]
        private int _loopTime = 0;

        [SerializeField]
        [ShowIf(nameof(IsLooping)), HorizontalGroup("Loop"), LabelWidth(75)]
        private LoopType _loopType = LoopType.Restart;

        // Inspector conditions: Alchemy's ShowIf takes a member name, not an expression.
        private bool IsInsert => _addType == AddType.Insert;
        private bool IsLooping => _loopTime != 0;

        public override void Apply(CollectItem obj)
        {
            Tween tween = GetTween(obj);

            tween.SetEase(_ease);
            tween.SetUpdate(_updateType, _isIndependentUpdate);
            tween.SetLoops(_loopTime, _loopType);

            switch (_addType)
            {
                case AddType.Append:
                    obj.Sequence.Append(tween);
                    break;
                case AddType.Join:
                    obj.Sequence.Join(tween);
                    break;
                case AddType.Insert:
                    obj.Sequence.Insert(_insertTime, tween);
                    break;
            }
        }

        protected virtual Tween GetTween(CollectItem item)
        {
            return null;
        }
    }
}
