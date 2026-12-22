// Rank is immutable. Translate every piece of a building together, in local metres.
Component.Message="";
Result=Summary=Metrics=new object[0];
if(string.IsNullOrEmpty(Layout)||string.IsNullOrEmpty(SunRays)||string.IsNullOrEmpty(ViewRays))return;
var obs=Include&&!Empty(Shadows)?Shadows.Select(s=>Numbers(s)).ToArray():new double[0][];
var sun=Parts(SunRays);var view=Parts(ViewRays);
var p=Parts(Layout);
Func<string,double[]> hours=s=>Light.Assess(s,sun,Storey,Sill,obs,false);
Func<string,double> open=s=>100*Light.Assess(s,view,Storey,Sill,obs,true).Average()/view.Length;
var original=hours(Layout);
var ids=p.SelectMany(z=>Enumerable.Repeat((int)z[0],(int)(z[6]*z[7]))).ToArray();
if(ids.Length!=original.Length){Issue("Unit order mismatch");return;}
int tested=0;
var log=new List<string>();
string current=Layout;
var h=original;
var watch=System.Diagnostics.Stopwatch.StartNew();
Func<double[],int> count=a=>a.Count(t=>t<Target);
Func<double[],double> deficit=a=>a.Sum(t=>Math.Max(0,Target-t));
// The limit is cumulative: every accepted step is compared with the original rank.
double v0=open(Layout);
double floor=LimitView?v0-Math.Max(0,MaxLoss):double.NegativeInfinity;
int held=0;
if(Apply && count(h)>0 && !Empty(Slots)){
 var bank=Slots.Select(s=>Parts(s)).ToArray();
 for(int round=0;round<Passes && count(h)>0;round++){
  string winner=null,move="";
  double[] best=h;double travel=double.MaxValue;
  var weak=ids.Where((id,i)=>h[i]<Target).Distinct().Take(6);
  // Discrete options are already boundary/setback checked by stage 04.
  var choices=new Dictionary<int,List<double[]>>();
  foreach(int id in ids.Distinct()){
   var block=p.Where(q=>q[0]==id).ToArray();

   var matches=bank.Where(s=>s.Length==block.Length && s.Select((q,k)=>
    q[1]==block[k][1] && q[6]==block[k][6] &&
    Math.Abs(q[4]-block[k][4])+Math.Abs(q[5]-block[k][5])<1e-7 &&
    Math.Abs(q[2]-s[0][2]-block[k][2]+block[0][2])+Math.Abs(q[3]-s[0][3]-block[k][3]+block[0][3])<1e-7).All(v=>v)).ToArray();
   Func<double[][],double> dist=s=>Sq(s[0][2]-block[0][2])+Sq(s[0][3]-block[0][3]);
   var home=matches.FirstOrDefault(s=>dist(s)<1e-12);
   choices[id]=new List<double[]>();
   if(home==null)continue;
   // Slot header identifies the parcel (constant for a single custom boundary).
   foreach(var slot in matches.Where(s=>s[0][0]==home[0][0] && dist(s)>1e-12 && dist(s)<=Sq(Radius)+1e-8).OrderBy(dist)){
    choices[id].Add(new double[]{id,slot[0][2]-block[0][2],slot[0][3]-block[0][3]});
   }
  }
  Func<double[],double[],bool> fits=(a,b)=>{
    double x=Math.Max(a[2]-b[2]-b[4],b[2]-a[2]-a[4]);
    double y=Math.Max(a[3]-b[3]-b[5],b[3]-a[3]-a[5]);
    return !(x< -1e-9&&y< -1e-9) && Sq(Math.Max(x,0))+Sq(Math.Max(y,0))>=Sq(Math.Max(0,Gap-1e-9));
  };
  Func<double[],double[],double[]> shift=(q,m)=>{
    var z=(double[])q.Clone();z[2]+=m[1];z[3]+=m[2];return z;
  };
  int startCount=tested;
  foreach(int id in weak){
   var origin=p.First(q=>q[0]==id);
   var neighbors=ids.Distinct().Where(j=>j!=id).OrderBy(j=>p.Where(q=>q[0]==j).Min(q=>Sq(q[2]-origin[2])+Sq(q[3]-origin[3]))).Take(4);
   var near=neighbors.ToArray();
   var groups=new List<int[]>{new int[]{id}};
   foreach(int j in near)groups.Add(new int[]{id,j});
   for(int j=0;j<near.Length;j++)for(int k=j+1;k<near.Length;k++)groups.Add(new int[]{id,near[j],near[k]});
   foreach(var group in groups){
    var fixedParts=p.Where(q=>!group.Contains((int)q[0])).ToArray();
    var options=group.Select(j=>choices[j].Where(m=>p.Where(q=>q[0]==j).All(q=>fixedParts.All(z=>fits(shift(q,m),z)))).Take(group.Length==3?18:48).ToArray()).ToArray();
    if(options.Any(a=>a.Length==0))continue;
    int runs=0;
    foreach(var first in options[0]){
     foreach(var partner in group.Length>1?options[1]:new double[][]{null}){
      foreach(var third in group.Length>2?options[2]:new double[][]{null}){
       var moves=new double[][]{first,partner,third}.Take(group.Length).ToArray();
       var trial=p.Select(q=>{int ix=Array.IndexOf(group,(int)q[0]);return ix<0?q:shift(q,moves[ix]);}).ToArray();
       var moved=trial.Where(q=>group.Contains((int)q[0])).ToArray();
       if(moved.Any(q=>moved.Any(z=>z[0]>q[0]&&!fits(q,z))))continue;
       double distance=moves.Sum(m=>Sq(m[1])+Sq(m[2]));
       string text=Rows(trial);var next=hours(text);tested++;runs++;
      if(next.Length!=h.Length || next.Where((v,k)=>v<Math.Min(Target,h[k])).Any() || next.Sum()<h.Sum())goto NextTrial;
      if(deficit(next)>=deficit(h))goto NextTrial;
      if(count(next)>count(best) || (count(next)==count(best) && (deficit(next)>deficit(best) ||
        (deficit(next)==deficit(best) && (next.Sum()<best.Sum() || (next.Sum()==best.Sum() && distance>=travel))))))goto NextTrial;
      if(LimitView && open(text)<floor-1e-9){held++;goto NextTrial;}
      winner=text;best=next;travel=distance;
       move=string.Join(" / ",moves.Select(m=>F("B{0} ({1:0.##}, {2:0.##})",m[0],m[1],m[2])));
       NextTrial:
       if(runs>=450 || tested-startCount>=4000)break;
      }
      if(runs>=450 || tested-startCount>=4000)break;
     }
     if(runs>=450 || tested-startCount>=4000)break;
    }
    if(tested-startCount>=4000)break;
   }
   if(tested-startCount>=4000)break;
  }
  if(winner==null)break;
  current=winner;h=best;p=Parts(current);log.Add(move);
 }
}
double v1=current==Layout?v0:open(current);
string status=!Apply?"OFF":log.Count==0?"UNCHANGED":string.Join("\n",log);
if(Apply&&LimitView)status=F("View limit  >= {0:0.00}%   /   {1} held back\n",floor,held)+status;
Result=current;
Metrics=new string[]{"Stage,Units,Below,Mean_h,View_pct,Deficit_h",F("Base,{0},{1},{2},{3},{4}",original.Length,count(original),original.Average(),v0,deficit(original)),F("Preview,{0},{1},{2},{3},{4}",h.Length,count(h),h.Average(),v1,deficit(h))};
Summary=F("{0} units  /  {1} trials  /  {2} ms\nBelow {3} h   {4} → {5}\nMean   {6:0.000} → {7:0.000} h\nView   {8:0.00} → {9:0.00}%\n{10}",h.Length,tested,watch.ElapsedMilliseconds,Target,count(original),count(h),original.Average(),h.Average(),v0,v1,status);
Component.Message=F("{0} → {1} below",count(original),count(h));