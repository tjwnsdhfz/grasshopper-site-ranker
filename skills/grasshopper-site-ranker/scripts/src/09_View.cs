Component.Message="";
Openness=new object[0];
if(Empty(Layouts)||string.IsNullOrEmpty(Layouts[0])||string.IsNullOrEmpty(Rays)||Sill>=Storey)return;
var shade=Include && !Empty(Shadows)?Shadows.Select(s=>Numbers(s)).ToArray():new double[0][];
var rays=Parts(Rays);var open=new double[Layouts.Count];
var par=new System.Threading.Tasks.ParallelOptions();par.MaxDegreeOfParallelism=4;
System.Threading.Tasks.Parallel.For(0,Layouts.Count,par,delegate(int i){
 var v=Light.Assess(Layouts[i],rays,Storey,Sill,shade,true);
 open[i]=100.0*v.Average()/7.0;
});
Openness=open;
Info=F("열린 시선  {0:0.0}–{1:0.0}%\n시야 거리 {2} m  ·  표본당 7개",open.Min(),open.Max(),rays[0][3]);Component.Message=F("{0} m",rays[0][3]);
