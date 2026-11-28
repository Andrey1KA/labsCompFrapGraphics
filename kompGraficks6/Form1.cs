using System;
using System.Drawing;
using System.Windows.Forms;
using OpenTK;
using OpenTK.Graphics.OpenGL;

namespace KompGraficks6
{
    public partial class Form1 : Form
    {
        GLControl gl;
        CheckBox checkLines;
        float yaw = 25.0f;
        bool ready;

        public Form1()
        {
            InitializeComponent();
            Text = "Лабораторная 6";
            ClientSize = new Size(1100, 720);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;

            Panel panel = new Panel();
            panel.Dock = DockStyle.Top;
            panel.Height = 36;

            checkLines = new CheckBox();
            checkLines.Text = "Линии";
            checkLines.AutoSize = true;
            checkLines.Location = new Point(12, 8);
            checkLines.CheckedChanged += delegate { gl.Invalidate(); };

            Label help = new Label();
            help.AutoSize = true;
            help.Location = new Point(110, 10);
            help.Text = "Стрелки влево и вправо вращают сцену. Галочка переключает контур и заливку.";

            panel.Controls.Add(checkLines);
            panel.Controls.Add(help);

            gl = new GLControl();
            gl.Dock = DockStyle.Fill;
            gl.Paint += Gl_Paint;
            gl.Resize += delegate { gl.Invalidate(); };

            Controls.Add(gl);
            Controls.Add(panel);
            KeyDown += Form1_KeyDown;
        }

        void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                yaw -= 8.0f;
            }
            if (e.KeyCode == Keys.Right)
            {
                yaw += 8.0f;
            }
            if (e.KeyCode == Keys.Escape)
            {
                Close();
                return;
            }
            gl.Invalidate();
        }

        BeginMode Mode()
        {
            if (checkLines.Checked)
            {
                return BeginMode.LineLoop;
            }
            return BeginMode.Polygon;
        }

        void Gl_Paint(object sender, PaintEventArgs e)
        {
            if (gl.Width <= 0 || gl.Height <= 0)
            {
                return;
            }
            gl.MakeCurrent();
            if (!ready)
            {
                GL.ClearColor(0.10f, 0.12f, 0.16f, 1.0f);
                GL.Enable(EnableCap.DepthTest);
                GL.LineWidth(1.6f);
                ready = true;
            }

            GL.Viewport(0, 0, gl.Width, gl.Height);
            float aspect = gl.Width / (float)gl.Height;
            Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView((float)Math.PI / 4.0f, aspect, 0.1f, 100.0f);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref projection);

            Matrix4 view = Matrix4.LookAt(new Vector3(11.0f, 9.0f, 16.0f), new Vector3(0.0f, 0.8f, 0.0f), Vector3.UnitY);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref view);
            GL.Rotate(yaw, 0.0f, 1.0f, 0.0f);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            DrawScene(Mode());
            gl.SwapBuffers();
        }

        void DrawScene(BeginMode bm)
        {
            Figures.DrawParal(new Vector3(-6.2f, 0.0f, -4.6f), 1.5f, 1.5f, 1.5f, 20.0f, Color.OrangeRed, bm);
            Figures.DrawParal(new Vector3(-3.2f, 0.0f, -4.6f), 2.2f, 1.1f, 0.8f, 15.0f, Color.DarkOrange, bm);
            Figures.DrawPyramid(new Vector3(-0.2f, 0.0f, -5.2f), 1.8f, 1.8f, 2.0f, 10.0f, Color.Gold, bm);
            Figures.DrawFrustum(new Vector3(3.2f, 0.0f, -5.0f), 1.8f, 1.8f, 0.8f, 0.8f, 1.8f, 25.0f, Color.MediumSeaGreen, bm);

            Figures.DrawTetra(new Vector3(-5.2f, 0.9f, 0.0f), 1.3f, 30.0f, Color.DeepSkyBlue, bm);
            Figures.DrawCylinder(new Vector3(-1.6f, 0.0f, 0.2f), 0.9f, 0.45f, 1.8f, 28, 0.0f, Color.CornflowerBlue, bm);
            Figures.DrawCone(new Vector3(2.2f, 0.0f, 0.2f), 0.9f, 2.0f, 28, 0.0f, Color.MediumPurple, bm);

            Figures.DrawSphere(new Vector3(-5.0f, 0.9f, 4.6f), 0.95f, 24, 16, 0.0f, Color.Tomato, bm);
            Figures.DrawTorus(new Vector3(-1.4f, 0.7f, 4.8f), 0.75f, 0.28f, 28, 14, 18.0f, Color.LightGreen, bm);
            Figures.DrawSpring(new Vector3(3.4f, 0.15f, 4.2f), 0.55f, 0.16f, 0.22f, 3.0f, 48, 12, 0.0f, Color.Khaki, bm);
        }
    }
}
