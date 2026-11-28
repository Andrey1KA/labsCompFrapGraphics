using System;
using OpenTK;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;

namespace KompGraficks4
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
        int depth = 5;

        public Game()
            : base(800, 800, OpenTK.Graphics.GraphicsMode.Default, "Лабораторная 4")
        {
            VSync = VSyncMode.On;
            UpdateTitle();
        }

        void UpdateTitle()
        {
            Title = "Лабораторная 4  n = " + depth;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            GL.ClearColor(1.0f, 1.0f, 1.0f, 1.0f);
            GL.LineWidth(2.0f);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            GL.Viewport(0, 0, Width, Height);
            float aspect = Height == 0 ? 1.0f : Width / (float)Height;
            float half = 1.05f;
            Matrix4 projection;
            if (aspect >= 1.0f)
            {
                projection = Matrix4.CreateOrthographicOffCenter(-half * aspect, half * aspect, -half, half, -1.0f, 1.0f);
            }
            else
            {
                projection = Matrix4.CreateOrthographicOffCenter(-half, half, -half / aspect, half / aspect, -1.0f, 1.0f);
            }
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref projection);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);
            if (OpenTK.Input.Keyboard.GetState().IsKeyDown(Key.Escape))
            {
                Exit();
            }
        }

        protected override void OnKeyDown(KeyboardKeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Key == Key.Escape)
            {
                Exit();
            }
            if ((e.Key == Key.Plus || e.Key == Key.KeypadPlus) && depth < 7)
            {
                depth++;
                UpdateTitle();
            }
            if ((e.Key == Key.Minus || e.Key == Key.KeypadMinus) && depth > 1)
            {
                depth--;
                UpdateTitle();
            }
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            GL.Clear(ClearBufferMask.ColorBufferBit);
            GL.Color3(0.0f, 0.0f, 0.0f);
            GL.Begin(BeginMode.LineStrip);
            Hilbert(-0.9f, -0.9f, 1.8f, 0.0f, 0.0f, 1.8f, depth);
            GL.End();
            SwapBuffers();
        }

        void Hilbert(float x, float y, float xi, float xj, float yi, float yj, int n)
        {
            if (n <= 0)
            {
                GL.Vertex2(x + (xi + yi) / 2.0f, y + (xj + yj) / 2.0f);
            }
            else
            {
                Hilbert(x, y, yi / 2.0f, yj / 2.0f, xi / 2.0f, xj / 2.0f, n - 1);
                Hilbert(x + xi / 2.0f, y + xj / 2.0f, xi / 2.0f, xj / 2.0f, yi / 2.0f, yj / 2.0f, n - 1);
                Hilbert(x + xi / 2.0f + yi / 2.0f, y + xj / 2.0f + yj / 2.0f, xi / 2.0f, xj / 2.0f, yi / 2.0f, yj / 2.0f, n - 1);
                Hilbert(x + xi / 2.0f + yi, y + xj / 2.0f + yj, -yi / 2.0f, -yj / 2.0f, -xi / 2.0f, -xj / 2.0f, n - 1);
            }
        }
    }
}
