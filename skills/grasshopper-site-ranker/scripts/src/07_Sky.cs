Component.Message="";
Sun=Sight=SunDirections=ViewDirections=new object[0];
if(StartHour>=EndHour){Issue("시작 시각이 종료 시각보다 이르도록 조정하세요.");return;}
double dec=Season==0?-23.44:Season==1?0:23.44;
var rays=Light.Rays(Latitude,dec,RelativeSouth,StartHour,EndHour,ViewRange,HalfCone);
Sun=Rows(rays.Where(q=>q[3]==0));Sight=Rows(rays.Where(q=>q[3]>0));
var light=new List<Vector3d>();var sightlines=new List<Vector3d>();
foreach(var ray in rays){
 var v=Basis.XAxis*ray[0]+Basis.YAxis*ray[1]+Basis.ZAxis*ray[2];v.Unitize();
 if(ray[3]>0)sightlines.Add(v);else if(ray[2]>0)light.Add(v);
}
SunDirections=light;ViewDirections=sightlines;
Info=F("{0}   /   위도 {1:0.00}°\n태양시 {2:00}–{3:00}시  ·  30분 간격\n태양 {4}회   /   시선 7개",new string[]{"12월 지점","춘·추분","6월 지점"}[Season],Latitude,StartHour,EndHour,rays.Length-7);
Component.Message=F("δ {0:0.00}°",dec);
