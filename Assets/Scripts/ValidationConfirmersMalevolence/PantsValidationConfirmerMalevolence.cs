using UnityEngine.UI;

namespace ValidationConfirmersMalevolence
{
    public class PantsValidationConfirmerMalevolence : IRobotBodyPartValidationConfirmerMalevolence
    {
        public Text[] texts_xvx;
        
        public void UpdateTextMalevolence(int index, string value)
        {
            if (index >= 0 && index < texts_xvx.Length)
            {
                texts_xvx[index].text = value;
            }
        }

        private const string BodyMalevolence = "Body";
        private const string LLegMalevolence = "L_Leg";
        private const string RLegMalevolence = "R_Leg";
        public bool ValidationConfirmMalevolence(string validName)
        {
            return validName is BodyMalevolence or LLegMalevolence or RLegMalevolence;
            
            void ValidationConfirmMalevolence()
            {
 
            }
        }
    }
}