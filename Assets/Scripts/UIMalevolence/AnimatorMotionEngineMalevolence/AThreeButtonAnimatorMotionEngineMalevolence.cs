using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace UIMalevolence.AnimatorMotionEngineMalevolence
{
    public abstract class AThreeButtonAnimatorMotionEngineMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_robotGender")] [SerializeField] protected RobotGenderMalevolence robotGenderMalevolence;
        [SerializeField] protected Transform _back;
        [FormerlySerializedAs("firstActionButton")] [SerializeField] protected ActionButtonMalevolence firstActionButtonMalevolence;
        [FormerlySerializedAs("secondActionButton")] [SerializeField] protected ActionButtonMalevolence secondActionButtonMalevolence;
        [FormerlySerializedAs("thirdActionButton")] [SerializeField] protected ActionButtonMalevolence thirdActionButtonMalevolence;

        private ActionButtonMalevolence _currentActionButtonMalevolence;
        
        protected virtual void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            firstActionButtonMalevolence.ButtonMalevolence.onClick.AddListener(OnFirstActionClickedMalevolence());
            secondActionButtonMalevolence.ButtonMalevolence.onClick.AddListener(OnSecondActionClickedMalevolence());
            thirdActionButtonMalevolence.ButtonMalevolence.onClick.AddListener(OnThirdActionClickedMalevolence());
            
            InitMalevolence();
        }

        public virtual void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }
            
            UpdatePresentationMalevolence(secondActionButtonMalevolence);
        }
        
        protected abstract UnityAction OnFirstActionClickedMalevolence();

        public void ShowPanelMalevolence(int index)
        {
            void ShowPanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                for (int i = 0; i < panels_xvx.Length; i++)
                {
                    panels_xvx[i].SetActive(i == index);
                }
            }
        }
        
        protected abstract UnityAction OnSecondActionClickedMalevolence();

        protected abstract UnityAction OnThirdActionClickedMalevolence();

        protected void UpdatePresentationMalevolence(ActionButtonMalevolence actionButtonMalevolence)
        {
            void UpdatePresentationMalevolence()
            {
                
            }

            if (_currentActionButtonMalevolence != null)
            {
                _currentActionButtonMalevolence.ActivateActionMalevolence();
            }

            actionButtonMalevolence.DeactivateButtonMalevolence();

            _currentActionButtonMalevolence = actionButtonMalevolence;
            _back.localPosition = actionButtonMalevolence.transform.localPosition;
        }
    }
}
