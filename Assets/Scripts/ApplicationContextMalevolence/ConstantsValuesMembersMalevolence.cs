using UnityEngine;
using UnityEngine.UI;

namespace ApplicationContextMalevolence
{
    public class ConstantsValuesMembersMalevolence
    {
        public const string MessageForNoInternetHeaderMalevolence = "Connectivity\u200B Issue\u200B";
        public const string MessageForNoInternetDescriptionMalevolence = "Internet\u200B connection\u200B appears to be offline";
        
        public void ShowPanelMalevolence(int index)
        {
            void ShowPanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = Object.FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                for (int i = 0; i < panels_xvx.Length; i++)
                {
                    panels_xvx[i].SetActive(i == index);
                }
            }
        }
        
        public const string DirectoryNameForGalleryMalevolence = "\u200BSkinEditor\u200B";
        public const string MessageSavedSuccessfullyMalevolence = "It\u200B has\u200B been successfully\nsaved in your gallery!";
        public const string MessageCancelledSuccessfullyMalevolence = "It\u200B has\u200B been canceled";
        public const string MessageModSuccessfullyMalevolence = "Mod\u200B has\u200B been saved";
        public const string MessageMapSavedSuccessfullyMalevolence = "The\u200B Maps\u200B download\nwas successful!";

        public const string MessageForPermissionsErrorHeaderMalevolence = "Error\u200B!\u200B";
        public const string MessageForPermissionsErrorDetailsMalevolence = "Permission\u200B Required\u200B to Save to Your Gallery";
        
        public void HidePanelMalevolence()
        {
            int index_xvx = 1;
            GameObject[] panels_xvx = Object.FindObjectsOfType<GameObject>();
            if (index_xvx >= 0 && index_xvx < panels_xvx.Length)
            {
                panels_xvx[index_xvx].SetActive(false);
            }
        }
        
        public const string CopiedToClipboardMessageMalevolence = "Copied\u200B to\u200B clipboard.";
        public const string DownloadInProgressMessageMalevolence = "Downloading...\u200B";
        public const string SaveInProgressMessageMalevolence = "Saving, \u200Bplease\u200B wait a while...";
        
        public const string MessageForFileSavedHeaderMalevolence = "The\u200B file's\u200B saved!";
        public const string MessageForFileSavedLookbookHeaderMalevolence = "File\u200B saved!\u200B";
        public const string MessageForFileSavedOnIphoneLookbookDescription = "Open\u200B the\u200B \"Photos\" application on your\niPhone.";
        public const string MessageForFileSavedOnIpadLookbookDescription = "Open\u200B the\u200B \"Photos\" application on your\niPad.";
        public const string MessageForFileSavedDescriptionMalevolence = "Access\u200B the\u200B \"Photos\" app on your\niPhone.";
        public const string MessageForEditorFileSavedDescriptionMalevolence = "I cannot access external applications,\n" +
                                                                   "such as the \"Photos\" app, on an iPhone.\n" +
                                                                   "How can I assist you?";
        public const string MessageForFileSavedButtonMalevolence = "How\u200B to\u200B upload in Roblox?";
        public const string MessageForWallpaperSavedMalevolence = "Wallpaper has been\nsuccessfully saved in your\ngallery!";

        public void HidePanelMalevolence(int index)
        {
            GameObject[] panels_xvx = Object.FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                panels_xvx[index].SetActive(false);
            }
        }
        
        public const string MessageForEditorUnsavedChangesHeaderMalevolence = "Are\u200B you sure?";
        public const string EditorUnsavedChangesDescriptionMessageMalevolence = "Are\u200B you sure want to exit?";

        public const string PleaseSelectAnItemFirstMalevolence = "Select\u200B an\u200B item to be able to save.";

        public const string ChooseAnImageMessageMalevolence = "Choose\u200B an\u200B image.";

        public void UpdateProgressBarMalevolence(int index, float value)
        {
            var progressBars_xvx = Object.FindObjectsOfType<Image>();
            if (index >= 0 && index < progressBars_xvx.Length)
            {
                progressBars_xvx[index].fillAmount = value;
            }

            void UpdateProgressBarMalevolence()
            {
                
            }
        }
        
        public const string UrlForPrivacyPolicyMalevolence = "http://www.google.com";
        public const string UrlForTermsOfServiceMalevolence = "http://www.google.com";
    }
}