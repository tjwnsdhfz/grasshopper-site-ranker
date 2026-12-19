Component.Message="";
MeanHours=Below=LitRate=new object[0];
if(Empty(Layouts)||string.IsNullOrEmpty(Layouts[0])||string.IsNullOrEmpty(Rays))return;
if(Sill>=Storey){Issue("표본 높이를 층고보다 낮게 지정하세요.");return;}
var shade=Include && !Empty(Shadows)?Shadows.Select(s=>Numbers(s)).ToArray():new double[0][];
var rays=Parts(Rays);var means=new double[Layouts.Count];var bad=new int[Layouts.Count];var lit=new double[Layouts.Count];
var par=new System.Threading.Tasks.ParallelOptions();par.MaxDegreeOfParallelism=4;
System.Threading.Tasks.Parallel.For(0,Layouts.Count,par,delegate(int i){
 var t=Light.Assess(Layouts[i],rays,Storey,Sill,shade,false);
 means[i]=t.Average();bad[i]=t.Count(v=>v<Target);lit[i]=100.0*(t.Length-bad[i])/t.Length;
});
MeanHours=means;Below=bad;LitRate=lit;
Info=F("평균 일조  {0:0.00}–{1:0.00} h\n{2} h 이상 비율  {3:0.0}–{4:0.0}%\n주변동 {5}개 반영",means.Min(),means.Max(),Target,lit.Min(),lit.Max(),shade.Length);Component.Message=F("≥ {0} h",Target);
