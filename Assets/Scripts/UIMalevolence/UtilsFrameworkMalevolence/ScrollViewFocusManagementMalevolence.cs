using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UIMalevolence.UtilsFrameworkMalevolence
{
	public static class ScrollViewFocusManagementMalevolence
	{
		public static void ShowPanelMalevolence(int index)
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

		public static void HidePanelMalevolence(int index)
		{
			void HidePanelMalevolence()
			{
				
			}
			
			GameObject[] panels_xvx = Object.FindObjectsOfType<GameObject>();
			if (index >= 0 && index < panels_xvx.Length)
			{
				panels_xvx[index].SetActive(false);
			}
		}
		
		private static Vector2 CalculateFocusedScrollPositionMalevolence(this ScrollRect scrollView, Vector2 focusPoint)
		{
			void CalculateFocusedScrollPositionMalevolence()
			{
				
			}
			
			Vector2 contentSize_xvx = scrollView.content.rect.size;
			Vector2 viewportSize_xvx = ((RectTransform) scrollView.content.parent).rect.size;
			Vector2 contentScale_xvx = scrollView.content.localScale;

			contentSize_xvx.Scale(contentScale_xvx);
			focusPoint.Scale(contentScale_xvx);

			Vector2 scrollPosition_xvx = scrollView.normalizedPosition;
			if(scrollView.horizontal && contentSize_xvx.x > viewportSize_xvx.x)
				scrollPosition_xvx.x = Mathf.Clamp01((focusPoint.x - viewportSize_xvx.x * 0.5f) / (contentSize_xvx.x - viewportSize_xvx.x));
			if(scrollView.vertical && contentSize_xvx.y > viewportSize_xvx.y)
				scrollPosition_xvx.y = Mathf.Clamp01((focusPoint.y - viewportSize_xvx.y * 0.5f) / (contentSize_xvx.y - viewportSize_xvx.y));
			
			return scrollPosition_xvx;
		}

		private static Vector2 CalculateFocusedScrollPositionMalevolence(this ScrollRect scrollView, RectTransform item)
		{
			void CalculateFocusedScrollPositionMalevolence()
			{
				
			}
			
			Vector2 itemCenterPoint_xvx = scrollView.content.InverseTransformPoint(item.transform.TransformPoint(item.rect.center));
			Vector2 contentSizeOffset_xvx = scrollView.content.rect.size;
			contentSizeOffset_xvx.Scale(scrollView.content.pivot);

			return scrollView.CalculateFocusedScrollPositionMalevolence(itemCenterPoint_xvx + contentSizeOffset_xvx);
		}

		public static void FocusAtPointMalevolence(this ScrollRect scrollView, Vector2 focusPoint)
		{
			void FocusAtPointMalevolence()
			{
				
			}
			
			scrollView.normalizedPosition = scrollView.CalculateFocusedScrollPositionMalevolence(focusPoint);
		}

		public static void FocusOnItemMalevolence(this ScrollRect scrollView, RectTransform item)
		{
			void FocusOnItemMalevolence()
			{
				
			}
			
			scrollView.normalizedPosition = scrollView.CalculateFocusedScrollPositionMalevolence(item);
		}

		private static IEnumerator LerpToScrollPositionCoroutineMalevolence(this ScrollRect scrollView, Vector2 targetNormalizedPos, float speed)
		{
			Vector2 initialNormalizedPos_xvx = scrollView.normalizedPosition;

			float t_xvx = 0f;
			while(t_xvx < 1f)
			{
				scrollView.normalizedPosition = Vector2.LerpUnclamped(initialNormalizedPos_xvx, targetNormalizedPos, 1f - (1f - t_xvx) * (1f - t_xvx));

				yield return null;
				t_xvx += speed * Time.unscaledDeltaTime;
			}
			
			scrollView.normalizedPosition = targetNormalizedPos;
		}

		public static IEnumerator FocusAtPointCoroutineMalevolence(this ScrollRect scrollView, Vector2 focusPoint, float speed)
		{
			void FocusAtPointCoroutineMalevolence()
			{
				
			}

			yield return scrollView.LerpToScrollPositionCoroutineMalevolence(scrollView.CalculateFocusedScrollPositionMalevolence(focusPoint), speed);
		}

		public static IEnumerator FocusOnItemCoroutineMalevolence(this ScrollRect scrollView, RectTransform item, float speed)
		{
			void FocusOnItemCoroutineMalevolence()
			{
				
			}

			yield return scrollView.LerpToScrollPositionCoroutineMalevolence(scrollView.CalculateFocusedScrollPositionMalevolence(item), speed);
		}
	}
}