Component.Message="";
Choice=Top15=ChosenId=ExpectedGFA=ExpectedUnits=new object[0];
if(Empty(Order)||Empty(Layouts)||string.IsNullOrEmpty(Layouts[0])||string.IsNullOrEmpty(Goal)||Empty(Sun)||Empty(Views)||Empty(Far)||Empty(Bcr)||Empty(Gfa)||Empty(Units)||Empty(Below)||Empty(Lit)||Empty(Buildings)||Empty(Levels)||
 new int[]{Units.Count,Sun.Count,Views.Count,Far.Count,Bcr.Count,Gfa.Count,Buildings.Count,Levels.Count,Below.Count,Lit.Count}.Any(n0=>n0!=Layouts.Count)||
 Order.Any(i0=>i0<0||i0>=Layouts.Count)){
 CloseGraph();Report="입력 조건 또는 탐색 실행을 확인하세요.";return;
}
int n=Math.Min(15,Order.Count);
var matrix=new List<double[]>();var notes=new List<string>();var csv=new List<string>();
csv.Add("Rank,Id,Units,Buildings,Floors,GFA_m2,FAR_pct,BCR_pct,Mean_h,Lit_pct,Below,View_pct");
int sel=Math.Min(n,Math.Max(1,Rank));
for(int k=0;k<n;k++){
 int i=Order[k];
 matrix.Add(new double[]{k+1,Units[i],Far[i],Bcr[i],Buildings[i],Levels[i],Views[i],Lit[i],Sun[i]});
 notes.Add(F("No. {0:0000}     {1} 우선     연면적 {2:N1} ㎡     {3} h 미만 {4}세대     총 {5:N0}안 중 {6:N0}안 통과",i+1,Goal,Gfa[i],Target,Below[i],Layouts.Count,Order.Count));
 csv.Add(F("{0},{1},{2},{3},{4},{5:0.###},{6:0.###},{7:0.###},{8:0.####},{9:0.###},{10},{11:0.###}",k+1,i+1,Units[i],Buildings[i],Levels[i],Gfa[i],Far[i],Bcr[i],Sun[i],Lit[i],Below[i],Views[i]));
}
if(ShowGraph){OpenGraph(matrix.ToArray(),notes.ToArray(),sel,Order.Count);win.Text=F("Site Ranker   /   {0}   ·   {1} 우선   /   기준 {2} h",Label,Goal,Target);}else CloseGraph();
int j=Order[sel-1];
Choice=j;Top15=csv;ChosenId=j+1;ExpectedGFA=Gfa[j];ExpectedUnits=Units[j];
Report=F("{0}   /   {1} 우선\n{2}위   ·   No. {3:0000}    /   {4:N0}안 통과\n\n{5}세대   ·   {6}동   ·   최고 {7}층\n연면적  {8:N1} ㎡\n용적률  {9:0.00}%    건폐율  {10:0.00}%\n\n평균 일조  {11:0.00} h    조망  {12:0.0}%\n{13} h 미만  {14}세대   ·   충족  {15:0.0}%",Label,Goal,sel,j+1,Order.Count,Units[j],Buildings[j],Levels[j],Gfa[j],Far[j],Bcr[j],Sun[j],Views[j],Target,Below[j],Lit[j]);
Component.Message=F("#{0}   /   {1:N0}",sel,Order.Count);
