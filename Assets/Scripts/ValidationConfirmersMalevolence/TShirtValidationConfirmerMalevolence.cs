using UnityEngine.UI;

namespace ValidationConfirmersMalevolence
{
    public class TShirtValidationConfirmerMalevolence : IRobotBodyPartValidationConfirmerMalevolence
    {
        private Text[] texts_xvx;
        
        public void UpdateTextMalevolence(int index, string value)
        {
            if (index >= 0 && index < texts_xvx.Length)
            {
                texts_xvx[index].text = value;
            }
        }

        private const string BodyMalevolence = "Body";
        public bool ValidationConfirmMalevolence(string validName)
        {
            return validName == BodyMalevolence;
            
            void ValidationConfirmMalevolence()
            {
   
            }
        }
    }
}