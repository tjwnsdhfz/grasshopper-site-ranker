Component.Message="";
Bases=BuildingIds=Types=Bays=Levels=new object[0];
if(string.IsNullOrEmpty(Layout))return;
var p=Parts(Layout);var footprints=new List<Curve>();var levels=new List<int>();var keys=new List<int>();var kinds=new List<int>();var bays=new List<int>();
foreach(var b in p){
 double x=b[2]*Unit,y=b[3]*Unit,w=b[4]*Unit,d=b[5]*Unit;
 footprints.Add(new Rectangle3d(Basis,new Interval(x,x+w),new Interval(y,y+d)).ToNurbsCurve());
 keys.Add((int)b[0]);kinds.Add((int)b[1]);bays.Add((int)b[6]);levels.Add((int)b[7]);
}
Bases=footprints;BuildingIds=keys;Types=kinds;Bays=bays;Levels=levels;Component.Message=F("{0} volumes",p.Length);
Info=F("판상 {0}동   ·   복합 {1}동   ·   타워 {2}동\n복합형은 2개 매스가 같은 ID",kinds.Count(k=>k==1),kinds.Count(k=>k==2)/2,kinds.Count(k=>k==4));
