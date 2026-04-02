namespace ValidationConfirmersMalevolence
{
    public interface IRobotBodyPartValidationConfirmerMalevolence
    {
        void UpdateTextMalevolence(int index, string value);
        
        bool ValidationConfirmMalevolence(string validName);
    }
}