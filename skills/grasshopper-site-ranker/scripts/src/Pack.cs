// Two independent GH stages. All coordinates are input grid coordinates in metres.
// One string per slot/layout. Each piece: building,type,x,y,w,d,n,f.
public static class Pack
{
    private static readonly System.Globalization.CultureInfo Inv=System.Globalization.CultureInfo.InvariantCulture;
    private static readonly string[] Empty=new string[0];
    private static bool Good(double x) { return !double.IsNaN(x) && !double.IsInfinity(x); }
    private static double Min(double a,double b) { return a<b?a:b; }
    private static double Max(double a,double b) { return a>b?a:b; }
    private static double Sq(double a) { return a*a; }
    private struct P
    {
        public double X,Y;
        public P(double x,double y) { X=x; Y=y; }
    }
    private struct Part
    {
        public double X,Y,W,D;
        public int N,T;
        public Part(double x,double y,double w,double d,int n,int t)
        { X=x;Y=y;W=w;D=d;N=n;T=t; }
        public string Fields()
        {
            return T.ToString(Inv)+","+X.ToString("R",Inv)+","+Y.ToString("R",Inv)+","+
                   W.ToString("R",Inv)+","+D.ToString("R",Inv)+","+N.ToString(Inv)+",";
        }
    }
    private static double Distance2(P a,P b) { return Sq(a.X-b.X)+Sq(a.Y-b.Y); }
    private static double CornerDist(double x,double y,P a,P b)
    {
        double dx=b.X-a.X,dy=b.Y-a.Y;
        double t=Max(0,Min(1,((x-a.X)*dx+(y-a.Y)*dy)/(dx*dx+dy*dy)));
        return Sq(x-a.X-dx*t)+Sq(y-a.Y-dy*t);
    }
    private static bool Clip(double a,double delta,double lo,double hi,ref double t0,ref double t1)
    {
        if(delta==0) return a>=lo && a<=hi;
        double s=(lo-a)/delta,t=(hi-a)/delta;
        t0=Max(t0,Min(s,t)); t1=Min(t1,Max(s,t));
        return t0<=t1;
    }
    private sealed class Ring
    {
        public P[] Points;
        public double X0=double.PositiveInfinity, Y0=double.PositiveInfinity;
        public double X1=double.NegativeInfinity, Y1=double.NegativeInfinity;
        public static Ring Read(double[][] ring)
        {
            if(ring==null || ring.Length<3) return null;
            var g=new Ring();
            var points=new System.Collections.Generic.List<P>();
            foreach(double[] a in ring)
            {
                if(a==null || a.Length<2 || !Good(a[0]) || !Good(a[1])) return null;
                P p=new P(a[0],a[1]);
                if(points.Count>0 && Distance2(p,points[points.Count-1])<1e-16)continue;
                points.Add(p);
                g.X0=Min(g.X0,p.X); g.X1=Max(g.X1,p.X);
                g.Y0=Min(g.Y0,p.Y); g.Y1=Max(g.Y1,p.Y);
            }
            if(points.Count>1 && Distance2(points[0],points[points.Count-1])<1e-16)
                points.RemoveAt(points.Count-1);
            if(points.Count<3)return null;
            double area=0;
            for(int i=1;i<points.Count-1;i++)
                area+=(points[i].X-points[0].X)*(points[i+1].Y-points[0].Y)
                     -(points[i].Y-points[0].Y)*(points[i+1].X-points[0].X);
            if(!Good(area) || System.Math.Abs(area)<1e-12)return null;
            g.Points=points.ToArray();
            return g;
        }

        // Outer: all rectangle points inside, with minimum Euclidean setback.
        // Exclusion: disjoint even at a tangent, including a hole smaller than the rectangle.
        public bool Accept(Part p,double setback,bool outer)
        {
            double l=p.X,r=l+p.W,b=p.Y,t=b+p.D,x=(l+r)/2,y=(b+t)/2;
            if(outer && (l<X0+setback-1e-9 || r>X1-setback+1e-9 || b<Y0+setback-1e-9 || t>Y1-setback+1e-9))return false;
            if(!outer && (l>X1+1e-9 || r<X0-1e-9 || b>Y1+1e-9 || t<Y0-1e-9))return true;
            bool within=false;
            double inset=outer && setback==0 ? 1e-9 : -1e-9;
            double threshold=Sq(Max(0,setback-1e-9)), pad=setback+1e-9;
            for(int i=0;i<Points.Length;i++)
            {
                P a=Points[i],z=Points[(i+1)%Points.Length];
                if((a.Y>y)!=(z.Y>y) && x<a.X+(z.X-a.X)*(y-a.Y)/(z.Y-a.Y))within=!within;
                if((a.X<l-pad && z.X<l-pad)||(a.X>r+pad && z.X>r+pad)||
                   (a.Y<b-pad && z.Y<b-pad)||(a.Y>t+pad && z.Y>t+pad))continue;
                double start=0,end=1;
                if(Clip(a.X,z.X-a.X,l+inset,r-inset,ref start,ref end) &&
                   Clip(a.Y,z.Y-a.Y,b+inset,t-inset,ref start,ref end))return false;
                if(setback>0)
                {
                    if(Sq(Max(0,Max(l-a.X,a.X-r)))+Sq(Max(0,Max(b-a.Y,a.Y-t)))<threshold)return false;
                    if(CornerDist(l,b,a,z)<threshold || CornerDist(l,t,a,z)<threshold ||
                       CornerDist(r,b,a,z)<threshold || CornerDist(r,t,a,z)<threshold)return false;
                }
            }
            return within==outer;
        }
    }

    private static Part[] Prototype(double x,double y,int type,int n,double depth,double bay)
    {
        if(type==1)return new[]{new Part(x-depth*.5,y-n*bay*.5,depth,n*bay,n,1)};
        double kx=depth/10.8, ky=bay/8.6;
        if(type==2)
        {
            double x0=x-8.1*kx, y0=y-(7.6+(n-1)*8.1)*ky*.5;
            return new[]{new Part(x0,y0,16.2*kx,7.6*ky,1,2),
                         new Part(x0,y0+7.6*ky,10.5*kx,(n-1)*8.1*ky,n-1,2)};
        }
        double side=System.Math.Sqrt(94*n*kx*ky);
        return new[]{new Part(x-side*.5,y-side*.5,side,side,n,4)};
    }

    public static string[] Slots(double[][] site,double[][][] avoid,double[] xs,double[] ys,
                                 int types,int combos,double setback,double depth,double bay)
    {
        if(xs==null || ys==null || xs.Length!=ys.Length || (types&7)==0 || (combos&7)==0 ||
           !Good(setback) || !Good(depth) || !Good(bay) || setback<0 || depth<=0 || bay<=0)return Empty;
        Ring outer=Ring.Read(site);
        if(outer==null)return Empty;
        var exclusions=new System.Collections.Generic.List<Ring>();
        if(avoid!=null)foreach(double[][] poly in avoid)
        {
            Ring g=Ring.Read(poly);
            if(g==null)return Empty;
            exclusions.Add(g);
        }
        var output=new System.Collections.Generic.List<string>();
        for(int i=0;i<xs.Length;i++)
        {
            if(!Good(xs[i]) || !Good(ys[i]))continue;
            for(int type=1;type<=4;type*=2)
            for(int n=2;n<=4;n++)
            {
                if((types&type)==0 || (combos&(1<<(n-2)))==0)continue;
                Part[] pieces=Prototype(xs[i],ys[i],type,n,depth,bay);
                bool ok=true;
                foreach(Part p in pieces)
                {
                    if(!outer.Accept(p,setback,true)){ok=false;break;}
                    foreach(Ring hole in exclusions)if(!hole.Accept(p,0,false)){ok=false;break;}
                    if(!ok)break;
                }
                if(!ok)continue;
                string s="1,"+pieces[0].Fields()+"1";
                if(pieces.Length==2)s+=";1,"+pieces[1].Fields()+"1";
                output.Add(s);
            }
        }
        return output.ToArray();
    }
    private sealed class Slot
    {
        public Part[] Parts;
        public string[] Fields;
        public double Area;
        public static Slot Read(string text)
        {
            if(string.IsNullOrEmpty(text))return null;
            string[] pieces=text.Split(';');
            if(pieces.Length>2)return null;
            Slot s=new Slot { Parts=new Part[pieces.Length],Fields=new string[pieces.Length] };
            int total=0;
            for(int i=0;i<pieces.Length;i++)
            {
                string[] f=pieces[i].Split(',');
                int type,n;
                double x,y,w,d;
                if(f.Length!=8 || f[0]!="1" || f[7]!="1" ||
                   !int.TryParse(f[1],System.Globalization.NumberStyles.Integer,Inv,out type) ||
                   !int.TryParse(f[6],System.Globalization.NumberStyles.Integer,Inv,out n) ||
                   !Parse(f[2],out x) || !Parse(f[3],out y) || !Parse(f[4],out w) || !Parse(f[5],out d) ||
                   w<=0 || d<=0 || n<1 || n>4 || (pieces.Length==2 ? type!=2 : type!=1 && type!=4))return null;
                total+=n;
                s.Parts[i]=new Part(x,y,w,d,n,type);
                s.Fields[i]=pieces[i].Substring(2,pieces[i].Length-3);
                s.Area+=w*d;
            }
            if(total<2 || total>4 || !Good(s.Area) || s.Area<=0)return null;
            return s;
        }
        public bool Fits(Slot other,double gap)
        {
            foreach(Part a in Parts)
            foreach(Part b in other.Parts)
            {
                double dx=Max(a.X-b.X-b.W,b.X-a.X-a.W),dy=Max(a.Y-b.Y-b.D,b.Y-a.Y-a.D);
                if(dx< -1e-9 && dy< -1e-9)return false;
                if(Sq(Max(dx,0))+Sq(Max(dy,0))<Sq(Max(0,gap-1e-9)))return false;
            }
            return true;
        }
    }
    private static bool Parse(string s,out double value)
    {
        return double.TryParse(s,System.Globalization.NumberStyles.Float,Inv,out value) && Good(value);
    }

    public static string[] Layouts(string[] slots,double siteArea,int maxBld,int minF,int maxF,
                                   double farLimit,double bcrLimit,double gap,int seed,int budget)
    {
        if(slots==null || slots.Length==0 || maxBld<1 || minF<1 || minF>maxF || maxF>100000 ||
           budget<=0 || !Good(siteArea) || !Good(farLimit) || !Good(bcrLimit) || !Good(gap) ||
           siteArea<=0 || farLimit<=0 || bcrLimit<=0 || gap<0)return Empty;
        budget=System.Math.Min(4096,budget);
        double maxArea=siteArea*farLimit*.01, maxFoot=siteArea*bcrLimit*.01;
        var bank=new System.Collections.Generic.List<Slot>();
        var keys=new System.Collections.Generic.HashSet<string>();
        double smallest=double.PositiveInfinity;
        foreach(string text in slots)
        {
            if(!keys.Add(text))continue;
            Slot s=Slot.Read(text);
            if(s==null || s.Area>maxFoot+1e-8 || s.Area*minF>maxArea+1e-8)continue;
            bank.Add(s);smallest=Min(smallest,s.Area);
        }
        if(bank.Count==0)return Empty;
        int cap=(int)Min(Min(256,maxBld),Min(bank.Count,(Min(maxFoot,maxArea/minF)+1e-8)/smallest));
        if(cap<=0)return Empty;
        var rand=new System.Random(seed);
        var result=new System.Collections.Generic.List<string>();
        var seen=new System.Collections.Generic.HashSet<string>();
        int[] ids=new int[cap],floors=new int[cap];
        long[] canonical=new long[cap];
        int misses=0, checks=0, packed=0, draws=0;
        // Count-based work limits keep the same seed reproducible across machines.
        while(result.Count<budget && misses<512 && checks<40000000 && packed<240000 && draws<4000000)
        {
            int target=rand.Next(1,cap+1), count=0;
            double gfa=0,foot=0;
            for(int trial=0;trial<24+target*12 && count<target;trial++)
            {
                if(foot+smallest>maxFoot+1e-8 || gfa+smallest*minF>maxArea+1e-8)break;
                ++draws;
                int id=rand.Next(bank.Count);
                Slot s=bank[id];
                if(foot+s.Area>maxFoot+1e-8)continue;
                int allowed=(int)Min(maxF,System.Math.Floor((maxArea-gfa+1e-8)/s.Area));
                if(allowed<minF)continue;
                bool valid=true;
                for(int i=0;i<count;i++)
                {
                    ++checks;
                    if(id==ids[i] || !s.Fits(bank[ids[i]],gap)){ valid=false; break; }
                }
                if(!valid)continue;
                // Reserve minimum floor area for remaining buildings when possible.
                int reserve=(int)Min(allowed,System.Math.Floor((maxArea-gfa-smallest*minF*(target-count-1)+1e-8)/s.Area));
                int f=rand.Next(minF,System.Math.Max(minF,reserve)+1);
                ids[count]=id;floors[count]=f;
                canonical[count]=((long)id<<32)+(long)f;
                foot+=s.Area;gfa+=f*s.Area;++count;
            }
            ++misses;
            if(count==0)continue;
            System.Array.Sort(canonical,0,count);
            var key=new System.Text.StringBuilder();
            for(int i=0;i<count;i++)key.Append(canonical[i].ToString(Inv)).Append('/');
            if(!seen.Add(key.ToString()))continue;
            misses=0;
            var str=new System.Text.StringBuilder();
            for(int i=0;i<count;i++)
            {
                foreach(string fields in bank[ids[i]].Fields)
                {
                    if(str.Length>0)str.Append(';');
                    str.Append((i+1).ToString(Inv)).Append(',').Append(fields).Append(floors[i].ToString(Inv));
                    ++packed;
                }
            }
            result.Add(str.ToString());
        }
        return result.ToArray();
    }
}
