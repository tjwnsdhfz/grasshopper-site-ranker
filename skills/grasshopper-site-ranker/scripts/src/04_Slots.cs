Component.Message="";
Valid=Centres=new object[0];
if(string.IsNullOrEmpty(Polygon)||Empty(Xs)||Empty(Ys))return;
int t=0,c=0;if(!Empty(Types))foreach(int v in Types)t|=v;if(!Empty(Combos))foreach(int v in Combos)c|=v;
if(t==0||c==0){Issue("주동 유형과 층당 세대 수를 각각 선택하세요.");return;}
var slots=Pack.Slots(Parts(Polygon),Empty(Avoid)?new double[0][][]:Avoid.Select(v=>Parts(v)).ToArray(),Xs.ToArray(),Ys.ToArray(),t,c,Setback,Depth,Bay);
Valid=slots;
var counts=new int[5];
var centres=new List<Point3d>();
var used=new HashSet<string>();
foreach(var s in slots){
 var p=Parts(s);counts[(int)p[0][1]]++;
 double x=(p.Min(v=>v[2])+p.Max(v=>v[2]+v[4]))*.5,y=(p.Min(v=>v[3])+p.Max(v=>v[3]+v[5]))*.5;
 if(used.Add(F("{0:F4},{1:F4}",x,y)))centres.Add(Basis.PointAt(x*Unit,y*Unit));
}
Centres=centres;
Info=F("가능한 위치  {0:N0}곳\n판상  {1:N0}   ·   복합  {2:N0}\n타워  {3:N0}   /   총 {4:N0}개",used.Count,counts[1],counts[2],counts[4],slots.Length);
if(slots.Length==0)Issue("가능한 위치가 없습니다. 격자 간격과 이격, 주동 치수를 확인하세요.");
Component.Message=F("{0:N0} slots",slots.Length);
