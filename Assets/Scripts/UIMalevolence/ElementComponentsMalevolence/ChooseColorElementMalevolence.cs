namespace UIMalevolence.ElementComponentsMalevolence
{
    public class ChooseColorElementMalevolence : ColorElementMalevolence
    {
        protected override void OnEnable()
        {
            void OnEnableMalevolence()
            {
                
            }
            
            ColorClickedMalevolence += OnColorClickMalevolence;
            ColorChooseElementMalevolence.ChooseColorMalevolence += OnChooseColorMalevolence;
            ClearElementComponentMalevolence.ClearColorMalevolence += OnClearColorMalevolence;
        }
    }
}
