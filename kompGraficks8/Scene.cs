using System;
using System.Collections.Generic;

namespace KompGraficks8
{
    class Material
    {
        public Vec Color;
        public double Ka;
        public double Kd;
        public double Ks;
        public double Kr;
        public double Kt;
        public double Phong;
        public double NRefr;
        public bool Checker;

        public Material()
        {
            Color = new Vec(1, 1, 1);
            Ka = 0.12;
            Kd = 0.6;
            Ks = 0.2;
            Kr = 0;
            Kt = 0;
            Phong = 32;
            NRefr = 1;
        }
    }

    class Light
    {
        public Vec Position;
        public Vec Color;
        public double Scale;
    }

    abstract class Solid
    {
        public Material Mat;

        public abstract bool Hit(Ray ray, double minT, double maxT, out double t, out Vec normal);
    }

    struct Ray
    {
        public Vec Org;
        public Vec Dir;

        public Ray(Vec org, Vec dir)
        {
            Org = org;
            Dir = dir;
        }

        public Vec Point(double t)
        {
            return Org + Dir * t;
        }
    }

    class Sphere : Solid
    {
        public Vec Center;
        public double Radius;

        public override bool Hit(Ray ray, double minT, double maxT, out double t, out Vec normal)
        {
            t = 0;
            normal = new Vec(0, 1, 0);
            Vec l = Center - ray.Org;
            double tca = Vec.Dot(l, ray.Dir);
            double d2 = Vec.Dot(l, l) - tca * tca;
            double r2 = Radius * Radius;
            if (d2 > r2)
                return false;
            double thc = Math.Sqrt(r2 - d2);
            double t0 = tca - thc;
            double t1 = tca + thc;
            double hit = t0;
            if (hit < minT)
                hit = t1;
            if (hit < minT || hit > maxT)
                return false;
            t = hit;
            normal = (ray.Point(t) - Center).Normalized();
            return true;
        }
    }

    class Plane : Solid
    {
        public Vec Normal;
        public double D;

        public override bool Hit(Ray ray, double minT, double maxT, out double t, out Vec normal)
        {
            t = 0;
            normal = Normal;
            double vd = Vec.Dot(Normal, ray.Dir);
            if (Math.Abs(vd) < 1e-8)
                return false;
            double dist = -(Vec.Dot(Normal, ray.Org) + D) / vd;
            if (dist < minT || dist > maxT)
                return false;
            t = dist;
            normal = Normal;
            return true;
        }
    }

    class Cylinder : Solid
    {
        public double Cx;
        public double Cz;
        public double Radius;
        public double Y0;
        public double Y1;

        public override bool Hit(Ray ray, double minT, double maxT, out double t, out Vec normal)
        {
            t = 0;
            normal = new Vec(0, 1, 0);
            bool found = false;
            double best = maxT;
            Vec bestN = normal;

            double ox = ray.Org.X - Cx;
            double oz = ray.Org.Z - Cz;
            double dx = ray.Dir.X;
            double dz = ray.Dir.Z;
            double a = dx * dx + dz * dz;
            if (a > 1e-12)
            {
                double b = ox * dx + oz * dz;
                double c = ox * ox + oz * oz - Radius * Radius;
                double disc = b * b - a * c;
                if (disc >= 0)
                {
                    double s = Math.Sqrt(disc);
                    ConsiderSide(ray, (-b - s) / a, minT, ref found, ref best, ref bestN);
                    ConsiderSide(ray, (-b + s) / a, minT, ref found, ref best, ref bestN);
                }
            }

            ConsiderCap(ray, Y1, new Vec(0, 1, 0), minT, ref found, ref best, ref bestN);
            ConsiderCap(ray, Y0, new Vec(0, -1, 0), minT, ref found, ref best, ref bestN);

            if (!found)
                return false;
            t = best;
            normal = bestN;
            return true;
        }

        void ConsiderSide(Ray ray, double dist, double minT, ref bool found, ref double best, ref Vec bestN)
        {
            if (dist < minT || dist >= best)
                return;
            double y = ray.Org.Y + ray.Dir.Y * dist;
            if (y < Y0 || y > Y1)
                return;
            Vec p = ray.Point(dist);
            best = dist;
            bestN = new Vec(p.X - Cx, 0, p.Z - Cz).Normalized();
            found = true;
        }

        void ConsiderCap(Ray ray, double y, Vec n, double minT, ref bool found, ref double best, ref Vec bestN)
        {
            if (Math.Abs(ray.Dir.Y) < 1e-8)
                return;
            double dist = (y - ray.Org.Y) / ray.Dir.Y;
            if (dist < minT || dist >= best)
                return;
            Vec p = ray.Point(dist);
            double dx = p.X - Cx;
            double dz = p.Z - Cz;
            if (dx * dx + dz * dz > Radius * Radius)
                return;
            best = dist;
            bestN = n;
            found = true;
        }
    }

    class Box : Solid
    {
        public Vec Min;
        public Vec Max;

        public override bool Hit(Ray ray, double minT, double maxT, out double t, out Vec normal)
        {
            t = 0;
            normal = new Vec(0, 1, 0);
            double tmin = minT;
            double tmax = maxT;
            int side = 0;
            int sign = 1;

            if (!Slab(ray.Org.X, ray.Dir.X, Min.X, Max.X, 0, ref tmin, ref tmax, ref side, ref sign))
                return false;
            if (!Slab(ray.Org.Y, ray.Dir.Y, Min.Y, Max.Y, 1, ref tmin, ref tmax, ref side, ref sign))
                return false;
            if (!Slab(ray.Org.Z, ray.Dir.Z, Min.Z, Max.Z, 2, ref tmin, ref tmax, ref side, ref sign))
                return false;
            if (tmin > maxT)
                return false;

            t = tmin;
            if (side == 0)
                normal = new Vec(sign, 0, 0);
            else if (side == 1)
                normal = new Vec(0, sign, 0);
            else
                normal = new Vec(0, 0, sign);
            return true;
        }

        static bool Slab(double origin, double dir, double min, double max, int axis, ref double tmin, ref double tmax, ref int side, ref int sign)
        {
            if (Math.Abs(dir) < 1e-12)
                return origin >= min && origin <= max;
            double inv = 1.0 / dir;
            double t0 = (min - origin) * inv;
            double t1 = (max - origin) * inv;
            int s0 = -1;
            if (t0 > t1)
            {
                double tmp = t0;
                t0 = t1;
                t1 = tmp;
                s0 = 1;
            }
            if (t0 > tmin)
            {
                tmin = t0;
                side = axis;
                sign = s0;
            }
            if (t1 < tmax)
                tmax = t1;
            return tmax >= tmin;
        }
    }

    class World
    {
        public List<Solid> Solids = new List<Solid>();
        public List<Light> Lights = new List<Light>();
        public Vec Ambient;
        public Vec Background;
        public Vec Eye;
        public Vec Target;
        public int MaxLevel;
        public double Threshold;
        const double Eps = 0.001;
        const double Air = 1.0;

        public int[] Render(int width, int height)
        {
            int[] pix = new int[width * height];
            Vec forward = (Target - Eye).Normalized();
            Vec right = Vec.Cross(forward, new Vec(0, 1, 0)).Normalized();
            Vec up = Vec.Cross(right, forward);
            double halfH = 0.82;
            double halfW = halfH * width / height;

            for (int y = 0; y < height; y++)
            {
                double sy = (0.5 - (y + 0.5) / height) * 2.0 * halfH;
                int row = y * width;
                for (int x = 0; x < width; x++)
                {
                    double sx = ((x + 0.5) / width - 0.5) * 2.0 * halfW;
                    Vec dir = (forward + right * sx + up * sy).Normalized();
                    Vec color = Trace(new Ray(Eye, dir), Air, 1.0, 0);
                    pix[row + x] = Pack(color);
                }
            }
            return pix;
        }

        Vec Trace(Ray ray, double ior, double weight, int level)
        {
            if (level >= MaxLevel || weight < Threshold)
                return new Vec(0, 0, 0);

            double best = 1e12;
            Solid hit = null;
            Vec normal = new Vec(0, 1, 0);
            for (int i = 0; i < Solids.Count; i++)
            {
                double dist;
                Vec n;
                if (Solids[i].Hit(ray, Eps, best, out dist, out n))
                {
                    best = dist;
                    hit = Solids[i];
                    normal = n;
                }
            }
            if (hit == null)
                return Background;

            return Shade(ray, hit, ray.Point(best), normal, ior, weight, level);
        }

        Vec Shade(Ray ray, Solid solid, Vec point, Vec normal, double ior, double weight, int level)
        {
            Material mat = solid.Mat;
            bool entering = true;
            double vn = Vec.Dot(ray.Dir, normal);
            if (vn > 0)
            {
                normal = -normal;
                vn = -vn;
                entering = false;
            }

            Vec surface = mat.Color;
            if (mat.Checker)
                surface = CheckerColor(point);

            Vec color = Ambient * surface * mat.Ka;

            for (int i = 0; i < Lights.Count; i++)
            {
                Light light = Lights[i];
                Vec toLight = light.Position - point;
                double dist = toLight.Length();
                if (dist < 1e-8)
                    continue;
                Vec l = toLight * (1.0 / dist);
                double ln = Vec.Dot(normal, l);
                if (ln <= 0)
                    continue;
                double shadow = Shadow(point, l, dist);
                if (shadow <= 0)
                    continue;
                double falloff = light.Scale / dist;
                falloff = falloff * falloff;
                Vec lit = light.Color * (falloff * shadow);
                color = color + lit * surface * (mat.Kd * ln);
                Vec h = (l - ray.Dir).Normalized();
                double hn = Vec.Dot(normal, h);
                if (hn > 0 && mat.Ks > 0)
                    color = color + lit * (mat.Ks * Math.Pow(hn, mat.Phong));
            }

            double nextWeight = weight * mat.Kr;
            if (mat.Kr > 0 && nextWeight > Threshold && level + 1 < MaxLevel)
            {
                Vec reflect = (ray.Dir - normal * (2.0 * vn)).Normalized();
                Vec rc = Trace(new Ray(point + normal * Eps, reflect), ior, nextWeight, level + 1);
                color = color + rc * mat.Kr;
            }

            double tWeight = weight * mat.Kt;
            if (mat.Kt > 0 && tWeight > Threshold && level + 1 < MaxLevel)
            {
                double eta = entering ? (ior / mat.NRefr) : (mat.NRefr / Air);
                double ci = -vn;
                double ctSq = 1.0 + eta * eta * (ci * ci - 1.0);
                if (ctSq > 0)
                {
                    Vec refract = (ray.Dir * eta + normal * (eta * ci - Math.Sqrt(ctSq))).Normalized();
                    double nextIor = entering ? mat.NRefr : Air;
                    Vec tc = Trace(new Ray(point - normal * Eps, refract), nextIor, tWeight, level + 1);
                    color = color + tc * (surface * mat.Kt);
                }
            }

            return color;
        }

        double Shadow(Vec point, Vec dir, double lightDist)
        {
            Ray ray = new Ray(point + dir * Eps, dir);
            double factor = 1.0;
            for (int i = 0; i < Solids.Count; i++)
            {
                double dist;
                Vec n;
                if (!Solids[i].Hit(ray, Eps, lightDist - Eps, out dist, out n))
                    continue;
                if (Solids[i].Mat.Kt < Threshold)
                    return 0;
                factor *= Solids[i].Mat.Kt;
            }
            return factor;
        }

        static Vec CheckerColor(Vec p)
        {
            int ix = (int)Math.Floor(p.X * 0.7);
            int iz = (int)Math.Floor(p.Z * 0.7);
            if (((ix + iz) & 1) == 0)
                return new Vec(0.78, 0.78, 0.8);
            return new Vec(0.22, 0.26, 0.32);
        }

        static int Pack(Vec c)
        {
            double g = 1.0 / 2.2;
            int r = ToByte(Math.Pow(Clamp(c.X), g));
            int gr = ToByte(Math.Pow(Clamp(c.Y), g));
            int b = ToByte(Math.Pow(Clamp(c.Z), g));
            return (r << 16) | (gr << 8) | b;
        }

        static double Clamp(double v)
        {
            if (v < 0)
                return 0;
            if (v > 1)
                return 1;
            return v;
        }

        static int ToByte(double v)
        {
            int n = (int)(v * 255.0 + 0.5);
            if (n < 0)
                return 0;
            if (n > 255)
                return 255;
            return n;
        }

        public static World Build(double krSphere, double ktGlass, double nGlass, double krFloor, int depth)
        {
            World world = new World();
            world.Ambient = new Vec(0.18, 0.18, 0.2);
            world.Background = new Vec(0.45, 0.68, 0.9);
            world.Eye = new Vec(0, 2.5, 8.2);
            world.Target = new Vec(0, 1.05, 0);
            world.MaxLevel = depth;
            world.Threshold = 0.01;

            Light key = new Light();
            key.Position = new Vec(4.5, 7.2, 5.5);
            key.Color = new Vec(1, 0.98, 0.92);
            key.Scale = 14;
            world.Lights.Add(key);

            Light fill = new Light();
            fill.Position = new Vec(-5.5, 4.5, 3.5);
            fill.Color = new Vec(0.55, 0.62, 0.8);
            fill.Scale = 9;
            world.Lights.Add(fill);

            Plane floor = new Plane();
            floor.Normal = new Vec(0, 1, 0);
            floor.D = 0;
            floor.Mat = new Material();
            floor.Mat.Color = new Vec(0.7, 0.7, 0.72);
            floor.Mat.Ka = 0.15;
            floor.Mat.Kd = 0.55;
            floor.Mat.Ks = 0.15;
            floor.Mat.Kr = krFloor;
            floor.Mat.Phong = 24;
            floor.Mat.Checker = true;
            world.Solids.Add(floor);

            Sphere gold = new Sphere();
            gold.Center = new Vec(0, 1.15, 0);
            gold.Radius = 1.15;
            gold.Mat = new Material();
            gold.Mat.Color = new Vec(0.92, 0.75, 0.22);
            gold.Mat.Ka = 0.12;
            gold.Mat.Kd = 0.45;
            gold.Mat.Ks = 0.55;
            gold.Mat.Kr = krSphere;
            gold.Mat.Phong = 48;
            world.Solids.Add(gold);

            Sphere red = new Sphere();
            red.Center = new Vec(-2.15, 0.62, 1.15);
            red.Radius = 0.62;
            red.Mat = new Material();
            red.Mat.Color = new Vec(0.82, 0.12, 0.1);
            red.Mat.Ka = 0.12;
            red.Mat.Kd = 0.7;
            red.Mat.Ks = 0.25;
            red.Mat.Kr = 0.08;
            red.Mat.Phong = 28;
            world.Solids.Add(red);

            Sphere glass = new Sphere();
            glass.Center = new Vec(1.85, 0.82, 1.35);
            glass.Radius = 0.82;
            glass.Mat = new Material();
            glass.Mat.Color = new Vec(0.86, 0.94, 1);
            glass.Mat.Ka = 0.04;
            glass.Mat.Kd = 0.05;
            glass.Mat.Ks = 0.35;
            glass.Mat.Kr = 0.12;
            glass.Mat.Kt = ktGlass;
            glass.Mat.Phong = 64;
            glass.Mat.NRefr = nGlass;
            world.Solids.Add(glass);

            Cylinder column = new Cylinder();
            column.Cx = -3.45;
            column.Cz = 0.35;
            column.Radius = 0.46;
            column.Y0 = 0;
            column.Y1 = 1.75;
            column.Mat = new Material();
            column.Mat.Color = new Vec(0.18, 0.55, 0.32);
            column.Mat.Ka = 0.12;
            column.Mat.Kd = 0.65;
            column.Mat.Ks = 0.3;
            column.Mat.Kr = 0.12;
            column.Mat.Phong = 24;
            world.Solids.Add(column);

            Box cube = new Box();
            cube.Min = new Vec(3.05, 0, 0.05);
            cube.Max = new Vec(4.2, 1.05, 1.2);
            cube.Mat = new Material();
            cube.Mat.Color = new Vec(0.72, 0.38, 0.16);
            cube.Mat.Ka = 0.14;
            cube.Mat.Kd = 0.62;
            cube.Mat.Ks = 0.18;
            cube.Mat.Kr = 0.06;
            cube.Mat.Phong = 18;
            world.Solids.Add(cube);

            return world;
        }
    }
}
