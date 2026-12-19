Component.Message="";
Pass=Difference=new object[0];
if(Empty(Masses)||Empty(Hours)||Empty(Ids)||Masses[0]==null||TargetUnits<=0)return;
bool closed=Masses.All(b=>b!=null&&b.IsValid&&b.IsSolid);
double err=Math.Abs(Measured-Expected);
bool ok=closed && err<Math.Max(.01,Expected*.000001) && Hours.Count==TargetUnits && Masses.Count==Ids.Count;
string state=ok?"일치":"재검토";
Report=F("입체 검산   /   {0}\n\n주동 {1}동   ·   닫힌 매스 {2}개\n계산 연면적  {3:N2} ㎡\n체적 ÷ 층고   {4:N2} ㎡\n면적 오차     {5:0.0000} ㎡\n\n세대수 {6}   /   표본 {7}\n평균 일조  {8:0.00} h",state,Ids.Distinct().Count(),Masses.Count(b=>b!=null&&b.IsSolid),Expected,Measured,err,TargetUnits,Hours.Count,Hours.Average());
Pass=ok;Difference=err;Component.Message=state;if(!ok)Issue("기하와 계산 합계가 다릅니다.");
