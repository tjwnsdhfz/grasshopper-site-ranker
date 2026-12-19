Component.Message="";
GFA=Footprints=Units=Blocks=Floors=new object[0];
if(Empty(Layouts)||string.IsNullOrEmpty(Layouts[0])||SiteArea<=0)return;
var area=new List<double>();var coverage=new List<double>();var units=new List<int>();var count=new List<int>();var high=new List<int>();
foreach(var line in Layouts){
 var p=Parts(line);
 area.Add(p.Sum(v=>v[4]*v[5]*v[7]));coverage.Add(p.Sum(v=>v[4]*v[5]));
 units.Add((int)p.Sum(v=>v[6]*v[7]));count.Add(p.Select(v=>v[0]).Distinct().Count());high.Add((int)p.Max(v=>v[7]));
}
GFA=area;Footprints=coverage;Units=units;Blocks=count;Floors=high;
Info=F("세대수  {0}–{1}\n연면적  {2:N0}–{3:N0} ㎡\n주동  {4}–{5}동",units.Min(),units.Max(),area.Min(),area.Max(),count.Min(),count.Max());Component.Message=F("Max {0}",units.Max());
