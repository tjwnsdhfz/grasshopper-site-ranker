public static class Light
{
  // Solar time, midpoint quadrature. Local south angle is CCW from +X.
  // XY is a horizontal unit vector. Z is rise per horizontal metre.
  public static double[][] Rays(double latitude, double declination, double relSunDeg,
      int startHour, int endHour, double range, double coneDeg)
  {
    if (startHour < 0 || endHour > 24 || endHour < startHour ||
        !(range > 0) || !(coneDeg >= 0 && coneDeg <= 90) ||
        System.Math.Abs(latitude) > 90 || System.Math.Abs(declination) > 90)
      throw new System.ArgumentException("Invalid solar interval, angles or view range.");
    const double rad = System.Math.PI / 180.0;
    double sp = System.Math.Sin(latitude * rad), cp = System.Math.Cos(latitude * rad);
    double sd = System.Math.Sin(declination * rad), cd = System.Math.Cos(declination * rad);
    double c = System.Math.Cos(relSunDeg * rad), s = System.Math.Sin(relSunDeg * rad);
    int count = (endHour - startHour) * 2;
    double[][] rays = new double[count + 7][];
    for (int k = 0; k < count; k++)
    {
      double a = (startHour + 0.25 + 0.5 * k - 12.0) * 15 * rad;
      double east = -cd * System.Math.Sin(a), m = cd * System.Math.Cos(a);
      double south = sp * m - cp * sd, up = sp * sd + cp * m;
      double h = System.Math.Sqrt(south * south + east * east);
      rays[k] = new double[] { (south * c - east * s) / h, (south * s + east * c) / h, up / h, 0 };
    }
    for (int k = 0; k < 7; k++)
    {
      double a = (k - 3) * coneDeg * rad / 3.0;
      rays[count + k] = new double[] { System.Math.Cos(a), System.Math.Sin(a), 0, range };
    }
    return rays;
  }

  private struct Box
  {
    public double X0, X1, Y0, Y1, H;
    public int N, F;
    public Box(double x, double y, double w, double d, double h, int n, int f)
    {
      X0 = x; X1 = x + w; Y0 = y; Y1 = y + d; H = h; N = n; F = f;
    }
  }

  private static double Num(string value)
  {
    return double.Parse(value, System.Globalization.NumberStyles.Float,
        System.Globalization.CultureInfo.InvariantCulture);
  }

  // Source order: piece, floor (ground first), bay (increasing Y).
  // All solids start at Z=0. Touching the roof from above counts as clear.
  public static double[] Assess(string layout, double[][] rays, double storeyH, double sill,
      double[][] obstacles, bool views)
  {
    if (string.IsNullOrWhiteSpace(layout)) return new double[0];
    if (!(storeyH > 0) || !(sill >= 0)) throw new System.ArgumentException("Invalid sample height.");
    string[] pieces = layout.Split(new char[] { ';' }, System.StringSplitOptions.RemoveEmptyEntries);
    int count = pieces.Length, units = 0;
    Box[] boxes = new Box[count + (obstacles == null ? 0 : obstacles.Length)];
    for (int i = 0; i < count; i++)
    {
      string[] a = pieces[i].Split(',');
      if (a.Length != 8) throw new System.FormatException("Expected building,type,x,y,w,d,n,f.");
      int n = (int)Num(a[6]), f = (int)Num(a[7]);
      boxes[i] = new Box(Num(a[2]), Num(a[3]), Num(a[4]), Num(a[5]), f * storeyH, n, f);
      if (n < 1 || f < 1) throw new System.FormatException("Expected positive bay and floor counts.");
      units = checked(units + n * f);
    }
    for (int i = count; i < boxes.Length; i++)
    {
      double[] a = obstacles[i - count];
      if (a != null && a.Length >= 5 && a[2] > 0 && a[3] > 0 && a[4] > 0)
        boxes[i] = new Box(a[0], a[1], a[2], a[3], a[4], 0, 0);
    }

    // A ray and a bay share one plan intersection across all floors.
    // Record a contribution at the first clear floor, then prefix-sum by bay.
    const double eps = 1e-9;
    double[] result = new double[units];
    int offset = 0;
    for (int i = 0; i < count; i++)
    {
      Box p = boxes[i];
      double x = p.X1, pitch = (p.Y1 - p.Y0) / p.N;
      double highest = sill + (p.F - 1) * storeyH;
      for (int r = 0; r < rays.Length; r++)
      {
        double[] ray = rays[r];
        double dx = ray[0], dy = ray[1], dz = ray[2], limit = ray[3];
        if ((limit > 0) != views || dx < -1e-12 || (!views && (dx <= 1e-12 || dz <= 1e-12))) continue;
        if (!views) limit = double.PositiveInfinity;
        bool flatX = dx <= 1e-12, flatY = System.Math.Abs(dy) <= 1e-12;
        double ix = flatX ? 0 : 1 / dx, iy = flatY ? 0 : 1 / dy;
        for (int j = 0; j < p.N; j++)
        {
          double y = p.Y0 + (j + 0.5) * pitch, cut = sill;
          for (int k = 0; k < boxes.Length; k++)
          {
            Box b = boxes[k];
            if (i == k || b.H <= cut + eps) continue;
            double near = 0, far = limit;
            if (flatX)
            {
              if (x < b.X0 || x > b.X1) continue;
            }
            else
            {
              if (b.X1 <= x) continue;
              if (b.X0 > x) near = (b.X0 - x) * ix;
              if (near > limit || b.H - near * dz <= cut + eps) continue;
              far = System.Math.Min(limit, (b.X1 - x) * ix);
            }
            if (flatY)
            {
              if (y < b.Y0 || y > b.Y1) continue;
            }
            else
            {
              double t0 = ((dy > 0 ? b.Y0 : b.Y1) - y) * iy;
              double t1 = ((dy > 0 ? b.Y1 : b.Y0) - y) * iy;
              if (t1 <= 0 || t0 > far + eps || t1 < near - eps) continue;
              if (t0 > near) near = t0;
            }
            double shade = b.H - near * dz;
            if (shade > cut) cut = shade;
            if (cut > highest + eps) break;
          }
          if (cut > highest + eps) continue;
          int first = cut <= sill + eps ? 0 : (int)System.Math.Ceiling((cut - sill - eps) / storeyH);
          result[offset + first * p.N + j] += views ? 1.0 : 0.5;
        }
      }
      int end = offset + p.N * p.F;
      for (int u = offset + p.N; u < end; u++) result[u] += result[u - p.N];
      offset = end;
    }
    return result;
  }
}
