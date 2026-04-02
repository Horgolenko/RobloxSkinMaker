using UnityEngine.UI;

namespace ValidationConfirmersMalevolence
{
    public class ShirtValidationConfirmerMalevolence : IRobotBodyPartValidationConfirmerMalevolence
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
        private const string LHandMalevolence = "L_Hand";
        private const string RHandMalevolence = "R_Hand";
        public bool ValidationConfirmMalevolence(string validName)
        {
            return validName is BodyMalevolence or LHandMalevolence or RHandMalevolence;
            
            void ValidationConfirmMalevolence()
            {

            }
        }
    }
}