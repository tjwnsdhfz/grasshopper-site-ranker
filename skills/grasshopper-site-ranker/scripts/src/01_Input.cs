Component.Message="";
Site=Exclusions=Surroundings=Label=Scale=new object[0];
double u=RhinoDocument==null ? 0 : U();
if(RhinoDocument==null || RhinoDocument.ModelUnitSystem==Rhino.UnitSystem.None ||
   RhinoDocument.ModelUnitSystem==Rhino.UnitSystem.Unset || RhinoDocument.ModelUnitSystem==Rhino.UnitSystem.CustomUnits ||
   !(u>0) || double.IsInfinity(u)){
 Info="Rhino 문서의 길이 단위를 지정하세요.";Issue(Info.ToString());return;
}
Func<double[],Curve> poly=delegate(double[] p){
 var v=new Polyline();
 for(int k=0;k<p.Length;k+=2)v.Add(p[k]*u,p[k+1]*u,0);
 v.Add(v[0]);return v.ToPolylineCurve();
};
Func<double,double,double,double,double,Brep> block=(x,y,w,d,h)=>new Box(Plane.WorldXY,new Interval(x*u,(x+w)*u),new Interval(y*u,(y+d)*u),new Interval(0,h*u)).ToBrep();
var blocked=new List<Curve>();var near=new List<Brep>();
Curve site=null;string title="";
switch(Example){
case 0:
  title="01  직사각형";
  site=poly(new double[]{0,0,104,0,104,78,0,78});


  break;
case 1:
  title="02  좁은 사다리꼴";
  site=poly(new double[]{0,0,62,0,49,151,6,134});


  break;
case 2:
  title="03  L자형";
  site=poly(new double[]{0,0,137,0,137,67,74,67,74,125,0,125});


  break;
case 3:
  title="04  중정형";
  site=poly(new double[]{0,0,155,0,155,126,0,126});
  blocked.Add(poly(new double[]{49,39,107,39,107,90,49,90}));

  break;
case 4:
  title="05  중앙 통로형";
  site=poly(new double[]{0,12,11,0,161,0,174,15,174,103,0,103});
  blocked.Add(poly(new double[]{79,-5,91,-5,91,108,79,108}));

  break;
case 5:
  title="06  주변 고층동";
  site=poly(new double[]{0,0,117,0,117,97,29,112,0,99});

  near.Add(block(124,0,17,47,56));
  near.Add(block(127,63,27,35,39));
  near.Add(block(25,-32,59,24,34));
  near.Add(block(-27,31,15,47,28));
  break;
default:
 title="07  직접 입력";
 if(Boundary==null || Boundary.Count!=1){Info="Site에 폐합 폴리라인 한 개를 연결하세요.";Issue(Info.ToString());return;}
 site=Boundary[0];
 if(!Empty(KeepOut) && KeepOut.Any(t=>t==null) || !Empty(Context) && Context.Any(t=>t==null||!t.IsValid)){
  Info="누락된 제외 영역 또는 주변동 참조를 확인하세요.";Issue(Info.ToString());return;
 }
 if(!Empty(KeepOut))blocked.AddRange(KeepOut);
 if(!Empty(Context))near.AddRange(Context);
 break;
}
if(site==null){Info="먼저 Site에 폐합 폴리라인을 연결하세요.";Issue("직접 입력에는 대지 경계 1개가 필요합니다.");return;}
var all=blocked.Concat(new Curve[]{site}).ToList();
double baseZ=site.PointAtStart.Z;
var flat=new List<Curve>();
foreach(var c in all){
 Polyline pl;
 if(c==null||!c.IsValid||!c.IsClosed||!c.TryGetPolyline(out pl)||pl.Count<4||pl.Count>1001||pl.Any(p=>Math.Abs(p.Z-baseZ)>.001*u)){
  Info="수평 폐합 폴리라인 3~1,000변을 사용하세요.";Issue("대지와 제외 영역은 같은 높이의 단순 폐합 폴리라인이어야 합니다.");return;
 }
 var ring=new Polyline(pl.Select(q=>new Point3d(q.X,q.Y,baseZ)));
 if(!ring.IsValid || !ring.IsClosed){Info="XY 평면의 경계를 확인하세요.";Issue(Info.ToString());return;}
 var projected=ring.ToPolylineCurve();
 var cross=Rhino.Geometry.Intersect.Intersection.CurveSelf(projected,.0001*u);
 if(cross!=null&&cross.Count>0){Info="경계가 자기 교차합니다.";Issue("경계의 교차나 중복 선을 확인하세요.");return;}
 using(var props=AreaMassProperties.Compute(projected)){
  if(props==null||!(props.Area>1e-8*u*u)){Info="경계 면적이 0입니다.";Issue(Info.ToString());return;}
 }
 flat.Add(projected);
}
site=flat.Last();blocked=flat.Take(flat.Count-1).ToList();
Site=site;Exclusions=blocked;Surroundings=near;Label=title;Scale=u;
Info=F("{0}\n제외 영역 {1}개  ·  주변동 {2}개\n좌표 단위 {3} / 입력 거리 m",title,blocked.Count,near.Count,RhinoDocument.ModelUnitSystem);
Component.Message=title;
