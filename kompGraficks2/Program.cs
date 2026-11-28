using System;
using OpenTK;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;

namespace KompGraficks2
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            using (Game game = new Game())
            {
                game.Run(30.0);
            }
        }
    }

    class Game : GameWindow
    {
        const float PlaneZ = 4.0f;

        Vector3 centre = new Vector3(-0.55f, 0.0f, PlaneZ);
        int znak = 1;
        float angle;
        float scale = 1.0f;

        public Game()
            : base(800, 600, OpenTK.Graphics.GraphicsMode.Default, "Лабораторная 2")
        {
            VSync = VSyncMode.On;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            GL.ClearColor(0.1f, 0.2f, 0.5f, 0.0f);
            GL.Enable(EnableCap.DepthTest);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            GL.Viewport(0, 0, Width, Height);
            float aspect = Height == 0 ? 1.0f : Width / (float)Height;
            Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(
                (float)Math.PI / 4.0f, aspect, 1.0f, 64.0f);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref projection);
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);
            if (OpenTK.Input.Keyboard.GetState().IsKeyDown(Key.Escape))
            {
                Exit();
            }

            float dx = 0.35f * (float)e.Time;
            centre.X += dx * znak;
            if (centre.X < -0.55f || centre.X > 0.55f)
            {
                if (centre.X < -0.55f)
                {
                    centre.X = -0.55f;
                }
                if (centre.X > 0.55f)
                {
                    centre.X = 0.55f;
                }
                znak = -znak;
            }

            centre.Y = Fun(centre.X);
            centre.Z = PlaneZ;
            angle += 45.0f * (float)e.Time;
            scale = 0.75f + 0.2f * (float)Math.Sin(angle * Math.PI / 180.0);
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            Matrix4 modelview = Matrix4.LookAt(Vector3.Zero, Vector3.UnitZ, Vector3.UnitY);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref modelview);

            DrawTriangle();
            DrawSquare();
            DrawStaticPolygon();
            DrawCircle();
            DrawMovingPolygon();

            SwapBuffers();
        }

        protected override void OnKeyDown(KeyboardKeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Key == Key.Escape)
            {
                Exit();
            }
        }

        static float Fun(float x)
        {
            return x * x;
        }

        void DrawTre(Vector3[] p, Vector3[] clr, int n, BeginMode bm)
        {
            GL.Begin(bm);
            for (int i = 0; i < n; i++)
            {
                GL.Color3(clr[i]);
                GL.Vertex3(p[i]);
            }
            GL.End();
        }

        void DrawPolygon(Vector3 center, float radius, Vector3[] clr, int n, BeginMode bm)
        {
            Vector3[] p = new Vector3[n];
            Vector3[] colors = new Vector3[n];
            double baseAngle = 2.0 * Math.PI / n;

            for (int i = 0; i < n; i++)
            {
                double a = baseAngle * i + Math.PI / 2.0;
                p[i] = new Vector3(
                    center.X + radius * (float)Math.Cos(a),
                    center.Y + radius * (float)Math.Sin(a),
                    center.Z);
                if (clr.Length == 1)
                {
                    colors[i] = clr[0];
                }
                else
                {
                    colors[i] = clr[i % clr.Length];
                }
            }

            DrawTre(p, colors, n, bm);
        }

        void DrawTriangle()
        {
            int n = 3;
            Vector3[] clr = new Vector3[n];
            clr[0] = new Vector3(1.0f, 1.0f, 0.0f);
            clr[1] = new Vector3(1.0f, 0.0f, 0.0f);
            clr[2] = new Vector3(0.2f, 0.9f, 1.0f);

            Vector3[] p = new Vector3[n];
            float z = PlaneZ;
            float x = -1.7f;
            float y = 1.35f;
            float s = 0.22f;
            p[0] = new Vector3(x - s, y - s, z);
            p[1] = new Vector3(x + s, y - s, z);
            p[2] = new Vector3(x, y + s, z);
            DrawTre(p, clr, n, BeginMode.Triangles);
        }

        void DrawSquare()
        {
            int n = 4;
            Vector3[] clr = new Vector3[n];
            clr[0] = new Vector3(1.0f, 0.4f, 0.1f);
            clr[1] = new Vector3(1.0f, 0.7f, 0.2f);
            clr[2] = new Vector3(1.0f, 0.9f, 0.4f);
            clr[3] = new Vector3(0.9f, 0.3f, 0.1f);

            Vector3[] p = new Vector3[n];
            float z = PlaneZ;
            float x = 1.7f;
            float y = 1.35f;
            float h = 0.22f;
            p[0] = new Vector3(x - h, y - h, z);
            p[1] = new Vector3(x + h, y - h, z);
            p[2] = new Vector3(x + h, y + h, z);
            p[3] = new Vector3(x - h, y + h, z);
            DrawTre(p, clr, n, BeginMode.Polygon);
        }

        void DrawStaticPolygon()
        {
            Vector3[] clr = new Vector3[5];
            clr[0] = new Vector3(0.4f, 1.0f, 0.4f);
            clr[1] = new Vector3(0.1f, 0.8f, 0.3f);
            clr[2] = new Vector3(0.6f, 1.0f, 0.7f);
            clr[3] = new Vector3(0.0f, 0.6f, 0.3f);
            clr[4] = new Vector3(0.8f, 1.0f, 0.4f);
            DrawPolygon(new Vector3(-1.7f, -1.15f, PlaneZ), 0.32f, clr, 5, BeginMode.Polygon);
        }

        void DrawCircle()
        {
            Vector3[] clr = new Vector3[1];
            clr[0] = new Vector3(0.75f, 0.9f, 1.0f);
            DrawPolygon(new Vector3(1.7f, -1.15f, PlaneZ), 0.32f, clr, 50, BeginMode.Polygon);
        }

        void DrawMovingPolygon()
        {
            Vector3 pivot = new Vector3(centre.X + 0.34f, centre.Y, centre.Z);
            Vector3[] clr = new Vector3[1];
            clr[0] = new Vector3(1.0f, 0.85f, 0.15f);

            GL.PushMatrix();
            GL.Translate(pivot);
            GL.Rotate(angle, 0.0f, 0.0f, 1.0f);
            GL.Translate(centre.X - pivot.X, centre.Y - pivot.Y, centre.Z - pivot.Z);
            GL.Scale(scale, scale, 1.0f);
            DrawPolygon(Vector3.Zero, 0.16f, clr, 6, BeginMode.Polygon);
            GL.PopMatrix();
        }
    }
}
