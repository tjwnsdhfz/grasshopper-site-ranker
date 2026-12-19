Component.Message="";
Points=Hours=Open=Panels=Band=Edges=UnitCSV=new object[0];
if(string.IsNullOrEmpty(Layout)||string.IsNullOrEmpty(SunRays)||string.IsNullOrEmpty(ViewRays))return;
var obs=Include && !Empty(Shadows)?Shadows.Select(s=>Numbers(s)).ToArray():new double[0][];
var hours=Light.Assess(Layout,Parts(SunRays),Storey,Sill,obs,false);var clear=Light.Assess(Layout,Parts(ViewRays),Storey,Sill,obs,true);
var pts=new List<Point3d>();var panes=new List<Brep>();var floors=new List<Curve>();var scores=new List<double>();
var csv=new List<string>();csv.Add("CaseId,Building,Piece,Type,Floor,Bay,X_m,Y_m,Z_m,Sun_h,OpenRays");
int i=0,part=0;
foreach(var b in Parts(Layout)){
 part++;int n=(int)b[6];double pitch=b[5]/n;
 for(int f=0;f<(int)b[7];f++){
  var frame=Basis;frame.Origin=Basis.PointAt(0,0,Unit*(f*Storey+.015));
  floors.Add(new Rectangle3d(frame,new Interval((b[2]-.015)*Unit,(b[2]+b[4]+.015)*Unit),new Interval((b[3]-.015)*Unit,(b[3]+b[5]+.015)*Unit)).ToNurbsCurve());
  for(int j=0;j<n;j++,i++){
   double x=b[2]+b[4],y=b[3]+j*pitch,z=f*Storey;
   var q=Basis.PointAt(x*Unit,(y+.5*pitch)*Unit,(z+Sill)*Unit);pts.Add(q);
   panes.Add(new Box(Basis,new Interval((x+.01)*Unit,(x+.10)*Unit),new Interval((y+.17)*Unit,(y+pitch-.17)*Unit),new Interval((z+.35)*Unit,(z+Storey-.35)*Unit)).ToBrep());
   double k=Paint==0?hours[i]:Paint==1?clear[i]:b[1];
   scores.Add(Paint==0?(k<Threshold?0:k<Threshold+2?1:k<Threshold+4?2:3):Paint==1?(k<2?0:k<4?1:k<6?2:3):(k==1?1:k==2?2:3));
   csv.Add(F("{0},{1},{2},{3},{4},{5},{6:0.#####},{7:0.#####},{8:0.#####},{9},{10}",Id,b[0],part,b[1],f+1,j+1,q.X/Unit,q.Y/Unit,q.Z/Unit,hours[i],clear[i]));
  }
 }
}
Points=pts;Hours=hours;Open=clear;Panels=panes;Band=scores;Edges=floors;UnitCSV=csv;
Info=Paint==0?F("일조 구간 기준  {0} / {1} / {2} h\n첫 색은 {0} h 미만",Threshold,Threshold+2,Threshold+4):Paint==1?"열린 시선 구간  0–1 / 2–3 / 4–5 / 6–7":"주동별  1 판상 / 2 복합 / 3 타워";
Component.Message=F("{0:N0} samples",pts.Count);
