Component.Message="";
Xs=Ys=Points=new object[0];
if(Unit<=0||Step<=0||!XSpan.IsValid||!YSpan.IsValid)return;
double dx=XSpan.Length,dy=YSpan.Length;
if(dx<.2 || dy<.2){Issue("대지 치수를 확인하세요.");return;}
int nx=1+(int)Math.Min(100000,Math.Floor(dx/Step)),ny=1+(int)Math.Min(100000,Math.Floor(dy/Step));
long size=(long)nx*ny;
var xs=new List<double>();var ys=new List<double>();var dots=new List<Point3d>();
var taken=new HashSet<long>();var rng=new Random(488);
for(int i=0;i<Math.Min(size,3500L);i++){
 long k=size<=3500?i:(long)(rng.NextDouble()*size);
 if(!taken.Add(k))continue;
 double x=XSpan.Mid+(k%nx-(nx-1)*.5+ShiftX)*Step;
 double y=YSpan.Mid+(k/nx-(ny-1)*.5+ShiftY)*Step;
 xs.Add(x);ys.Add(y);dots.Add(Basis.PointAt(x*Unit,y*Unit));
}
Xs=xs;Ys=ys;Points=dots;Info=F("간격  {0} m   /   {1} × {2}\n중심점 {3:N0}개{4}",Step,nx,ny,xs.Count,size>3500?"  ·  표본":"");Component.Message=F("{0} × {1}",nx,ny);
