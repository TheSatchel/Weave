using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace GarmentFit
{
    // 一张图只允许使用本次截帧的网格。每次拍摄用独立的临时根，避免上一帧的替身入镜。
    internal sealed class FitCamera : IDisposable
    {
        const int Layer = 29;
        readonly FitProfile cfg;
        readonly Camera cam;
        readonly Light light;
        readonly Material gray;
        readonly Material neutral;
        readonly Material red;
        readonly Material outside;

        public FitCamera(FitProfile cfg, Shader depth)
        {
            this.cfg=cfg;
            cam=new GameObject("固定正交相机").AddComponent<Camera>();
            cam.enabled=false;
            cam.cullingMask=1<<Layer;
            cam.orthographic=true;
            cam.orthographicSize=.0005f*cfg.widthMm*cfg.height/cfg.width;
            cam.nearClipPlane=.01f;
            cam.farClipPlane=12f;
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color(.71f,.75f,.805f);
            cam.allowHDR=false;
            cam.allowMSAA=true;
            cam.renderingPath=RenderingPath.Forward;
            light=new GameObject("随相机柔光").AddComponent<Light>();
            light.type=LightType.Directional;
            light.intensity=.87f;
            light.shadows=LightShadows.None;
            light.cullingMask=cam.cullingMask;
            RenderSettings.ambientMode=AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.49f,.49f,.49f);
            RenderSettings.reflectionIntensity=.1f;

            neutral=new Material(depth) {renderQueue=2000};
            gray=new Material(depth) {renderQueue=2000};
            gray.SetColor("_Tint",new Color(.38f,.455f,.52f));
            gray.SetFloat("_Grid",.020f);
            red=new Material(depth) {renderQueue=2010};
            red.SetFloat("_Cmp",(int)CompareFunction.Equal);
            red.SetFloat("_PassOp",(int)StencilOp.Keep);
            red.SetFloat("_Shaded",0f);
            red.SetColor("_Tint",new Color(.87f,.06f,.015f));
            outside=new Material(gray) {renderQueue=2020};
            outside.SetFloat("_Cmp",(int)CompareFunction.NotEqual);
            outside.SetFloat("_PassOp",(int)StencilOp.Keep);
        }

        static void Draw(GameObject parent, Mesh mesh, Material material, SkinnedMeshRenderer original=null)
        {
            var item=new GameObject(mesh.name) {layer=Layer};
            item.transform.SetParent(parent.transform,false);
            item.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=item.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            if (original==null)
            {
                renderer.sharedMaterials=Enumerable.Repeat(material,mesh.subMeshCount).ToArray();
                return;
            }
            var mats=original.sharedMaterials;
            renderer.sharedMaterials=mats;
            var props=new MaterialPropertyBlock();
            original.GetPropertyBlock(props);
            if (!props.isEmpty) renderer.SetPropertyBlock(props);
            for (int slot=0; slot<mats.Length; slot++)
            {
                props.Clear();
                original.GetPropertyBlock(props,slot);
                if (!props.isEmpty) renderer.SetPropertyBlock(props,slot);
            }
        }

        // 模板 1 只覆盖目标衣物的正向可见表面。红色表示从本机位看内层在前。
        public void Depth(string file, View view, Mesh shell, Mesh inner, bool grayOutside)
        {
            Shoot(file,view,parent=>{
                Draw(parent,shell,neutral);
                Draw(parent,inner,red);
                if (grayOutside) Draw(parent,inner,outside);
            });
        }

        public void Fabric(string file, View view, Mesh target, SkinnedMeshRenderer renderer,
                           Mesh body=null, Mesh outer=null, SkinnedMeshRenderer outerRenderer=null)
        {
            Shoot(file,view,parent=>{
                if (body!=null) Draw(parent,body,gray);
                Draw(parent,target,null,renderer);
                if (outer!=null) Draw(parent,outer,null,outerRenderer);
            });
        }

        void Shoot(string file, View view, Action<GameObject> setup)
        {
            var parent=new GameObject("截帧");
            var previous=RenderTexture.active;
            RenderTexture rt=null;
            Texture2D image=null;
            try
            {
                setup(parent);
                cam.transform.rotation=Quaternion.Euler(view.pitch,180f+view.yaw,0f);
                cam.transform.position=cfg.centerMm*.001f-cam.transform.forward*4f;
                light.transform.rotation=cam.transform.rotation*Quaternion.Euler(33,34,0);
                rt=RenderTexture.GetTemporary(cfg.width,cfg.height,24,RenderTextureFormat.ARGB32,
                                              RenderTextureReadWrite.sRGB,4);
                cam.targetTexture=rt;
                cam.Render();
                RenderTexture.active=rt;
                image=new Texture2D(cfg.width,cfg.height,TextureFormat.RGB24,false);
                image.ReadPixels(new Rect(0,0,cfg.width,cfg.height),0,0);
                image.Apply();
                using (var output=new FileStream(file,FileMode.CreateNew,FileAccess.Write))
                {
                    byte[] png=image.EncodeToPNG();
                    output.Write(png,0,png.Length);
                }
            }
            finally
            {
                cam.targetTexture=null;
                RenderTexture.active=previous;
                if (image!=null) Object.DestroyImmediate(image);
                if (rt!=null) RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(parent);
            }
        }

        public void Dispose()
        {
            Object.DestroyImmediate(cam.gameObject);
            Object.DestroyImmediate(light.gameObject);
            Object.DestroyImmediate(gray);
            Object.DestroyImmediate(neutral);
            Object.DestroyImmediate(red);
            Object.DestroyImmediate(outside);
        }
    }
}
