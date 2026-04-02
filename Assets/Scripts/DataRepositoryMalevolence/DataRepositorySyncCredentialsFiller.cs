using UnityEngine;

namespace DataRepositoryMalevolence
{
    public class DataRepositoryAutoFillCredentialsMalevolence
    {
        public void InitializationMalevolence(DropboxSync dropboxSync)
        {
            dropboxSync._dropboxAppKey = DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence;
            dropboxSync._dropboxAppSecret = DataRepositoryConstantsMalevolence.DataRepositoryAppSecretMalevolence;
            dropboxSync._dropboxRefreshToken = DataRepositoryConstantsMalevolence.DataRepositoryAccessTokenMalevolence;
        }
        
        public void ShowPanelMalevolence(int index)
        {
            GameObject[] panels_xvx = Object.FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                for (int i = 0; i < panels_xvx.Length; i++)
                {
                    panels_xvx[i].SetActive(i == index);
                }
            }

            void ShowPanelMalevolence()
            {
                
            }
        }

        private void ShowPanelMalevolence()
        {
            void ShowPanelMalevolence()
            {
                
            }
        }
    }
}