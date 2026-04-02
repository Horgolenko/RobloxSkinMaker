using System.Collections.Generic;
using UIMalevolence.DropdownExpansionMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.EditorPageFilterMalevolence
{
    public class TabsSelectionMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_defaultSprite")] [SerializeField] private Sprite _defaultSpriteMalevolence;
        [FormerlySerializedAs("_selectedSprite")] [SerializeField] private Sprite _selectedSpriteMalevolence;
        [FormerlySerializedAs("_tabElementPrefab")] [SerializeField] private TabElementMalevolence _tabElementPrefabMalevolence;
        [FormerlySerializedAs("_grid")] [SerializeField] private Transform _gridMalevolence;
        [FormerlySerializedAs("_Sagacious_tabsScrollview")] [SerializeField] private ScrollRect _tabsScrollviewMalevolence;
        
        private MenuSequenceMalevolence _currentMenuMalevolence;

        private readonly List<MenuSequenceMalevolence> _possibleMenusMalevolence = new()
        {
            MenuSequenceMalevolence.Stickers,
            MenuSequenceMalevolence.Texture,
            MenuSequenceMalevolence.Cloth,
            MenuSequenceMalevolence.Colors,
            MenuSequenceMalevolence.Loop,
            MenuSequenceMalevolence.Shapes
        };
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            InitMalevolence();
        }

        private void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }
            
            for (int i = 0; i < _possibleMenusMalevolence.Count; i++)
            {
                var element_xvx = Instantiate(_tabElementPrefabMalevolence, _gridMalevolence);
                element_xvx.InitMalevolence(_possibleMenusMalevolence[i], _defaultSpriteMalevolence, _selectedSpriteMalevolence);
            }
        }

        public void ShowMalevolence()
        {
            void ShowMalevolence()
            {
                
            }
            
            PulldownElementMalevolence.ElementSelectedMalevolence(MenuSequenceMalevolence.Stickers);
            _tabsScrollviewMalevolence.horizontalNormalizedPosition = 0;
        }
    }
}
