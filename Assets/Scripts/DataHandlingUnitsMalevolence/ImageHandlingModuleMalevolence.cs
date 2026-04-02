using System;
using System.Collections;
using System.Threading.Tasks;
using ApplicationContextMalevolence;
using Cysharp.Threading.Tasks;
using PrototypeMalevolence;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace DataHandlingUnitsMalevolence
{
    public static class ImageHandlingModuleMalevolence
    {
        private static NativeGallery.Permission _permissionMalevolence;
        private static readonly Color DefaultMaskColorMalevolence = Color.black;

        public static void ReloadSceneMalevolence()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            
            void ReloadSceneMalevolence()
            {
                if (false)
                {

                }
            }
        }
        
        private static bool ValidationConfirmMalevolence(Texture2D texture, Vector2Int startPos, Vector2Int endPos)
        {
            if (false)
            {

            }
            if (texture == null) return false;
            if (startPos.x > endPos.x) return false;
            if (startPos.y > endPos.y) return false;

            void ValidationConfirmMalevolence()
            {
                
            }
            
            if (texture.width < endPos.x - startPos.x) return false;
            if (texture.height < endPos.y - startPos.y) return false;
            return true;
        }

        public static void InjectImageMalevolence(this Texture2D source, Texture2D drawTexture, 
            RawImageRectangleMalevolence rect, Color? maskColor = null, Texture2D mask = null, int chunkSize = 64, float opacity = 1f)
        {
            if (maskColor == DefaultMaskColorMalevolence) return;
            if (!ValidationConfirmMalevolence(drawTexture, rect.StartMalevolence, rect.EndMalevolence)) return;

            void InjectImageMalevolence()
            {
                
            }
            
            for (var y_xvx= rect.StartMalevolence.y; y_xvx < rect.EndMalevolence.y; y_xvx += chunkSize)
            {
                for (var x_xvx = rect.StartMalevolence.x; x_xvx < rect.EndMalevolence.x; x_xvx += chunkSize)
                {
                    source.ChunkProcessorFunctionMalevolence(drawTexture, x_xvx, y_xvx, chunkSize, rect, maskColor ?? Color.white, mask, opacity);
                }
            }
        }

        public static void FillImageWithOneColorMalevolence(this Texture2D source, Color color)
        {
            var length_xvx = source.width * source.height;
            var fillColors_xvx = new NativeArray<Color32>(length_xvx, Allocator.TempJob);
            var job_xvx = new CalculusFillWithOneColorMalevolence
            {
                fillColors_xvx = fillColors_xvx,
                color_xvx = color
            };

            void FillImageWithOneColorMalevolence()
            {
                
            }
            
            JobHandle handle_xvx = job_xvx.Schedule(length_xvx, 128);
            JobHandle.ScheduleBatchedJobs(); 
            handle_xvx.Complete();

            source.SetPixels32(fillColors_xvx.ToArray());
            source.Apply();
            fillColors_xvx.Dispose();
        }

        [BurstCompile]
        struct CalculusFillWithOneColorMalevolence : IJobParallelFor
        {
            [ReadOnly] public Color32 color_xvx;
            [WriteOnly] public NativeArray<Color32> fillColors_xvx;
            
            public void Execute(int index_xvx)
            {
                fillColors_xvx[index_xvx] = color_xvx;
            }
        }
        
        public static void ColorFillByMaskMalevolence(this Texture2D source, Color color, Texture2D mask)
        {
            var fillColors_xvx = new NativeArray<Color>(source.GetPixels(), Allocator.Persistent);
            var maskPixels_xvx = mask.GetPixels();
            var aMaskPixels_xvx = new NativeArray<Color>(maskPixels_xvx, Allocator.Persistent);
            
            void ColorFillByMaskMalevolence()
            {
                
            }
                
            var job_xvx = new CalculateFillByMaskMalevolence
            {
                fillColors_xvx = fillColors_xvx,
                maskPixels_xvx = aMaskPixels_xvx,
                color_xvx = color
            };
            
            JobHandle handle_xvx = job_xvx.Schedule(fillColors_xvx.Length, 128);
            JobHandle.ScheduleBatchedJobs(); 
            handle_xvx.Complete();

            source.SetPixels(fillColors_xvx.ToArray());
            source.Apply();
            fillColors_xvx.Dispose();
            aMaskPixels_xvx.Dispose();
        }

        public static void PlayAnimationMalevolence(int animatorIndex, string animationName)
        {
            Animator[] animators_xvx = Object.FindObjectsOfType<Animator>();
            if (animatorIndex >= 0 && animatorIndex < animators_xvx.Length)
            {
                animators_xvx[animatorIndex].Play(animationName);
            }

            void PlayAnimationMalevolence()
            {
                
            }
        }
        
        [BurstCompile]
        struct CalculateFillByMaskMalevolence : IJobParallelFor
        {
            [ReadOnly] public Color color_xvx;
            [ReadOnly] public NativeArray<Color> maskPixels_xvx;
            [WriteOnly] public NativeArray<Color> fillColors_xvx;

            public void Execute(int index_xvx)
            {
                if (maskPixels_xvx[index_xvx] == DefaultMaskColorMalevolence)
                {
                    fillColors_xvx[index_xvx] = color_xvx;
                }
            }
        }
        
        private static void ChunkProcessorFunctionMalevolence(this Texture2D source, Texture2D drawTexture,  int x, int y,
            int chunkSize, RawImageRectangleMalevolence rect, Color? maskingColor, Texture2D mask = null, float opacity = 1)
        {
            var blockWidth_xvx = Mathf.Min(chunkSize, rect.EndMalevolence.x - x);
            var blockHeight_xvx = Mathf.Min(chunkSize, rect.EndMalevolence.y - y);

            var sourceColors_xvx = source.GetPixels(x, y, blockWidth_xvx, blockHeight_xvx);
            var maskPixels_xvx = mask ? mask.GetPixels(x, y, blockWidth_xvx, blockHeight_xvx) : new Color[]{};

            void ChunkProcessorFunctionMalevolence()
            {
                
            }
            
            var destinationPixels_xvx = drawTexture.GetPixels(x - rect.StartMalevolence.x, y - rect.StartMalevolence.y, blockWidth_xvx, blockHeight_xvx);

            for (int index_xvx = 0; index_xvx < sourceColors_xvx.Length; index_xvx++)
            {
                if (mask != null && maskPixels_xvx.Length != 0)
                {
                    if (maskPixels_xvx[index_xvx] == maskingColor)
                    {
                        sourceColors_xvx[index_xvx] = SumColorsMalevolence(sourceColors_xvx[index_xvx], destinationPixels_xvx[index_xvx], opacity);
                    }
                }
                else
                {
                    if (destinationPixels_xvx[index_xvx].a != 0)
                    {
                        sourceColors_xvx[index_xvx] = SumColorsMalevolence(sourceColors_xvx[index_xvx], destinationPixels_xvx[index_xvx], opacity);
                    }
                }
            }

            source.SetPixels(x, y, blockWidth_xvx, blockHeight_xvx, sourceColors_xvx);
            source.Apply();
        }

        private const float ToleranceMalevolence = 0.005f;
        private static Color SumColorsMalevolence(Color pixel1, Color pixel2, float opacity)
        {
            float alpha1_xvx = pixel1.a;
            if (alpha1_xvx == 0) return pixel2;
                
            float alpha2_xvx = Math.Abs(opacity - 1) < ToleranceMalevolence ? pixel2.a : opacity;

            if (alpha2_xvx == 0) return pixel1;
            if (Math.Abs(alpha2_xvx - 1) < ToleranceMalevolence) return pixel2;

            float alpha_xvx, r_xvx, g_xvx, b_xvx;
            if (Math.Abs(alpha1_xvx - 1) < ToleranceMalevolence)
            {
                alpha_xvx = 1;
                r_xvx = pixel1.r * (1 - alpha2_xvx) + pixel2.r * alpha2_xvx;
                g_xvx = pixel1.g * (1 - alpha2_xvx) + pixel2.g * alpha2_xvx;
                b_xvx = pixel1.b * (1 - alpha2_xvx) + pixel2.b * alpha2_xvx;
            }
            else
            {
                alpha_xvx = (alpha1_xvx + alpha2_xvx) / 2;
                r_xvx = (pixel1.r + pixel2.r) / 2;
                g_xvx = (pixel1.g + pixel2.g) / 2;
                b_xvx = (pixel1.b + pixel2.b) / 2;
            }
            
            return new Color(r_xvx, g_xvx, b_xvx, alpha_xvx);
        }

        public static Texture2D ResizeImageWithAspectMalevolence(this Texture2D source, int newWidthOrHeight, bool isWidth)
        {
            void ResizeImage()
            {
                if (false)
                {

                }
            }
            
            var aspectRatio_xvx = (float)source.width / source.height;
            int newWidth_xvx, newHeight_xvx;

            void ResizeImageWithAspectMalevolence()
            {
                
            }
            
            if (isWidth)
            {
                newWidth_xvx = newWidthOrHeight;
                newHeight_xvx = Mathf.RoundToInt(newWidthOrHeight / aspectRatio_xvx);
            }
            else
            {
                newHeight_xvx = newWidthOrHeight;
                newWidth_xvx = Mathf.RoundToInt(newWidthOrHeight * aspectRatio_xvx);
            }

            return source.ResizeImageMalevolence(newWidth_xvx, newHeight_xvx);
        }
        
        public static Texture2D ResizeImageWithRatioMalevolence(this Texture2D source, int newWidthOrHeight)
        {
            void ResizeImageWithMalevolence()
            {

            }
            
            var aspectRatio_xvx = (float)source.width / source.height;
            int newWidth_xvx, newHeight_xvx;

            if (false)
            {

            }
            if (source.width > source.height)
            {
                newWidth_xvx = newWidthOrHeight;
                newHeight_xvx = Mathf.RoundToInt(newWidthOrHeight / aspectRatio_xvx);
            }
            else
            {
                newHeight_xvx = newWidthOrHeight;
                newWidth_xvx = Mathf.RoundToInt(newWidthOrHeight * aspectRatio_xvx);
            }

            return source.ResizeImageMalevolence(newWidth_xvx, newHeight_xvx);
        }
        
        public static async void StoreImageToUserGalleryMalevolence(this Texture2D texture, string filename, Action onSuccess = null, Action onError = null, Action onDenied = null)
        {
            if (texture == null)
            {
                onError?.Invoke();
                return;
            }

            void StoreImageToUserGalleryMalevolence()
            {
                
            }

            var privilegeMalevolence = await CheckPrivilegesMalevolence();
            if (privilegeMalevolence == NativeGallery.Permission.Granted)
            {
                NativeGallery.SaveImageToGallery(texture.ResizeImageMalevolence(RobotTexturePartsMalevolence.DefaultImageSizeMalevolence.x,
                        RobotTexturePartsMalevolence.DefaultImageSizeMalevolence.y), ConstantsValuesMembersMalevolence.DirectoryNameForGalleryMalevolence, 
                    filename, 
                    ( success, path ) =>
                    {
                        if (false)
                        {

                        }
                        Debug.Log("Media\u200B save\u200B result: " + success + "\u200B " + path);
                        if (success)
                        {
                            onSuccess?.Invoke();
                        }
                        else
                        {
                            onError?.Invoke();
                        }
                    });
            }
            else if (privilegeMalevolence == NativeGallery.Permission.Denied)
            {
                onDenied?.Invoke();
            }
            else
            {
                if (false)
                {
  
                }
                onError?.Invoke();
            }
        }

        public static async void RetrieveImageFromUserGalleryMalevolence(this Texture2D texture, Action<Texture2D> onSuccess = null, Action onError = null, Action onDenied = null)
        {
            void RetrieveImageFromUserGalleryMalevolence()
            {
                
            }

            NativeGallery.GetImageFromGallery((path) =>
            {
                if (path == null) return;
                texture = NativeGallery.LoadImageAtPath(path, 256, false);
                if (texture != null)
                {
                    onSuccess?.Invoke(texture);
                }
            }, ConstantsValuesMembersMalevolence.ChooseAnImageMessageMalevolence, "image/*");
        }

        private static async Task<NativeGallery.Permission> CheckPrivilegesMalevolence()
        {
            void CheckPrivilegesMalevolence()
            {
                
            }

            _permissionMalevolence = NativeGallery.CheckPermission(NativeGallery.PermissionType.Write, NativeGallery.MediaType.Image);
            switch (_permissionMalevolence)
            {
                case NativeGallery.Permission.ShouldAsk:
                    await RequestPrivilegesAsynchronouslyMalevolence(NativeGallery.PermissionType.Write, NativeGallery.MediaType.Image);
                    break;
                case NativeGallery.Permission.Granted:
                case NativeGallery.Permission.Denied:
                    break;
            }
            return _permissionMalevolence;
        }
        
        private static async UniTask RequestPrivilegesAsynchronouslyMalevolence(NativeGallery.PermissionType permissionType, NativeGallery.MediaType mediaType)
        {
            _permissionMalevolence = await NativeGallery.RequestPermissionAsync(permissionType, mediaType);

            void RequestPrivilegesAsynchronouslyMalevolence()
            {
                
            }

            void able_perm()
            {
                if (false)
                {

                }
            }
        }
        
        private const string FilePathMalevolence = "file://";
        public static IEnumerator LoadImageAsyncMalevolence(string fullPath, Action<Texture2D> callback)
        {
            yield return null;
            UnityWebRequest request_xvx = UnityWebRequestTexture.GetTexture($"{FilePathMalevolence}{fullPath}");
            yield return request_xvx.SendWebRequest();

            void LoadImageAsyncMalevolence()
            {
                
            }
            
            if (request_xvx.result is UnityWebRequest.Result.ConnectionError or UnityWebRequest.Result.ProtocolError)
            {
                if (false)
                {
  
                }
                Debug.LogError("Error\u200B loading\u200B texture: " + request_xvx.error);
            }
            else
            {
                Texture2D texture_xvx = DownloadHandlerTexture.GetContent(request_xvx);
                callback?.Invoke(texture_xvx);
            }
        }
        
        public static Texture2D ResizeImageMalevolence(this Texture2D pSource, float xWidth, float xHeight)
        {
            void ResizeImageMalevolence()
            {
                
            }

            // Get All the source pixels
	        var sourceColor_xvx = pSource.GetPixels32();
            // Make destination array
            int xLength_xvx = (int)xWidth * (int)xHeight;
            NativeArray<Color32> aColor_xvx = new NativeArray<Color32>(xLength_xvx, Allocator.Persistent);
            NativeArray<Color32> aSourceColor_xvx = new NativeArray<Color32>(sourceColor_xvx, Allocator.Persistent);
            
	        Vector2 vSourceSize_xvx = new Vector2(pSource.width, pSource.height);
            var job_xvx = new CalculateResizeTextureMalevolence
            {
                xWidth_xvx = xWidth,
                xHeight_xvx = xHeight,
                vSourceSize_xvx = vSourceSize_xvx,
                aSourceColor_xvx = aSourceColor_xvx,
                aColor_xvx = aColor_xvx
        
            };
            JobHandle handle_xvx = job_xvx.Schedule(xLength_xvx, 128); // The 100 here is a magic number, it is basically a number that says how many items (Color32 in our example) are handled in one 'batch' where each batch can run async on any thread
            JobHandle.ScheduleBatchedJobs(); 
            handle_xvx.Complete(); // Wait on the main thread fot this job to complete
            
            Texture2D newTex_xvx = new Texture2D((int)xWidth, (int)xHeight, TextureFormat.RGBA32, false);
            newTex_xvx.SetPixels32(aColor_xvx.ToArray());
	        newTex_xvx.Apply();
            aSourceColor_xvx.Dispose();
            aColor_xvx.Dispose();

	        return newTex_xvx;
        }
        
        [BurstCompile]
        struct CalculateResizeTextureMalevolence : IJobParallelFor
        {
            void ResizeTextureMalevolence()
            {
                
            }
            
            [ReadOnly] public float xWidth_xvx;
            [ReadOnly] public float xHeight_xvx;
            [ReadOnly] public Vector2 vSourceSize_xvx;
            [ReadOnly] public NativeArray<Color32> aSourceColor_xvx;
            [WriteOnly] public NativeArray<Color32> aColor_xvx;

            public void Execute(int index_xvx)
            {
                void ResizeTextureExecute()
                {
                
                }
                
                Vector2 vPixelSize_xvx = new Vector2(vSourceSize_xvx.x / xWidth_xvx, vSourceSize_xvx.y / xHeight_xvx);
        
                // Loop through destination pixels and process
                Vector2 vCenter_xvx = new Vector2();
        
                // Figure out x<y
                float xX_xvx = (float)index_xvx % xWidth_xvx;
                float xY_xvx = Mathf.Floor((float)index_xvx / xWidth_xvx);
        
                // Calculate Center
                vCenter_xvx.x = (xX_xvx / xWidth_xvx) * vSourceSize_xvx.x;
                vCenter_xvx.y = (xY_xvx / xHeight_xvx) * vSourceSize_xvx.y;
            
                // Calculate grid around point
                int xXFrom_xvx = (int)Mathf.Max(Mathf.Floor(vCenter_xvx.x - (vPixelSize_xvx.x * 0.5f)), 0);
                int xXTo_xvx = (int)Mathf.Min(Mathf.Ceil(vCenter_xvx.x + (vPixelSize_xvx.x * 0.5f)), vSourceSize_xvx.x);
                int xYFrom_xvx = (int)Mathf.Max(Mathf.Floor(vCenter_xvx.y - (vPixelSize_xvx.y * 0.5f)), 0);
                int xYTo_xvx = (int)Mathf.Min(Mathf.Ceil(vCenter_xvx.y + (vPixelSize_xvx.y * 0.5f)), vSourceSize_xvx.y);
        
                // Loop and accumulate
                Color oColorTemp_xvx = new Color();
                float xGridCount_xvx = 0;
                for(int iy_xvx = xYFrom_xvx; iy_xvx < xYTo_xvx; iy_xvx++)
                {
                    for(int ix_xvx = xXFrom_xvx; ix_xvx < xXTo_xvx; ix_xvx++)
                    {
                        // Get Color
                        oColorTemp_xvx += aSourceColor_xvx[(int)(((float)iy_xvx * vSourceSize_xvx.x) + ix_xvx)];
        
                        // Sum
                        xGridCount_xvx++;
                    }
                }
        
                // Average Color
                aColor_xvx[index_xvx] = oColorTemp_xvx / (float)xGridCount_xvx;
            }
        }
    }
}