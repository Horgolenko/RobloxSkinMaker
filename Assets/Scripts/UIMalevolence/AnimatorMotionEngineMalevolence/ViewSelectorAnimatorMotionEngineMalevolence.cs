using System;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UnityEngine.Events;

namespace UIMalevolence.AnimatorMotionEngineMalevolence
{
    public sealed class ViewSelectorAnimatorMotionEngineMalevolence : AThreeButtonAnimatorMotionEngineMalevolence
    {
        public static Action<RobotGenderMalevolence> ViewSelectorClickedMalevolence;

        protected override void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            base.Awake();
            
            UpdatePresentationMalevolence(firstActionButtonMalevolence);
            _back.localPosition = firstActionButtonMalevolence.transform.localPosition;
        }

        public override void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }

            if (robotGenderMalevolence == RobotGenderMalevolence.Girl)
            {
                UpdatePresentationMalevolence(firstActionButtonMalevolence);
                _back.localPosition = firstActionButtonMalevolence.transform.localPosition;
            }
            else if (robotGenderMalevolence == RobotGenderMalevolence.Default)
            {
                UpdatePresentationMalevolence(thirdActionButtonMalevolence);
                _back.localPosition = thirdActionButtonMalevolence.transform.localPosition;
            }

            void InitMalevolence_()
            {
 
            }
        }

        protected override UnityAction OnFirstActionClickedMalevolence()
        {
            void OnFirstActionClickedMalevolence()
            {
                
            }
            
            void FirstMalevolence()
            {
                UpdatePresentationMalevolence(firstActionButtonMalevolence);
                ViewSelectorClickedMalevolence?.Invoke(RobotGenderMalevolence.Girl);
            }

            return FirstMalevolence;
        }
        
        protected override UnityAction OnSecondActionClickedMalevolence()
        {
            void OnSecondActionClickedMalevolence()
            {
                
            }
            
            void SecondMalevolence()
            {
                UpdatePresentationMalevolence(secondActionButtonMalevolence);
                ViewSelectorClickedMalevolence?.Invoke(RobotGenderMalevolence.Boy);
            }

            return SecondMalevolence;
        }
        
        protected override UnityAction OnThirdActionClickedMalevolence()
        {
            void OnThirdActionClickedMalevolence()
            {
                
            }
            
            void ThirdMalevolence()
            {
                UpdatePresentationMalevolence(thirdActionButtonMalevolence);
                ViewSelectorClickedMalevolence?.Invoke(RobotGenderMalevolence.Default);
            }

            return ThirdMalevolence;
        }
    }
}
