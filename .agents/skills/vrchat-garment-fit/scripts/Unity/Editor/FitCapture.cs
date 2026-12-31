using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GarmentFit
{
    [Serializable] internal class SliceSet { public string axis; public float[] planesMm; }
    [Serializable] internal class Joint { public string path; public Vector3 euler; }
    [Serializable] internal class Position { public string name; public Joint[] joints; }
    [Serializable] internal class View { public string name, pose; public float yaw, pitch; }
    [Serializable] internal class FitProfile
    {
        public string prefab, body, garment, outer, tuckShape;
        public string[] masks;
        public Vector3 minMm, maxMm, centerMm;
        public int width, height;
        public float widthMm;
        public SliceSet[] sections;
        public Position[] poses;
        public View[] views;
        public View motionView;
    }

    // 只在临时工程运行。以同一份 Prefab 生成原网格和候选网格的独立实例。
    public static class FitCapture
    {
        const string ToolsFolder="Assets/__FitTools";
        static string Argument(string key)
        {
            string[] argv=Environment.GetCommandLineArgs();
            int i=Array.IndexOf(argv,key);
            if (i<0 || i+1>=argv.Length) throw new ArgumentException("缺少启动参数 "+key);
            return argv[i+1];
        }

        static T Asset<T>(string path) where T : Object
        {
            T item=AssetDatabase.LoadAssetAtPath<T>(path);
            if (!item) throw new FileNotFoundException("缺少工程资源",path);
            return item;
        }

        static Transform Find(Transform root,string path)
        {
            var tr=root.Find(path);
            if (!tr) throw new ArgumentException("层级中没有 "+path);
            return tr;
        }

        static SkinnedMeshRenderer Skin(Transform root,string path)
        {
            var skin=Find(root,path).GetComponent<SkinnedMeshRenderer>();
            if (!skin || !skin.sharedMesh) throw new ArgumentException("缺少蒙皮网格 "+path);
            return skin;
        }

        static int Index(SkinnedMeshRenderer skin,string name)
        {
            int i=skin.sharedMesh.GetBlendShapeIndex(name);
            if (i<0) throw new ArgumentException(skin.name+" 缺少形态键 "+name);
            return i;
        }

        static StreamWriter Table(string path,string header)
        {
            var writer=new StreamWriter(new FileStream(path,FileMode.CreateNew,FileAccess.Write),
                                        new UTF8Encoding(false));
            writer.WriteLine(header);
            return writer;
        }

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("请从工序脚本启动独立副本。");
            string output=Argument("-fitOut");
            var cfg=JsonUtility.FromJson<FitProfile>(File.ReadAllText(Argument("-fitConfig")));
            string mode=Argument("-fitMode");
            CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var shader=Asset<Shader>(ToolsFolder+"/FitDepth.shader");
            if (!shader.isSupported || ShaderUtil.ShaderHasError(shader))
                throw new InvalidOperationException("深度着色器不可用，请查看 Unity 日志。");
            using (var camera=new FitCamera(cfg,shader))
            using (var sections=Table(Path.Combine(output,"sections.tsv"),FitSections.Header))
            using (var info=Table(Path.Combine(output,"meshes.tsv"),
                   "variant\tsurface\tpath\tmesh\tvertices\ttriangles\tmaterials\trootScale\tmasks\ttuckInLayeredView"))
            {
                CaptureVariant(cfg,output,"原版","original",camera,sections,info);
                if (mode!="original") CaptureVariant(cfg,output,"贴合稿",mode,camera,sections,info);
            }
        }

        static void CaptureVariant(FitProfile cfg,string output,string variant,string mode,
                                   FitCamera camera,TextWriter sections,TextWriter info)
        {
            GameObject instance=PrefabUtility.LoadPrefabContents(cfg.prefab);
            try
            {
                Transform root=instance.transform;
                var body=Skin(root,cfg.body);
                var garment=Skin(root,cfg.garment);
                var outer=string.IsNullOrEmpty(cfg.outer)?null:Skin(root,cfg.outer);
                var defaults=cfg.masks.ToDictionary(n=>Index(body,n),n=>body.GetBlendShapeWeight(Index(body,n)));
                void Full(bool enabled)
                {
                    foreach(var mask in defaults)
                        body.SetBlendShapeWeight(mask.Key,enabled ? 0f : mask.Value);
                }
                if (mode!="original")
                {
                    Mesh candidate=Asset<Mesh>(ToolsFolder+"/Candidate.asset");
                    if (candidate.bindposes.Length!=garment.bones.Length ||
                        candidate.subMeshCount!=garment.sharedMesh.subMeshCount)
                        throw new ArgumentException("候选网格的骨骼或子网格与原件数量不同。");
                    garment.sharedMesh=candidate;
                }
                int tuck=-1;
                if (!string.IsNullOrEmpty(cfg.tuckShape))
                {
                    tuck=garment.sharedMesh.GetBlendShapeIndex(cfg.tuckShape);
                    if (tuck>=0) garment.SetBlendShapeWeight(tuck,0);
                }

                string tuckedAt = string.IsNullOrEmpty(cfg.tuckShape) ? "沿用基础形态" :
                    tuck<0 ? "缺少 "+cfg.tuckShape+"，使用基础形态" : cfg.tuckShape+"=100";
                void Record(string role,string path,SkinnedMeshRenderer r)
                {
                    var mesh=r.sharedMesh;
                    var maskValues=Enumerable.Range(0,mesh.blendShapeCount)
                        .Where(i=>r.GetBlendShapeWeight(i)!=0 || (r==body && defaults.ContainsKey(i)))
                        .Select(i=>mesh.GetBlendShapeName(i)+"="+r.GetBlendShapeWeight(i));
                    info.WriteLine(string.Join("\t",variant,role,path,mesh.name,mesh.vertexCount.ToString(),
                        (mesh.triangles.Length/3).ToString(),
                        string.Join(" | ",r.sharedMaterials.Select(m=>m ? m.name : "缺材质")),
                        root.lossyScale.ToString("F5"),string.Join(" | ",maskValues),role=="garment" && outer ? tuckedAt : ""));
                }
                Record("body",cfg.body,body);
                Record("garment",cfg.garment,garment);
                if (outer) Record("outer",cfg.outer,outer);

                string dir=Path.Combine(output,variant);
                Directory.CreateDirectory(dir);
                var rows=new string[outer ? 4 : 3,cfg.views.Length];
                var motion=new List<string>();
                var startRotations=cfg.poses.SelectMany(p=>p.joints).Select(j=>Find(root,j.path))
                    .Distinct().ToDictionary(t=>t,t=>t.localRotation);
                foreach(var pose in cfg.poses)
                {
                    foreach(var pair in startRotations) pair.Key.localRotation=pair.Value;
                    foreach(var joint in pose.joints)
                    {
                        Transform t=Find(root,joint.path);
                        var delta=root.rotation*Quaternion.Euler(joint.euler)*Quaternion.Inverse(root.rotation);
                        t.rotation=delta*t.rotation;
                    }
                    var baked=new List<Mesh>();
                    Mesh Capture(SkinnedMeshRenderer r)
                    {
                        var mesh=FitSpace.Bake(root,r);
                        baked.Add(mesh);
                        return mesh;
                    }
                    try
                    {
                        Full(false);
                        var masked=Capture(body);
                        Full(true);
                        var skin=Capture(body);
                        var target=Capture(garment);
                        var cover=outer ? Capture(outer) : null;
                        Mesh tucked=target;
                        if (tuck>=0 && outer)
                        {
                            garment.SetBlendShapeWeight(tuck,100);
                            tucked=Capture(garment);
                            garment.SetBlendShapeWeight(tuck,0);
                        }
                        void Cut(string state,Mesh under,Mesh item)
                        {
                            FitSections.Write(sections,cfg,under,variant,state,"body");
                            FitSections.Write(sections,cfg,item,variant,state,"garment");
                            FitSections.Write(sections,cfg,cover,variant,state,"outer");
                        }
                        Cut(pose.name,skin,target);
                        Cut(pose.name+"-默认",masked,target);
                        if (cover) Cut(pose.name+"-叠穿",masked,tucked);
                        if (cfg.motionView!=null)
                        {
                            string file=$"pose-{motion.Count+1:00}.png";
                            camera.Fabric(Path.Combine(dir,file),cfg.motionView,target,garment,skin);
                            motion.Add(file+"\t"+variant+" · "+pose.name);
                        }
                        for (int i=0; i<cfg.views.Length; ++i)
                        {
                            View v=cfg.views[i];
                            if (v.pose!=pose.name) continue;
                            string FileFor(int row,string label)
                            {
                                string name=$"{i+1:00}-{label}.png";
                                if (row>=0) rows[row,i]=name+"\t"+v.name+" · "+label;
                                return Path.Combine(dir,name);
                            }
                            camera.Fabric(FileFor(0,"原材质"),v,target,garment,skin);
                            camera.Depth(FileFor(1,"完整体表"),v,target,skin,true);
                            camera.Depth(FileFor(2,"默认遮挡"),v,target,masked,true);
                            camera.Fabric(FileFor(-1,"衣物单独"),v,target,garment);
                            if (!cover) continue;
                            camera.Depth(FileFor(3,tuck>=0 ? "叠穿内收" : "叠穿原形"),v,cover,tucked,false);
                            camera.Fabric(FileFor(-1,"实际叠穿"),v,tucked,garment,masked,cover,outer);
                        }
                    }
                    finally
                    {
                        foreach (var mesh in baked) Object.DestroyImmediate(mesh);
                    }
                }
                if (motion.Count>0)
                {
                    using (var series=Table(Path.Combine(dir,"motion.tsv"),"file\tlabel"))
                        foreach (string row in motion) series.WriteLine(row);
                }
                using (var board=Table(Path.Combine(dir,"board.tsv"),"file\tlabel"))
                {
                    foreach (var line in rows)
                    {
                        if (line==null) throw new ArgumentException("取景使用了未定义的姿势。");
                        board.WriteLine(line);
                    }
                }
            }
            finally { PrefabUtility.UnloadPrefabContents(instance); }
        }
    }
}
