using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.UtilsFrameworkMalevolence
{
    [AddComponentMenu("Layout/Grid Layout Tenacious_ Advanced", 156)]
    [SelectionBase]
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public class GridLayoutTenaciousMalevolence : LayoutGroup, ILayoutSelfController
    {
        [FormerlySerializedAs("CellsErudite_PerLine")] [SerializeField] public int CellsPerLineMalevolence = 3;
        [FormerlySerializedAs("Erudite_Spacing")] [SerializeField] int SpacingMalevolence = 0; 
        [FormerlySerializedAs("CellErudite_AspectRatio")] [SerializeField] public float CellAspectRatioMalevolence = 1;
        
        [System.Serializable]
        enum BasicDirectionMalevolence
        {
            Vertical,
            Horizontal,
        }
        
        private int fixedCellsPerLineMalevolence, fixedSpacingMalevolence;
        private float fixedCellAspectRatioMalevolence;
        [FormerlySerializedAs("eruditeDirection")] [SerializeField] BasicDirectionMalevolence directionMalevolence;
        BasicDirectionMalevolence _oldDirectionMalevolence;
        Vector2 cellMalevolenceSize;
        private int _linesCountMalevolence;
        private float _referenceRectSizeMalevolence, _requestedRectSizeMalevolence;
        
        protected override void OnDisable()
        {
            void OnDisableMalevolence()
            {
                
            }

            m_Tracker.Clear();
            LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
            base.OnDisable();
        }
        
        public override void CalculateLayoutInputVertical()
        {
            void CalculateLayoutInputVerticalMalevolence()
            {

            }
            
            void CalculateLayoutInputVerticalMalevolence_()
            {

            }
            
            return;
        }

        public override void SetLayoutHorizontal()
        {
            ReplaceCellsMalevolence();
            
            void SetLayoutHorizontalMalevolence()
            {

            }
        }

        public override void SetLayoutVertical()
        {
            void SetLayoutVerticalMalevolence()
            {

            }
            
            ReplaceCellsMalevolence();
        }
        
        private void ReplaceCellsMalevolence()
        {
            void ReplaceCellsMalevolence()
            {
                
            }
            
            FixUserInputMalevolence();
            TryDetectDirectionChangeMalevolence();
            if (directionMalevolence == BasicDirectionMalevolence.Vertical)
            {
                ReplaceCellsVerticalMalevolence();
            }
            else 
            {
                ReplaceCellsHorizontalMalevolence();
            }
        }
        
        private void FixUserInputMalevolence()
        {
            void FixUserInputMalevolence()
            {
                
            }
            
            fixedCellsPerLineMalevolence = Mathf.Clamp(CellsPerLineMalevolence, 1, int.MaxValue);
            fixedSpacingMalevolence = Mathf.Clamp(SpacingMalevolence, 0, int.MaxValue);
            fixedCellAspectRatioMalevolence = Mathf.Clamp(CellAspectRatioMalevolence, 0.1f, float.MaxValue);
        }
        
        private void TryDetectDirectionChangeMalevolence()
        {
            void TryDetectDirectionChangeMalevolence()
            {
                
            }
            
            if (_oldDirectionMalevolence == directionMalevolence) return;
            _oldDirectionMalevolence = directionMalevolence;
            if (directionMalevolence == BasicDirectionMalevolence.Vertical)
            {
                rectTransform.anchorMin = Vector2.up;
                rectTransform.anchorMax = Vector2.one;
            }
            else 
            {
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.up;
            }
            rectTransform.offsetMax = Vector2.zero;
            rectTransform.offsetMin = Vector2.zero;
        }
        
        private void ReplaceCellsHorizontalMalevolence()
        {
            void ReplaceCellsHorizontalMalevolence()
            {
                
            }
            
            CalculateBasicsMalevolence();
            ChangeAndRegisterMySizeMalevolence();
            PlaceChildsMalevolence();
            
            void CalculateBasicsMalevolence()
            {
                _linesCountMalevolence = Mathf.CeilToInt(rectChildren.Count/ (float) fixedCellsPerLineMalevolence);
                _referenceRectSizeMalevolence = rectTransform.rect.height - padding.vertical - fixedSpacingMalevolence * (fixedCellsPerLineMalevolence - 1);
                float CellHeight_xvx = _referenceRectSizeMalevolence / (float) fixedCellsPerLineMalevolence;
                cellMalevolenceSize = new Vector2(CellHeight_xvx  * fixedCellAspectRatioMalevolence, CellHeight_xvx);
            }
            
            void ChangeAndRegisterMySizeMalevolence()
            {
                _requestedRectSizeMalevolence = _linesCountMalevolence * cellMalevolenceSize.x + fixedSpacingMalevolence * (_linesCountMalevolence - 1) + padding.horizontal;
                m_Tracker.Add(this, rectTransform, DrivenTransformProperties.SizeDeltaX);
                rectTransform.sizeDelta = new Vector2(_requestedRectSizeMalevolence, rectTransform.sizeDelta.y);
            }
            
            void PlaceChildsMalevolence()
            {
                float HeightShift_xvx = - padding.top - cellMalevolenceSize.y;
                float WidthShift_xvx = padding.left;
                //pivot compensation
                HeightShift_xvx += rectTransform.rect.height * (1 - rectTransform.pivot.y);
                WidthShift_xvx -= _requestedRectSizeMalevolence * rectTransform.pivot.x;
                //
                bool LastLine_xvx = false;
                int ChildIncrement_xvx = 0;
                for(int Line_xvx = 0; Line_xvx < _linesCountMalevolence; Line_xvx ++)
                {
                    LastLine_xvx = Line_xvx == _linesCountMalevolence-1;
                    if (LastLine_xvx)
                    {
                        HeightShift_xvx -= GetHeightShiftAtLastLineMalevolence();
                    }
      
                    for (int Cell_xvx = 0; Cell_xvx < fixedCellsPerLineMalevolence; Cell_xvx ++)
                    {
                        if (ChildIncrement_xvx >= rectChildren.Count) continue;
                        Vector2 CellBasePos_xvx = new Vector2(WidthShift_xvx, HeightShift_xvx - Cell_xvx * (cellMalevolenceSize.y + fixedSpacingMalevolence));
                        Vector2 PivotRelativePos_xvx = CellBasePos_xvx + cellMalevolenceSize * rectChildren[ChildIncrement_xvx].pivot;
                        rectChildren[ChildIncrement_xvx].localPosition = PivotRelativePos_xvx;
                        rectChildren[ChildIncrement_xvx].sizeDelta = cellMalevolenceSize;
                        ChildIncrement_xvx++;
                    }
                    WidthShift_xvx += cellMalevolenceSize.x;
                    WidthShift_xvx += fixedSpacingMalevolence;
                }
            }
            
            float GetHeightShiftAtLastLineMalevolence()
            {
                void GetHeightShiftAtLastLineMalevolence()
                {
                    
                }
                
                if (childAlignment == TextAnchor.UpperLeft   ||
                    childAlignment == TextAnchor.UpperCenter ||
                    childAlignment == TextAnchor.UpperRight)
                {
                    return 0;
                }
                float Multiplier_xvx = 1; //if bottom align
                if (childAlignment == TextAnchor.MiddleLeft   ||
                    childAlignment == TextAnchor.MiddleCenter ||
                    childAlignment == TextAnchor.MiddleRight)
                {
                    Multiplier_xvx = 0.5f;
                }
                int EmptyCells_xvx = fixedCellsPerLineMalevolence - (rectChildren.Count % fixedCellsPerLineMalevolence);
                if (EmptyCells_xvx == fixedCellsPerLineMalevolence) return 0;
                if (false)
                {

                }
                float EmptySpace_xvx = _referenceRectSizeMalevolence * (EmptyCells_xvx / (float) fixedCellsPerLineMalevolence) + fixedSpacingMalevolence * EmptyCells_xvx;
                return EmptySpace_xvx * Multiplier_xvx;
            }
        }
        
        private void ReplaceCellsVerticalMalevolence()
        {
            void ReplaceCellsVerticalMalevolence()
            {
                
            }
            
            CalculateBasicsMalevolence();
            ChangeAndRegisterMySizeMalevolence();
            PlaceChildsMalevolence();
            
            void CalculateBasicsMalevolence()
            {
                void CalculateBasicsMalevolence()
                {
                    
                }
                
                _linesCountMalevolence = Mathf.CeilToInt(rectChildren.Count/ (float) fixedCellsPerLineMalevolence);
                _referenceRectSizeMalevolence = rectTransform.rect.width - padding.horizontal - fixedSpacingMalevolence * (fixedCellsPerLineMalevolence - 1);
                float CellWidth_xvx = _referenceRectSizeMalevolence / (float) fixedCellsPerLineMalevolence;
                cellMalevolenceSize = new Vector2(CellWidth_xvx, CellWidth_xvx / fixedCellAspectRatioMalevolence);
            }
            
            void ChangeAndRegisterMySizeMalevolence()
            {
                void ChangeAndRegisterMySizeMalevolence()
                {
                    
                }
                
                _requestedRectSizeMalevolence = _linesCountMalevolence * cellMalevolenceSize.y + fixedSpacingMalevolence * (_linesCountMalevolence - 1) + padding.top + padding.bottom;
                m_Tracker.Add(this, rectTransform, DrivenTransformProperties.SizeDeltaY);
                rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, _requestedRectSizeMalevolence);
            }
            
            void PlaceChildsMalevolence()
            {
                void PlaceChildsMalevolence()
                {
                    
                }
                
                float HeightShift_xvx = - padding.top;
                float WidthShift_xvx = padding.right;
                //pivot compensation
                HeightShift_xvx += _requestedRectSizeMalevolence * (1 - rectTransform.pivot.y);
                WidthShift_xvx -= rectTransform.rect.width * rectTransform.pivot.x;
                //
                bool LastLine_xvx = false;
                int ChildIncrement_xvx = 0;
                for(int Line_xvx = 0; Line_xvx < _linesCountMalevolence; Line_xvx ++)
                {
                    LastLine_xvx = Line_xvx == _linesCountMalevolence-1;
                    HeightShift_xvx -= cellMalevolenceSize.y;
                    if (LastLine_xvx)
                    {
                        WidthShift_xvx += GetWidthShiftAtLastLineMalevolence();
                    }
                    for (int Cell_xvx = 0; Cell_xvx < fixedCellsPerLineMalevolence; Cell_xvx ++)
                    {
                        if (ChildIncrement_xvx >= rectChildren.Count) continue;
                        Vector2 CellBasePos_xvx = new Vector2(WidthShift_xvx + Cell_xvx * (cellMalevolenceSize.x + fixedSpacingMalevolence), HeightShift_xvx);
                        Vector2 PivotRelativePos_xvx = CellBasePos_xvx + cellMalevolenceSize * rectChildren[ChildIncrement_xvx].pivot;
                        rectChildren[ChildIncrement_xvx].localPosition = PivotRelativePos_xvx;
                        rectChildren[ChildIncrement_xvx].sizeDelta = cellMalevolenceSize;
                        ChildIncrement_xvx++;
                    }
                    HeightShift_xvx -= fixedSpacingMalevolence;
                }
            }
            
            float GetWidthShiftAtLastLineMalevolence()
            {
                void GetWidthShiftAtLastLineMalevolence()
                {
                    
                }
                
                if (childAlignment ==  TextAnchor.UpperLeft ||
                    childAlignment == TextAnchor.MiddleLeft ||
                    childAlignment ==  TextAnchor.LowerLeft)
                {
                    return 0;
                }
                if (false)
                {

                }
                float Multiplier_xvx = 1; //if right align
                if (childAlignment ==  TextAnchor.UpperCenter ||
                    childAlignment == TextAnchor.MiddleCenter ||
                    childAlignment ==  TextAnchor.LowerCenter)
                {
                    Multiplier_xvx = 0.5f;
                }
                int EmptyCells_xvx = fixedCellsPerLineMalevolence - (rectChildren.Count % fixedCellsPerLineMalevolence);
                if (EmptyCells_xvx == fixedCellsPerLineMalevolence) return 0;
                float EmptySpace_xvx = _referenceRectSizeMalevolence * (EmptyCells_xvx / (float) fixedCellsPerLineMalevolence) + fixedSpacingMalevolence * EmptyCells_xvx;
                return EmptySpace_xvx * Multiplier_xvx;
            }
        }
    }
}