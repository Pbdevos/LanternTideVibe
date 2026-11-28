using System.Collections.Generic;
using UnityEngine;

public static class MeshBuilder {
    // Cone with radius rBottom at y=0 and rTop at y=height. Winding is outward-facing.
    public static Mesh Cone(float rTop, float rBottom, float height, int segments, float angleOffsetDeg = 0f) {
        var verts = new Vector3[segments * 2 + 2];
        var tris = new List<int>();
        float a0 = angleOffsetDeg * Mathf.Deg2Rad;
        for (int i = 0; i < segments; i++) {
            float a = a0 + i * Mathf.PI * 2f / segments;
            float c = Mathf.Cos(a);
            float s = Mathf.Sin(a);
            verts[i] = new Vector3(c * rBottom, 0f, s * rBottom);
            verts[segments + i] = new Vector3(c * rTop, height, s * rTop);
        }
        int bottomCenter = segments * 2;
        int topCenter = segments * 2 + 1;
        verts[bottomCenter] = Vector3.zero;
        verts[topCenter] = new Vector3(0f, height, 0f);
        for (int i = 0; i < segments; i++) {
            int j = (i + 1) % segments;
            tris.Add(i); tris.Add(j); tris.Add(segments + i);
            tris.Add(j); tris.Add(segments + j); tris.Add(segments + i);
            tris.Add(bottomCenter); tris.Add(j); tris.Add(i);
            tris.Add(topCenter); tris.Add(segments + j); tris.Add(segments + i);
        }
        var mesh = new Mesh();
        mesh.vertices = verts;
        mesh.triangles = tris.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    // Square pyramid whose base sides are parallel to the X/Z axes.
    public static Mesh Pyramid(float baseSide, float height) {
        return Cone(0.001f, baseSide * 0.7071f, height, 4, 45f);
    }
}
