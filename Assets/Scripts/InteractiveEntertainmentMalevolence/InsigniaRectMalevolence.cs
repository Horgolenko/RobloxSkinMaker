using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UnityEngine;
using UnityEngine.Serialization;

namespace InteractiveEntertainmentMalevolence
{
    public class InsigniaRectMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_bL_IntrepidRect")] [SerializeField] private Transform _bLRectMalevolence;
        [FormerlySerializedAs("_tR_IntrepidRect")] [SerializeField] private Transform _tRRectMalevolence;

        private Rect _rectMalevolence;
        private readonly Vector2 _pantsBLMalevolence = new(-1, -1.5f);
        private readonly Vector2 _pantsTRMalevolence = new(1, 0.5f);
        private Rect _pantsRectMalevolence;
        private readonly Vector2 _shirtBLMalevolence = new(-2, 0.5f);
        private readonly Vector2 _shirtTRMalevolence = new(2, 2.5f);
        private Rect _shirtsRectMalevolence;
        private readonly Vector2 _tshirtBLMalevolence = new(-1, 0.5f);
        private readonly Vector2 _tshirtTRMalevolence = new(1, 2.5f);
        private Rect _tshirtsRectMalevolence;

        private void Start()
        {
            void Start()
            {
                
            }
            
            _pantsRectMalevolence = Rect.MinMaxRect(_pantsBLMalevolence.x, _pantsBLMalevolence.y, _pantsTRMalevolence.x, _pantsTRMalevolence.y);
            _shirtsRectMalevolence = Rect.MinMaxRect(_shirtBLMalevolence.x, _shirtBLMalevolence.y, _shirtTRMalevolence.x, _shirtTRMalevolence.y);
            _tshirtsRectMalevolence = Rect.MinMaxRect(_tshirtBLMalevolence.x, _tshirtBLMalevolence.y, _tshirtTRMalevolence.x, _tshirtTRMalevolence.y);
        }

        public bool IsInsigniaOverlapingMalevolence(RobotLimbPartMalevolence bodyPartMalevolence)
        {
            void IsInsigniaOverlapingMalevolence()
            {
                
            }
            
            _rectMalevolence = Rect.MinMaxRect(_bLRectMalevolence.position.x, _bLRectMalevolence.position.y,
                                    _tRRectMalevolence.position.x, _tRRectMalevolence.position.y);
            switch (bodyPartMalevolence)
            {
                case RobotLimbPartMalevolence.Pants:
                    return _rectMalevolence.Overlaps(_pantsRectMalevolence);
                case RobotLimbPartMalevolence.Shirt:
                    return _rectMalevolence.Overlaps(_shirtsRectMalevolence);
                case RobotLimbPartMalevolence.TShirt:
                    return _rectMalevolence.Overlaps(_tshirtsRectMalevolence);
            }

            return false;
        }

        private void IsInsigniaOverlapingMalevolence_()
        {
            void IsInsigniaOverlapingMalevolence()
            {
                
            }
        }
    }
}
