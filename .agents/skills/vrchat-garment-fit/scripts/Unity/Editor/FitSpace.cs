using System;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace GarmentFit
{
    internal static class FitSpace
    {
        // BakeMesh(false) 在这里已带骨架缩放。只恢复渲染器的位置和朝向，再转回根局部米。
        // 顶点与摄影网格共用此转换。摄影用 MeshFilter 的 Transform 保持单位矩阵。
        internal static Mesh Bake(Transform root, SkinnedMeshRenderer renderer)
        {
            var mesh = new Mesh { name = renderer.name + " · 截帧" };
            try
            {
                renderer.BakeMesh(mesh, false);
                Transform src = renderer.transform;
                Matrix4x4 toRoot = root.worldToLocalMatrix *
                    Matrix4x4.TRS(src.position, src.rotation, Vector3.one);
                var positions = mesh.vertices;
                for (int i = 0; i < positions.Length; i++)
                    positions[i] = toRoot.MultiplyPoint3x4(positions[i]);
                mesh.vertices = positions;

                var normals = mesh.normals;
                var normalMatrix = toRoot.inverse.transpose;
                for (int i = 0; i < normals.Length; i++)
                    normals[i] = normalMatrix.MultiplyVector(normals[i]).normalized;
                if (normals.Length != 0) mesh.normals = normals;

                var tangents = mesh.tangents;
                float sign = toRoot.determinant < 0 ? -1 : 1;
                for (int i = 0; i < tangents.Length; i++)
                {
                    var t = toRoot.MultiplyVector((Vector3)tangents[i]).normalized;
                    tangents[i] = new Vector4(t.x,t.y,t.z,tangents[i].w * sign);
                }
                if (tangents.Length != 0) mesh.tangents = tangents;
                mesh.RecalculateBounds();
                return mesh;
            }
            catch
            {
                UnityEngine.Object.DestroyImmediate(mesh);
                throw;
            }
        }
    }

    internal static class FitSections
    {
        internal const string Header = "variant\tpose\tsurface\taxis\tplane_mm\ta0_mm\tb0_mm\ta1_mm\tb1_mm";
        static string Mm(float x) => x.ToString("0.######", CultureInfo.InvariantCulture);

        // 半开区间避免切到共享顶点时产生多余交点。共面三角形不填色。
        static void Intersect(Vector3 a, Vector3 b, int axis, float level, Vector3[] hits, ref int count)
        {
            if ((a[axis] < level) == (b[axis] < level)) return;
            hits[count++] = Vector3.LerpUnclamped(a, b, (level-a[axis])/(b[axis]-a[axis]));
        }

        // 在线段上裁剪，不能因为端点都落在窗口外就删掉跨过窗口的线段。
        static bool Crop(ref Vector3 a, ref Vector3 b, Vector3 min, Vector3 max)
        {
            float low = 0, high = 1;
            var delta = b - a;
            for (int axis = 0; axis < 3; axis++)
            {
                if (Mathf.Abs(delta[axis]) < 1e-6f)
                {
                    if (a[axis] < min[axis] || a[axis] > max[axis]) return false;
                    continue;
                }
                float x = (min[axis] - a[axis]) / delta[axis];
                float y = (max[axis] - a[axis]) / delta[axis];
                low = Mathf.Max(low, Mathf.Min(x,y));
                high = Mathf.Min(high, Mathf.Max(x,y));
                if (high <= low) return false;
            }
            b = a + delta*high;
            a += delta*low;
            return (a-b).sqrMagnitude > 1e-10f;
        }

        internal static void Write(TextWriter writer, FitProfile cfg, Mesh mesh, string variant,
                                   string pose, string surface)
        {
            if (!mesh) return;
            var pts = mesh.vertices;
            for (int i=0; i<pts.Length; i++) pts[i] *= 1000f;
            var faces = mesh.triangles;
            var hits = new Vector3[2];
            foreach (var cut in cfg.sections)
            {
                int axis = Array.IndexOf(new[]{"X","Y","Z"},cut.axis);
                if (axis < 0) throw new ArgumentException("切面轴请填 X、Y 或 Z");
                int u = axis == 0 ? 2 : 0;
                int v = axis == 1 ? 2 : 1;
                foreach (float level in cut.planesMm)
                {
                    string prefix = string.Join("\t",variant,pose,surface,cut.axis,Mm(level));
                    for (int n=0; n<faces.Length; n+=3)
                    {
                        var a=pts[faces[n]];
                        var b=pts[faces[n+1]];
                        var c=pts[faces[n+2]];
                        int count=0;
                        Intersect(a,b,axis,level,hits,ref count);
                        Intersect(b,c,axis,level,hits,ref count);
                        Intersect(c,a,axis,level,hits,ref count);
                        if (count!=2) continue;
                        var p=hits[0];
                        var q=hits[1];
                        p[axis]=q[axis]=level;
                        if (!Crop(ref p,ref q,cfg.minMm,cfg.maxMm)) continue;
                        writer.WriteLine(string.Join("\t",prefix,Mm(p[u]),Mm(p[v]),Mm(q[u]),Mm(q[v])));
                    }
                }
            }
        }
    }
}
