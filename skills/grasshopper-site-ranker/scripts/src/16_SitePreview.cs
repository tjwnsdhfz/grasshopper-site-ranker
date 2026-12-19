var g=new List<GeometryBase>();var c=new List<System.Drawing.Color>();
if(Dots&&!Empty(Grid))foreach(var q in Grid){g.Add(new Rhino.Geometry.Point(q));c.Add(System.Drawing.Color.LightSlateGray);}
if(Valid&&!Empty(Allowed))foreach(var q in Allowed){g.Add(new Rhino.Geometry.Point(q));c.Add(System.Drawing.Color.Teal);}
if(Vectors){
 var start=Basis.Origin;
 if(!Empty(Sun))foreach(var d in Sun){g.Add(new LineCurve(start,start+d*(Unit*28)));c.Add(System.Drawing.Color.OrangeRed);}
 if(!Empty(View))foreach(var d in View){g.Add(new LineCurve(start,start+d*(Unit*33)));c.Add(System.Drawing.Color.RoyalBlue);}
}
Geometry=g;Colours=c;Component.Message=g.Count==0?"OFF":F("{0} items",g.Count);
