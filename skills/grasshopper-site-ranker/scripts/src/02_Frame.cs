Component.Message="";
Basis=Polygon=Avoid=Shadows=Proxies=SpanX=SpanY=new object[0];
if(Site==null||Unit<=0||SiteArea<=0)return;
double a=GridDegrees*Math.PI/180;var frame=new Plane(Centre,new Vector3d(Math.Cos(a),Math.Sin(a),0),new Vector3d(-Math.Sin(a),Math.Cos(a),0));
Func<Curve,double[][]> project=delegate(Curve c){
 Polyline p; c.TryGetPolyline(out p);
 return p.Take(p.Count-1).Select(q=>{var d=q-Centre;return new double[]{(d*frame.XAxis)/Unit,(d*frame.YAxis)/Unit};}).ToArray();
};
var local=project(Site);
var holes=new List<string>();if(!Empty(Exclusions))foreach(var c in Exclusions)holes.Add(Rows(project(c)));
var boxes=new List<string>();var preview=new List<Brep>();
if(!Empty(Neighbors))foreach(var b in Neighbors){
 if(b==null || !b.IsValid)continue;
 var box=b.GetBoundingBox(frame);
 if(!box.IsValid || box.Max.Z<=0 || box.Max.X<=box.Min.X || box.Max.Y<=box.Min.Y){
  Issue("대지 기준면 아래 또는 폭이 없는 주변동 한 개가 차폐 계산에서 제외됐습니다.");continue;
 }
 boxes.Add(Line(box.Min.X/Unit,box.Min.Y/Unit,(box.Max.X-box.Min.X)/Unit,(box.Max.Y-box.Min.Y)/Unit,box.Max.Z/Unit));
 preview.Add(new Box(frame,new Interval(box.Min.X,box.Max.X),new Interval(box.Min.Y,box.Max.Y),new Interval(0,box.Max.Z)).ToBrep());
}
Basis=frame;Polygon=Rows(local);Avoid=holes;Shadows=boxes;Proxies=preview;
SpanX=new Interval(local.Min(p=>p[0]),local.Max(p=>p[0]));SpanY=new Interval(local.Min(p=>p[1]),local.Max(p=>p[1]));
Info=F("대지  {0:N1} ㎡\n둘레  {1:N1} m\n중심 높이  {2:N2} m\n배치 각도  {3}°",SiteArea,Perimeter,Centre.Z/Unit,GridDegrees);
Component.Message=F("{0:N0} m²",SiteArea);
