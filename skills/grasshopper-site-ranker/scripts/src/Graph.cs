// Keep every chart bound to its owner document. Ignore delayed clicks after a new solve.
private RankingWindow win;
private long generation;
private bool IsActiveStudy(Grasshopper.Kernel.GH_Document doc)
{
 return doc!=null && Grasshopper.Instances.ActiveDocument==doc && doc.Enabled
        && Component.OnPingDocument()==doc && !Component.Locked;
}
private void OpenGraph(double[][] matrix,string[] notes,int selected,int total)
{
 var obj=Component;
 var doc=obj.OnPingDocument();
 long version=++generation;
 if(win==null || win.IsDisposed){
  win=new RankingWindow();
  var local=win;
  var timer=new System.Windows.Forms.Timer();
  timer.Interval=350;
  timer.Tick+=delegate {
   if(doc==null || obj.OnPingDocument()!=doc || obj.Locked ||
      !Grasshopper.Instances.DocumentServer.Contains(doc)){
     local.Close();return;
   }
   if(!IsActiveStudy(doc)){if(local.Visible)local.Hide();return;}
   if(!local.Visible)local.Show();
  };
  local.FormClosed+=delegate{timer.Stop();timer.Dispose();};
  timer.Start();
 }
 win.UpdateData(matrix,notes,selected,total,delegate(int r){
   if(!IsActiveStudy(doc) || version!=generation)return;
   doc.ScheduleSolution(5,delegate(Grasshopper.Kernel.GH_Document current){
     if(current!=doc || version!=generation || !IsActiveStudy(doc) ||
        win==null || win.IsDisposed || !win.Visible)return;
     var param=obj.Params.Input[0];
     if(param.SourceCount!=1)return;
     var slider=param.Sources[0] as Grasshopper.Kernel.Special.GH_NumberSlider;
     if(slider==null || (int)slider.CurrentValue==r)return;
     slider.SetSliderValue((decimal)r);
     slider.ExpireSolution(false);
   });
 });
 if(!win.Visible && IsActiveStudy(doc))win.Show();
}
private void CloseGraph(){
 ++generation;
 if(win!=null&&!win.IsDisposed)win.Close();
 win=null;
}
