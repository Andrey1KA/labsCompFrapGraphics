using System;
using System.Drawing;
using OpenTK;
using OpenTK.Graphics.OpenGL;

namespace KompGraficks6
{
    static class Figures
    {
        public static void DrawParal(Vector3 start, float lx, float ly, float lz, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            Vector3 p0 = new Vector3(0, 0, 0);
            Vector3 p1 = new Vector3(lx, 0, 0);
            Vector3 p2 = new Vector3(lx, ly, 0);
            Vector3 p3 = new Vector3(0, ly, 0);
            Vector3 p4 = new Vector3(0, 0, lz);
            Vector3 p5 = new Vector3(lx, 0, lz);
            Vector3 p6 = new Vector3(lx, ly, lz);
            Vector3 p7 = new Vector3(0, ly, lz);
            Face(bm, clr, 0.55f, p0, p1, p2, p3);
            Face(bm, clr, 1.00f, p4, p7, p6, p5);
            Face(bm, clr, 0.75f, p0, p4, p5, p1);
            Face(bm, clr, 0.90f, p3, p2, p6, p7);
            Face(bm, clr, 0.65f, p0, p3, p7, p4);
            Face(bm, clr, 0.80f, p1, p5, p6, p2);
            GL.PopMatrix();
        }

        public static void DrawPyramid(Vector3 start, float lx, float lz, float height, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            Vector3 a = new Vector3(0, 0, 0);
            Vector3 b = new Vector3(lx, 0, 0);
            Vector3 c = new Vector3(lx, 0, lz);
            Vector3 d = new Vector3(0, 0, lz);
            Vector3 top = new Vector3(lx / 2.0f, height, lz / 2.0f);
            Face(bm, clr, 0.60f, a, b, c, d);
            Face(bm, clr, 1.00f, a, b, top);
            Face(bm, clr, 0.80f, b, c, top);
            Face(bm, clr, 0.70f, c, d, top);
            Face(bm, clr, 0.90f, d, a, top);
            GL.PopMatrix();
        }

        public static void DrawFrustum(Vector3 start, float lx0, float lz0, float lx1, float lz1, float height, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            Vector3 a = new Vector3(0, 0, 0);
            Vector3 b = new Vector3(lx0, 0, 0);
            Vector3 c = new Vector3(lx0, 0, lz0);
            Vector3 d = new Vector3(0, 0, lz0);
            float ox = (lx0 - lx1) / 2.0f;
            float oz = (lz0 - lz1) / 2.0f;
            Vector3 e = new Vector3(ox, height, oz);
            Vector3 f = new Vector3(ox + lx1, height, oz);
            Vector3 g = new Vector3(ox + lx1, height, oz + lz1);
            Vector3 h = new Vector3(ox, height, oz + lz1);
            Face(bm, clr, 0.55f, a, b, c, d);
            Face(bm, clr, 1.00f, e, h, g, f);
            Face(bm, clr, 0.85f, a, b, f, e);
            Face(bm, clr, 0.70f, b, c, g, f);
            Face(bm, clr, 0.78f, c, d, h, g);
            Face(bm, clr, 0.92f, d, a, e, h);
            GL.PopMatrix();
        }

        public static void DrawTetra(Vector3 start, float size, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            float s = size / (float)Math.Sqrt(2.0);
            Vector3 a = new Vector3(s, s, s);
            Vector3 b = new Vector3(s, -s, -s);
            Vector3 c = new Vector3(-s, s, -s);
            Vector3 d = new Vector3(-s, -s, s);
            Face(bm, clr, 1.00f, a, b, c);
            Face(bm, clr, 0.75f, a, d, b);
            Face(bm, clr, 0.60f, a, c, d);
            Face(bm, clr, 0.85f, b, d, c);
            GL.PopMatrix();
        }

        public static void DrawCylinder(Vector3 start, float rBottom, float rTop, float height, int n, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            Vector3[] bottom = Ring(rBottom, 0.0f, n);
            Vector3[] top = Ring(rTop, height, n);
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                float shade = 0.55f + 0.45f * (float)Math.Abs(Math.Cos(2.0 * Math.PI * i / n));
                Face(bm, clr, shade, bottom[i], bottom[j], top[j], top[i]);
            }
            Face(bm, clr, 0.50f, bottom);
            Face(bm, clr, 1.00f, Reverse(top));
            GL.PopMatrix();
        }

        public static void DrawCone(Vector3 start, float radius, float height, int n, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            Vector3[] bottom = Ring(radius, 0.0f, n);
            Vector3 apex = new Vector3(0.0f, height, 0.0f);
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                float shade = 0.55f + 0.45f * (float)Math.Abs(Math.Cos(2.0 * Math.PI * i / n));
                Face(bm, clr, shade, bottom[i], bottom[j], apex);
            }
            Face(bm, clr, 0.50f, bottom);
            GL.PopMatrix();
        }

        public static void DrawSphere(Vector3 start, float radius, int nu, int nv, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            for (int i = 0; i < nu; i++)
            {
                float u0 = (float)(-Math.PI + 2.0 * Math.PI * i / nu);
                float u1 = (float)(-Math.PI + 2.0 * Math.PI * (i + 1) / nu);
                for (int j = 0; j < nv; j++)
                {
                    float v0 = (float)(-Math.PI / 2.0 + Math.PI * j / nv);
                    float v1 = (float)(-Math.PI / 2.0 + Math.PI * (j + 1) / nv);
                    float shade = 0.45f + 0.55f * (float)((j + 0.5) / nv);
                    Face(bm, clr, shade, SpherePoint(radius, u0, v0), SpherePoint(radius, u1, v0), SpherePoint(radius, u1, v1), SpherePoint(radius, u0, v1));
                }
            }
            GL.PopMatrix();
        }

        public static void DrawTorus(Vector3 start, float major, float minor, int nu, int nv, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            for (int i = 0; i < nu; i++)
            {
                float u0 = (float)(2.0 * Math.PI * i / nu);
                float u1 = (float)(2.0 * Math.PI * (i + 1) / nu);
                for (int j = 0; j < nv; j++)
                {
                    float v0 = (float)(2.0 * Math.PI * j / nv);
                    float v1 = (float)(2.0 * Math.PI * (j + 1) / nv);
                    float shade = 0.45f + 0.55f * (float)Math.Abs(Math.Cos(v0));
                    Face(bm, clr, shade, TorusPoint(major, minor, u0, v0), TorusPoint(major, minor, u1, v0), TorusPoint(major, minor, u1, v1), TorusPoint(major, minor, u0, v1));
                }
            }
            GL.PopMatrix();
        }

        public static void DrawSpring(Vector3 start, float major, float minor, float pitch, float turns, int nu, int nv, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            float length = turns * (float)(2.0 * Math.PI);
            for (int i = 0; i < nu; i++)
            {
                float u0 = length * i / nu;
                float u1 = length * (i + 1) / nu;
                for (int j = 0; j < nv; j++)
                {
                    float v0 = (float)(2.0 * Math.PI * j / nv);
                    float v1 = (float)(2.0 * Math.PI * (j + 1) / nv);
                    float shade = 0.45f + 0.55f * (float)Math.Abs(Math.Cos(v0));
                    Face(bm, clr, shade, SpringPoint(major, minor, pitch, u0, v0), SpringPoint(major, minor, pitch, u1, v0), SpringPoint(major, minor, pitch, u1, v1), SpringPoint(major, minor, pitch, u0, v1));
                }
            }
            GL.PopMatrix();
        }

        static void Place(Vector3 start, float angle)
        {
            GL.Translate(start);
            GL.Rotate(angle, 0.0f, 1.0f, 0.0f);
        }

        static void Face(BeginMode bm, Color clr, float shade, params Vector3[] p)
        {
            if (bm == BeginMode.LineLoop)
            {
                GL.Color3(clr.R / 255.0f, clr.G / 255.0f, clr.B / 255.0f);
            }
            else
            {
                GL.Color3(Math.Min(1.0f, clr.R / 255.0f * shade), Math.Min(1.0f, clr.G / 255.0f * shade), Math.Min(1.0f, clr.B / 255.0f * shade));
            }
            GL.Begin(bm);
            for (int i = 0; i < p.Length; i++)
            {
                GL.Vertex3(p[i]);
            }
            GL.End();
        }

        static Vector3[] Ring(float radius, float y, int n)
        {
            Vector3[] p = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                double a = 2.0 * Math.PI * i / n;
                p[i] = new Vector3(radius * (float)Math.Cos(a), y, radius * (float)Math.Sin(a));
            }
            return p;
        }

        static Vector3[] Reverse(Vector3[] p)
        {
            Vector3[] r = new Vector3[p.Length];
            for (int i = 0; i < p.Length; i++)
            {
                r[i] = p[p.Length - 1 - i];
            }
            return r;
        }

        static Vector3 SpherePoint(float radius, float u, float v)
        {
            return new Vector3(
                radius * (float)(Math.Cos(u) * Math.Cos(v)),
                radius * (float)Math.Sin(v),
                radius * (float)(Math.Sin(u) * Math.Cos(v)));
        }

        static Vector3 TorusPoint(float major, float minor, float u, float v)
        {
            float ring = major + minor * (float)Math.Cos(v);
            return new Vector3(
                ring * (float)Math.Cos(u),
                minor * (float)Math.Sin(v),
                ring * (float)Math.Sin(u));
        }

        static Vector3 SpringPoint(float major, float minor, float pitch, float u, float v)
        {
            float ring = major + minor * (float)Math.Cos(v);
            return new Vector3(
                ring * (float)Math.Cos(u),
                pitch * u + minor * (float)Math.Sin(v),
                ring * (float)Math.Sin(u));
        }
    }
}
