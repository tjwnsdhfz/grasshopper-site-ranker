Component.Message="";
Keys=Indices=Eligible=Mode=new object[0];
if(Empty(Units)||Units[0]<1||Empty(Sun)||Empty(Views)||Empty(Lit))return;
int n=Units.Count;
if(n!=Sun.Count||n!=Views.Count||n!=Lit.Count){Issue("배치 수와 분석 결과 수가 다릅니다.");return;}
int peak=Units.Max(),min=(int)Math.Ceiling(peak*MinSupply/100.0-1e-9);
var ids=new List<int>();var keys=new List<double>();
double longest=Math.Max(1e-9,Sun.Max());double w=Wunits+Wsun+Wview;
if(Goal==4&&w<=0){Issue("한 가지 이상 가중치를 지정하세요.");return;}
for(int i=0;i<n;i++){
 if(Units[i]<min)continue;
 double u=Units[i]/(double)peak,s=Sun[i]/longest,v=Views[i]*.01;
 double score=Goal==0?Units[i]+s*.1:Goal==1?Sun[i]+u*1e-9:Goal==2?Views[i]+u*1e-9:Goal==3?Lit[i]+u*1e-9:100*(Wunits*u+Wsun*s+Wview*v)/w;
 keys.Add(-score);ids.Add(i);
}
Keys=keys;Indices=ids;Eligible=ids.Count;
Mode=new string[]{"세대 수","평균 일조","조망","일조 기준 충족률","가중 합계"}[Goal];
Info=F("{0} 우선   ·   {1:N0}안 통과\n최대 {2}세대 × {3}%\n최소 {4}세대 이상",Mode,ids.Count,peak,MinSupply,min);Component.Message=Mode.ToString();
