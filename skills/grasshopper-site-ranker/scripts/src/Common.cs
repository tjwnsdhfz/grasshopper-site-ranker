private static readonly System.Globalization.CultureInfo CI=System.Globalization.CultureInfo.InvariantCulture;
private string F(string txt, params object[] args){return string.Format(CI,txt,args);}
private string Line(params double[] row){return string.Join(",",row.Select(v=>v.ToString("R",CI)));}
private double[] Numbers(string line){return line.Split(',').Select(v=>double.Parse(v,CI)).ToArray();}
private double[][] Parts(string input){return input.Split(';').Select(s=>Numbers(s)).ToArray();}
private string Rows(IEnumerable<double[]> input){return string.Join(";",input.Select(a=>Line(a)));}
private void Issue(string s){Component.AddRuntimeMessage(Grasshopper.Kernel.GH_RuntimeMessageLevel.Warning,s);}
private double U(){return Rhino.RhinoMath.UnitScale(Rhino.UnitSystem.Meters,RhinoDocument.ModelUnitSystem);}
private double Sq(double d){return d*d;}
private bool Empty<T>(List<T> a){return a==null||a.Count==0;}
