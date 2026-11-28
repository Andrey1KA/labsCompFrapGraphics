using System;
using OpenTK;
using OpenTK.Graphics.OpenGL;

namespace KompGraficks7
{
    static class Tank
    {
        public static void DrawGround()
        {
            GL.Disable(EnableCap.Texture2D);
            GL.Color3(0.73f, 0.80f, 0.73f);
            GL.Begin(BeginMode.Quads);
            GL.Normal3(0.0f, 1.0f, 0.0f);
            GL.Vertex3(-16.0f, 0.0f, -16.0f);
            GL.Vertex3(16.0f, 0.0f, -16.0f);
            GL.Vertex3(16.0f, 0.0f, 16.0f);
            GL.Vertex3(-16.0f, 0.0f, 16.0f);
            GL.End();
            GL.Enable(EnableCap.Texture2D);
            GL.Color3(1.0f, 1.0f, 1.0f);
        }

        public static void Draw(int camo, int metal, int track)
        {
            DrawWheels(track);
            DrawTracks(track);
            DrawHull(camo);
            DrawTurret(camo, metal);
            DrawMarking();
        }

        static void DrawTracks(int track)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                float z = side * 1.52f;
                Box(new Vector3(0.05f, 0.08f, z), 7.15f, 0.14f, 0.34f, track, 10.0f, 1.0f);
                Box(new Vector3(0.05f, 0.70f, z), 6.7f, 0.12f, 0.34f, track, 10.0f, 1.0f);
                Box(new Vector3(3.45f, 0.40f, z), 0.22f, 0.58f, 0.34f, track, 1.0f, 1.0f);
                Box(new Vector3(-3.45f, 0.42f, z), 0.24f, 0.64f, 0.34f, track, 1.0f, 1.0f);
            }
        }

        static void DrawWheels(int track)
        {
            float[] xs = { -2.40f, -1.60f, -0.80f, 0.0f, 0.80f, 1.60f, 2.40f };
            for (int side = -1; side <= 1; side += 2)
            {
                float z = side * 1.52f;
                for (int i = 0; i < xs.Length; i++)
                {
                    Wheel(xs[i], 0.38f, z, 0.33f, track, side);
                }
                Wheel(3.22f, 0.40f, z, 0.24f, track, side);
                Wheel(-3.22f, 0.46f, z, 0.30f, track, side);
            }
        }

        static void Wheel(float x, float y, float z, float radius, int track, int side)
        {
            Vector3 inner = new Vector3(x, y, z - side * 0.02f);
            Vector3 outer = new Vector3(x, y, z + side * 0.22f);
            Cylinder(inner, outer, radius, radius, 20, track, 1.0f);
        }

        static void DrawHull(int camo)
        {
            Box(new Vector3(-0.85f, 0.96f, 0.0f), 5.10f, 0.64f, 2.40f, camo, 1.0f, 1.0f);
            Box(new Vector3(-2.55f, 1.38f, 0.0f), 1.70f, 0.28f, 2.20f, camo, 1.0f, 1.0f);

            for (int side = -1; side <= 1; side += 2)
            {
                Box(new Vector3(0.15f, 0.78f, side * 1.78f), 5.90f, 0.62f, 0.08f, camo, 1.0f, 1.0f);
            }

            Vector3 noseL = new Vector3(3.75f, 0.58f, -0.90f);
            Vector3 noseR = new Vector3(3.75f, 0.58f, 0.90f);
            Vector3 topL = new Vector3(1.70f, 1.28f, -1.20f);
            Vector3 topR = new Vector3(1.70f, 1.28f, 1.20f);
            Vector3 lowL = new Vector3(1.70f, 0.64f, -1.20f);
            Vector3 lowR = new Vector3(1.70f, 0.64f, 1.20f);
            Quad(camo, noseL, topL, topR, noseR, 1.0f, 1.0f);
            Quad(camo, noseL, lowL, topL, new Vector3(3.75f, 0.72f, -0.90f), 1.0f, 1.0f);
            Quad(camo, noseR, new Vector3(3.75f, 0.72f, 0.90f), topR, lowR, 1.0f, 1.0f);
            Quad(camo, lowL, lowR, noseR, noseL, 1.0f, 1.0f);

            GL.Disable(EnableCap.Texture2D);
            GL.Color3(0.16f, 0.17f, 0.14f);
            GL.Normal3(0.0f, 1.0f, 0.0f);
            GL.Begin(BeginMode.Quads);
            GL.Vertex3(-3.25f, 1.53f, -0.55f);
            GL.Vertex3(-2.35f, 1.53f, -0.55f);
            GL.Vertex3(-2.35f, 1.53f, 0.55f);
            GL.Vertex3(-3.25f, 1.53f, 0.55f);
            GL.Vertex3(-2.15f, 1.53f, -0.45f);
            GL.Vertex3(-1.75f, 1.53f, -0.45f);
            GL.Vertex3(-1.75f, 1.53f, 0.45f);
            GL.Vertex3(-2.15f, 1.53f, 0.45f);
            GL.End();
            GL.Color3(1.0f, 1.0f, 1.0f);
            GL.Enable(EnableCap.Texture2D);
        }

        static void DrawTurret(int camo, int metal)
        {
            float yb = 1.26f;
            float yt = 2.02f;
            Vector3 b0 = new Vector3(-0.85f, yb, -0.95f);
            Vector3 b1 = new Vector3(1.25f, yb, -0.95f);
            Vector3 b2 = new Vector3(1.25f, yb, 0.95f);
            Vector3 b3 = new Vector3(-0.85f, yb, 0.95f);
            Vector3 t0 = new Vector3(-0.30f, yt, -0.52f);
            Vector3 t1 = new Vector3(0.62f, yt, -0.52f);
            Vector3 t2 = new Vector3(0.62f, yt, 0.52f);
            Vector3 t3 = new Vector3(-0.30f, yt, 0.52f);
            Quad(camo, t0, t1, t2, t3, 1.0f, 1.0f);
            Quad(camo, b1, b2, t2, t1, 1.0f, 1.0f);
            Quad(camo, b3, b0, t0, t3, 1.0f, 1.0f);
            Quad(camo, b2, b3, t3, t2, 1.0f, 1.0f);
            Quad(camo, b0, b1, t1, t0, 1.0f, 1.0f);

            Box(new Vector3(1.15f, 1.58f, 0.0f), 0.40f, 0.32f, 0.40f, camo, 1.0f, 1.0f);
            Cylinder(new Vector3(1.05f, 1.58f, 0.0f), new Vector3(5.45f, 1.58f, 0.0f), 0.075f, 0.075f, 16, camo, 1.0f);
            Cylinder(new Vector3(5.45f, 1.58f, 0.0f), new Vector3(5.72f, 1.58f, 0.0f), 0.10f, 0.10f, 16, metal, 1.0f);

            Cylinder(new Vector3(0.05f, 2.02f, 0.22f), new Vector3(0.05f, 2.36f, 0.22f), 0.11f, 0.11f, 14, camo, 1.0f);
            Box(new Vector3(0.48f, 2.10f, -0.18f), 0.28f, 0.16f, 0.22f, camo, 1.0f, 1.0f);
            Cylinder(new Vector3(-0.55f, 1.95f, 0.48f), new Vector3(-0.55f, 2.85f, 0.48f), 0.02f, 0.02f, 8, camo, 1.0f);
            Cylinder(new Vector3(-0.55f, 1.95f, -0.48f), new Vector3(-0.55f, 2.70f, -0.48f), 0.02f, 0.02f, 8, camo, 1.0f);
        }

        static void DrawMarking()
        {
            GL.Disable(EnableCap.Texture2D);
            GL.Color3(0.86f, 0.32f, 0.10f);
            for (int side = -1; side <= 1; side += 2)
            {
                float z = side * 1.84f;
                float nz = side;
                Stripe(0.55f, 2.55f, 0.70f, z, nz);
                Stripe(0.55f, 2.55f, 0.86f, z, nz);
                Star(1.55f, 0.78f, z + side * 0.01f, 0.28f, nz);
            }
            GL.Color3(1.0f, 1.0f, 1.0f);
            GL.Enable(EnableCap.Texture2D);
        }

        static void Stripe(float x0, float x1, float y, float z, float nz)
        {
            float h = 0.045f;
            GL.Begin(BeginMode.Quads);
            GL.Normal3(0.0f, 0.0f, nz);
            GL.Vertex3(x0, y - h, z);
            GL.Vertex3(x1, y - h, z);
            GL.Vertex3(x1, y + h, z);
            GL.Vertex3(x0, y + h, z);
            GL.End();
        }

        static void Star(float cx, float cy, float z, float outer, float nz)
        {
            float inner = outer * 0.40f;
            GL.Color3(0.75f, 0.08f, 0.08f);
            GL.Begin(BeginMode.TriangleFan);
            GL.Normal3(0.0f, 0.0f, nz);
            GL.Vertex3(cx, cy, z);
            for (int i = 0; i <= 10; i++)
            {
                double ang = -Math.PI / 2.0 + i * Math.PI / 5.0;
                float r = (i % 2 == 0) ? outer : inner;
                GL.Vertex3(cx + r * (float)Math.Cos(ang), cy + r * (float)Math.Sin(ang), z);
            }
            GL.End();
            GL.Color3(0.86f, 0.32f, 0.10f);
        }

        static void Bind(int tex)
        {
            if (tex == 0)
            {
                GL.Disable(EnableCap.Texture2D);
                return;
            }
            GL.Enable(EnableCap.Texture2D);
            GL.BindTexture(TextureTarget.Texture2D, tex);
            GL.Color3(1.0f, 1.0f, 1.0f);
        }

        static void Quad(int tex, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float ru, float rv)
        {
            Vector3 n = Vector3.Cross(b - a, c - a);
            float len = n.Length;
            if (len > 0.00001f)
            {
                n = Vector3.Normalize(n);
            }
            Bind(tex);
            GL.Begin(BeginMode.Quads);
            GL.Normal3(n.X, n.Y, n.Z);
            GL.TexCoord2(0.0f, 0.0f);
            GL.Vertex3(a);
            GL.TexCoord2(ru, 0.0f);
            GL.Vertex3(b);
            GL.TexCoord2(ru, rv);
            GL.Vertex3(c);
            GL.TexCoord2(0.0f, rv);
            GL.Vertex3(d);
            GL.End();
        }

        static void Box(Vector3 c, float sx, float sy, float sz, int tex, float ru, float rv)
        {
            float x0 = c.X - sx * 0.5f;
            float x1 = c.X + sx * 0.5f;
            float y0 = c.Y - sy * 0.5f;
            float y1 = c.Y + sy * 0.5f;
            float z0 = c.Z - sz * 0.5f;
            float z1 = c.Z + sz * 0.5f;
            Vector3 x0y0z0 = new Vector3(x0, y0, z0);
            Vector3 x1y0z0 = new Vector3(x1, y0, z0);
            Vector3 x0y1z0 = new Vector3(x0, y1, z0);
            Vector3 x1y1z0 = new Vector3(x1, y1, z0);
            Vector3 x0y0z1 = new Vector3(x0, y0, z1);
            Vector3 x1y0z1 = new Vector3(x1, y0, z1);
            Vector3 x0y1z1 = new Vector3(x0, y1, z1);
            Vector3 x1y1z1 = new Vector3(x1, y1, z1);
            Quad(tex, x1y0z0, x1y0z1, x1y1z1, x1y1z0, 1.0f, rv);
            Quad(tex, x0y0z1, x0y0z0, x0y1z0, x0y1z1, 1.0f, rv);
            Quad(tex, x0y1z0, x1y1z0, x1y1z1, x0y1z1, ru, rv);
            Quad(tex, x0y0z1, x1y0z1, x1y0z0, x0y0z0, ru, rv);
            Quad(tex, x0y0z1, x1y0z1, x1y1z1, x0y1z1, ru, rv);
            Quad(tex, x1y0z0, x0y0z0, x0y1z0, x1y1z0, ru, rv);
        }

        static void Cylinder(Vector3 a, Vector3 b, float ra, float rb, int n, int tex, float rep)
        {
            Vector3 axis = b - a;
            float length = axis.Length;
            if (length < 0.00001f)
            {
                return;
            }
            axis = Vector3.Normalize(axis);
            Vector3 helper = Math.Abs(axis.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitX;
            Vector3 u = Vector3.Normalize(Vector3.Cross(helper, axis));
            Vector3 v = Vector3.Cross(axis, u);
            Bind(tex);
            for (int i = 0; i < n; i++)
            {
                int j = i + 1;
                double a0 = 2.0 * Math.PI * i / n;
                double a1 = 2.0 * Math.PI * j / n;
                Vector3 d0 = u * (float)Math.Cos(a0) + v * (float)Math.Sin(a0);
                Vector3 d1 = u * (float)Math.Cos(a1) + v * (float)Math.Sin(a1);
                Vector3 p0 = a + d0 * ra;
                Vector3 p1 = a + d1 * ra;
                Vector3 q1 = b + d1 * rb;
                Vector3 q0 = b + d0 * rb;
                Vector3 side = Vector3.Cross(p1 - p0, (rb < 0.001f ? b : q0) - p0);
                if (side.Length > 0.00001f)
                {
                    side = Vector3.Normalize(side);
                }
                GL.Begin(rb < 0.001f ? BeginMode.Triangles : BeginMode.Quads);
                GL.Normal3(side.X, side.Y, side.Z);
                GL.TexCoord2(rep * i / n, 0.0f);
                GL.Vertex3(p0);
                GL.TexCoord2(rep * j / n, 0.0f);
                GL.Vertex3(p1);
                if (rb < 0.001f)
                {
                    GL.TexCoord2(rep * (i + 0.5f) / n, 1.0f);
                    GL.Vertex3(b);
                }
                else
                {
                    GL.TexCoord2(rep * j / n, 1.0f);
                    GL.Vertex3(q1);
                    GL.TexCoord2(rep * i / n, 1.0f);
                    GL.Vertex3(q0);
                }
                GL.End();
            }
            if (ra > 0.001f)
            {
                Cap(a, axis * -1.0f, u, v, ra, n, tex);
            }
            if (rb > 0.001f)
            {
                Cap(b, axis, u, v, rb, n, tex);
            }
        }

        static void Cap(Vector3 center, Vector3 normal, Vector3 u, Vector3 v, float radius, int n, int tex)
        {
            Bind(tex);
            GL.Begin(BeginMode.Polygon);
            GL.Normal3(normal.X, normal.Y, normal.Z);
            for (int i = 0; i < n; i++)
            {
                double ang = 2.0 * Math.PI * i / n;
                float c = (float)Math.Cos(ang);
                float s = (float)Math.Sin(ang);
                GL.TexCoord2(0.5f + 0.5f * c, 0.5f + 0.5f * s);
                GL.Vertex3(center + (u * c + v * s) * radius);
            }
            GL.End();
        }

        static void Sphere(Vector3 center, float radius, int nx, int ny, int tex, bool upper)
        {
            Bind(tex);
            int iy1 = upper ? ny / 2 : ny;
            for (int iy = 0; iy < iy1; iy++)
            {
                GL.Begin(BeginMode.QuadStrip);
                for (int ix = 0; ix <= nx; ix++)
                {
                    SphereVertex(center, radius, nx, ny, ix, iy);
                    SphereVertex(center, radius, nx, ny, ix, iy + 1);
                }
                GL.End();
            }
        }

        static void SphereVertex(Vector3 center, float radius, int nx, int ny, int ix, int iy)
        {
            double sinT = Math.Sin(iy * Math.PI / ny);
            double cosT = Math.Cos(iy * Math.PI / ny);
            double cosP = Math.Cos(2.0 * ix * Math.PI / nx);
            double sinP = Math.Sin(2.0 * ix * Math.PI / nx);
            float x = (float)(radius * sinT * cosP);
            float z = (float)(radius * sinT * sinP);
            float y = (float)(radius * cosT);
            GL.Normal3(x, y, z);
            GL.TexCoord2((double)ix / nx, (double)iy / ny);
            GL.Vertex3(center.X + x, center.Y + y, center.Z + z);
        }
    }
}
