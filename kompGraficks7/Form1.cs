using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OpenTK;
using OpenTK.Graphics.OpenGL;

namespace KompGraficks7
{
    public partial class Form1 : Form
    {
        GLControl gl;
        TrackBar barX;
        TrackBar barY;
        TrackBar barZ;
        Label angles;
        int camo;
        int metal;
        int track;
        bool ready;

        public Form1()
        {
            InitializeComponent();
            Text = "Лабораторная 7";
            ClientSize = new Size(1180, 760);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 640);

            gl = new GLControl();
            gl.Dock = DockStyle.Fill;
            gl.Load += Gl_Load;
            gl.Paint += Gl_Paint;
            gl.Resize += delegate { gl.Invalidate(); };

            Panel panel = new Panel();
            panel.Dock = DockStyle.Bottom;
            panel.Height = 96;

            angles = new Label();
            angles.AutoSize = true;
            angles.Location = new Point(16, 8);

            barX = MakeBar(panel, "Поворот X", 16, 12);
            barY = MakeBar(panel, "Поворот Y", 400, 58);
            barZ = MakeBar(panel, "Поворот Z", 784, 0);
            panel.Controls.Add(angles);
            ShowAngles();

            Controls.Add(gl);
            Controls.Add(panel);
        }

        TrackBar MakeBar(Panel panel, string title, int x, int value)
        {
            Label caption = new Label();
            caption.AutoSize = true;
            caption.Text = title;
            caption.Location = new Point(x, 28);
            panel.Controls.Add(caption);

            TrackBar bar = new TrackBar();
            bar.Minimum = 0;
            bar.Maximum = 360;
            bar.TickFrequency = 45;
            bar.Value = value;
            bar.Location = new Point(x + 70, 24);
            bar.Size = new Size(230, 45);
            bar.ValueChanged += delegate
            {
                ShowAngles();
                if (gl != null)
                {
                    gl.Invalidate();
                }
            };
            panel.Controls.Add(bar);
            return bar;
        }

        void ShowAngles()
        {
            angles.Text = "X: " + barX.Value + "°    Y: " + barY.Value + "°    Z: " + barZ.Value + "°";
        }

        void Gl_Load(object sender, EventArgs e)
        {
            gl.MakeCurrent();
            GL.ClearColor(0.76f, 0.84f, 0.76f, 1.0f);
            GL.Enable(EnableCap.DepthTest);
            GL.Enable(EnableCap.Texture2D);
            GL.Enable(EnableCap.Lighting);
            GL.Enable(EnableCap.Light0);
            GL.Enable(EnableCap.ColorMaterial);
            GL.Enable(EnableCap.Normalize);
            GL.ColorMaterial(MaterialFace.FrontAndBack, ColorMaterialParameter.AmbientAndDiffuse);
            GL.LightModel(LightModelParameter.LightModelTwoSide, 1);
            float[] ambient = { 0.45f, 0.45f, 0.45f, 1.0f };
            float[] diffuse = { 0.90f, 0.90f, 0.90f, 1.0f };
            GL.Light(LightName.Light0, LightParameter.Ambient, ambient);
            GL.Light(LightName.Light0, LightParameter.Diffuse, diffuse);

            try
            {
                string dir = Application.StartupPath;
                camo = TextureLoader.LoadTexture(Path.Combine(dir, "camouflage.jpg"));
                metal = TextureLoader.LoadTexture(Path.Combine(dir, "metal.jpg"));
                track = TextureLoader.LoadTexture(Path.Combine(dir, "track.jpg"));
                ready = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Внимание!");
            }
            gl.Invalidate();
        }

        void Gl_Paint(object sender, PaintEventArgs e)
        {
            if (!ready || gl.Width <= 0 || gl.Height <= 0)
            {
                return;
            }
            gl.MakeCurrent();
            GL.Viewport(0, 0, gl.Width, gl.Height);
            float aspect = gl.Width / (float)gl.Height;
            Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView((float)Math.PI / 4.0f, aspect, 0.1f, 100.0f);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref projection);

            Matrix4 view = Matrix4.LookAt(new Vector3(11.0f, 4.6f, 13.0f), new Vector3(0.4f, 1.05f, 0.0f), Vector3.UnitY);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref view);
            float[] light = { 8.0f, 12.0f, 6.0f, 1.0f };
            GL.Light(LightName.Light0, LightParameter.Position, light);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            Tank.DrawGround();

            GL.PushMatrix();
            GL.Rotate(barX.Value, 1.0f, 0.0f, 0.0f);
            GL.Rotate(barY.Value, 0.0f, 1.0f, 0.0f);
            GL.Rotate(barZ.Value, 0.0f, 0.0f, 1.0f);
            Tank.Draw(camo, metal, track);
            GL.PopMatrix();

            gl.SwapBuffers();
        }
    }
}
