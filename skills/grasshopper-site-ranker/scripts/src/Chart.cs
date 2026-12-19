// Embedded in the Grasshopper C# script. No forms, timers or hooks survive Close().
public class RankingWindow : System.Windows.Forms.Form
{
    private string notice;
    public void Status(string message) {
        notice=message;
        Refresh();
    }
    private double[][] data = new double[0][];
    private string[] notes = new string[0];
    private int selected = -1, hover = -1, available;
    private System.Action<int> picked;
    private readonly double[] lo = new double[9], hi = new double[9];
    private readonly string[] titles = { "순위", "세대수", "용적률", "건폐율", "동 수", "최고 층수", "조망", "일조 충족률", "평균 일조" };
    private readonly string[] units = { "위", "세대", "%", "%", "동", "층", "%", "%", "h" };
    private static readonly System.Drawing.Color blue = System.Drawing.Color.FromArgb(20,99,215);
    private static readonly System.Drawing.Color ink = System.Drawing.Color.FromArgb(17,26,38);
    private static readonly System.Drawing.Color muted = System.Drawing.Color.FromArgb(91,106,122);
    private static readonly System.Drawing.Color rule = System.Drawing.Color.FromArgb(214,222,231);
    private static readonly System.Globalization.CultureInfo inv = System.Globalization.CultureInfo.InvariantCulture;
    public RankingWindow()
    {
        Text = "Site Ranker   /   Grasshopper";
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        ClientSize = new System.Drawing.Size(1080,420);
        MinimumSize = new System.Drawing.Size(880,450);
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        DoubleBuffered = true;
        ResizeRedraw = true;
        KeyPreview = true;
        ShowIcon = false;
        ShowInTaskbar = false;
        BackColor = System.Drawing.Color.White;
    }

    // Offsets for rank 1..15 correspond to the first value in each row, not an option ID.
    public void UpdateData(double[][] rows, string[] summaries, int selectedRank, int total, System.Action<int> pick)
    {
        if (IsDisposed) return;
        notice=null;
        var valid = new System.Collections.Generic.List<double[]>();
        var descriptions = new System.Collections.Generic.List<string>();
        int next = -1;
        for (int i=0; rows!=null && i<rows.Length && valid.Count<15; i++) {
            double[] r = rows[i];
            if (r==null || r.Length!=9 || r[0]<1 || r[0]>15 || (int)r[0]!=r[0]) continue;
            bool ok=true;
            for (int j=0;j<9;j++) if (double.IsNaN(r[j]) || double.IsInfinity(r[j])) ok=false;
            if (!ok) continue;
            if ((int)r[0]==selectedRank) next=valid.Count;
            valid.Add((double[])r.Clone());
            descriptions.Add(summaries!=null && i<summaries.Length ? summaries[i] ?? "" : "");
        }
        data=valid.ToArray(); notes=descriptions.ToArray();
        selected=next; available=System.Math.Max(total,data.Length); picked=pick; hover=-1;
        for(int j=0;j<9;j++) {
            lo[j]=double.MaxValue; hi[j]=double.MinValue;
            for (int i=0;i<data.Length;i++) {
                lo[j]=System.Math.Min(lo[j],data[i][j]);
                hi[j]=System.Math.Max(hi[j],data[i][j]);
            }
        }
        Invalidate();
    }

    public void Pick(int rank)
    {
        if(IsDisposed) return;
        for (int i=0;i<data.Length;i++) if ((int)data[i][0]==rank) {
            selected=i; hover=-1;
            Invalidate();
            System.Action<int> call=picked;
            if(call!=null) call(rank);
            return;
        }
    }

    private float X(int j) { return 59f + (ClientSize.Width-124f)*j/8f; }
    private const float top=113f;
    private float BottomY { get { return ClientSize.Height-88f; } }
    private float Y(int i,int j) {
        double v=hi[j]-lo[j]<1e-10 ? 0.5 : (data[i][j]-lo[j])/(hi[j]-lo[j]);
        return top+(BottomY-top)*(float)(j==0?v:1-v);
    }
    private string Val(int j,double val,bool withUnit) {
        string fmt=(j==8||j==2||j==3)?"0.00":(j==6||j==7)?"0.0":"#,0";
        return val.ToString(fmt,inv)+(withUnit?units[j]:"");
    }
    private int Hit(int mx,int my) {
        if (mx<6 || mx>ClientSize.Width-10 || my<top-10 || my>BottomY+10) return -1;
        int result=-1; double best=10*10;
        for(int i=0;i<data.Length;i++){
            if(mx<=X(0)) {
                double d=my-Y(i,0);
                if(d*d<best){result=i;best=d*d;}
                continue;
            }
            for(int j=1;j<9;j++) {
                double ax=X(j-1), ay=Y(i,j-1), dx=X(j)-ax, dy=Y(i,j)-ay;
                double t=((mx-ax)*dx+(my-ay)*dy)/(dx*dx+dy*dy);
                t=System.Math.Max(0,System.Math.Min(1,t));
                double xx=mx-ax-t*dx, yy=my-ay-t*dy, ds=xx*xx+yy*yy;
                if(ds<best){result=i;best=ds;}
            }
        }
        return result;
    }

    protected override void OnMouseMove(System.Windows.Forms.MouseEventArgs e) {
        base.OnMouseMove(e); int h=Hit(e.X,e.Y);
        if(h!=hover){hover=h;Cursor=hover<0?System.Windows.Forms.Cursors.Default:System.Windows.Forms.Cursors.Hand;Invalidate();}
    }
    protected override void OnMouseLeave(System.EventArgs e) {
        base.OnMouseLeave(e);hover=-1;Cursor=System.Windows.Forms.Cursors.Default;Invalidate();
    }
    protected override void OnMouseClick(System.Windows.Forms.MouseEventArgs e) {
        base.OnMouseClick(e);
        int h=Hit(e.X,e.Y);
        if (e.Button==System.Windows.Forms.MouseButtons.Left && h>=0) Pick((int)data[h][0]);
    }
    protected override void OnKeyDown(System.Windows.Forms.KeyEventArgs e) { var key=e.KeyCode;
        if(data.Length>0 && (key==System.Windows.Forms.Keys.Up || key==System.Windows.Forms.Keys.Down)){
            int k=selected<0?0:System.Math.Max(0,System.Math.Min(data.Length-1,selected+(key==System.Windows.Forms.Keys.Down?1:-1)));
            Pick((int)data[k][0]); e.Handled=true;return;
        }
        base.OnKeyDown(e);
    }
    protected override void Dispose(bool disposing) {
        if(disposing) picked=null;
        base.Dispose(disposing);
    }
    private static System.Drawing.Font F(float size,bool bold) {
        return new System.Drawing.Font("Malgun Gothic",size,bold?System.Drawing.FontStyle.Bold:System.Drawing.FontStyle.Regular,System.Drawing.GraphicsUnit.Pixel);
    }
    private static void Label(System.Drawing.Graphics g,string t,System.Drawing.Font f,System.Drawing.Color color,float centerX,float centerY,float width) {
        using(var b=new System.Drawing.SolidBrush(color))
        using(var sf=new System.Drawing.StringFormat()) {
            sf.Alignment=System.Drawing.StringAlignment.Center;
            sf.LineAlignment=System.Drawing.StringAlignment.Center;
            sf.FormatFlags=System.Drawing.StringFormatFlags.NoWrap;
            sf.Trimming=System.Drawing.StringTrimming.EllipsisCharacter;
            g.DrawString(t,f,b,new System.Drawing.RectangleF(centerX-width/2,centerY-14,width,28),sf);
        }
    }
    private void TraceRow(System.Drawing.Graphics g,int i,System.Drawing.Color c,float weight,bool dots) {
        var pts=new System.Drawing.PointF[9];
        for(int j=0;j<9;j++) pts[j]=new System.Drawing.PointF(X(j),Y(i,j));
        using(var pen=new System.Drawing.Pen(c,weight)) {
            pen.LineJoin=System.Drawing.Drawing2D.LineJoin.Round;
            g.DrawLines(pen,pts);
            if(dots) using(var b=new System.Drawing.SolidBrush(c)){
                foreach(var p in pts) {
                    g.FillEllipse(System.Drawing.Brushes.White,p.X-5,p.Y-5,10,10);
                    g.FillEllipse(b,p.X-3.6f,p.Y-3.6f,7.2f,7.2f);
                }
            }
        }
    }
    protected override void OnPaint(System.Windows.Forms.PaintEventArgs e) {
        base.OnPaint(e);
        var g=e.Graphics; int w=ClientSize.Width,h=ClientSize.Height;
        g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        using(var title=F(16,true)) using(var regular=F(13,false)) using(var bold=F(13,true))
        using(var tiny=F(11,false)) using(var value=F(14,true))
        using(var axis=new System.Drawing.Pen(rule,1))
        using(var faint=new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(244,248,253)))
        using(var blueBrush=new System.Drawing.SolidBrush(blue)){
            g.FillRectangle(blueBrush,17,14,4,16);
            Label(g,"배치안 비교",title,ink,74,22,100);
            Label(g,"상위 "+data.Length+"안   /   전체 "+available.ToString("#,0",inv)+"안",regular,muted,240,22,218);
            if(data.Length>0) Label(g,"선택한 안",bold,blue,w-330,22,84);
            Label(g,"충족률은 기준 시간 이상 세대 비율",regular,muted,w-150,22,281);
            g.DrawLine(axis,16,43,w-16,43);
            if(data.Length==0){Label(g,notice??"조건에 맞는 배치안이 없습니다.",title,muted,w/2,h/2,w-48);
                for(int j=0;j<9;j++)Label(g,titles[j],bold,ink,X(j),66,X(1)-X(0));
                return;}
            float col=X(1)-X(0);
            for(int j=0;j<9;j++){
                float x=X(j);
                Label(g,titles[j],bold,ink,x,59,col);
                if(selected>=0) Label(g,Val(j,data[selected][j],true),value,blue,x,79,col);
                g.DrawLine(axis,x,top,x,BottomY);
                for(int k=0;k<=4;k++){float y=top+(BottomY-top)*k/4;g.DrawLine(axis,x-3,y,x+3,y);}
                if(j>0 && hi[j]-lo[j]>1e-10) {
                    Label(g,Val(j,hi[j],false),tiny,muted,x,99,col);
                    Label(g,Val(j,lo[j],false),tiny,muted,x,BottomY+14,col);
                }
            }
            for(int i=0;i<data.Length;i++){
                var c=i==selected?blue:i==hover?ink:muted;
                float y=Y(i,0);
                if(i==selected) g.FillRectangle(blueBrush,11,y-7.3f,30,14.6f);
                Label(g,((int)data[i][0]).ToString(inv),i==selected||i==hover?bold:tiny,i==selected?System.Drawing.Color.White:c,26,y,30);
                if(i!=selected && i!=hover) TraceRow(g,i,System.Drawing.Color.FromArgb(155,166,176,187),1.25f,false);
            }
            if(selected>=0) TraceRow(g,selected,blue,2.7f,true);
            if(hover>=0 && hover!=selected){
                TraceRow(g,hover,ink,2.1f,true);
                for(int j=1;j<9;j++){
                    float u=X(j),v=Y(hover,j);
                    string s=Val(j,data[hover][j],true);
                    float tw=System.Math.Min(col-5,g.MeasureString(s,bold).Width+9);
                    float offset=(v>top+24)?-16:16;
                    g.FillRectangle(System.Drawing.Brushes.White,u-tw/2,v+offset-9,tw,18);
                    Label(g,s,bold,ink,u,v+offset,tw);
                }
            }
            g.FillRectangle(faint,14,h-58,w-28,46);
            string key=selected>=0 ? "선택   "+Val(0,data[selected][0],true) : "선택";
            Label(g,key,bold,blue,69,h-36,99);
            g.DrawLine(axis,124,h-47,124,h-23);
            if(selected>=0) Label(g,notes[selected],value,ink,135+(w-157)/2f,h-36,w-157);
            else Label(g,"현재 안은 표시된 순위에 없습니다. 선이나 순위를 클릭하세요.",regular,muted,w/2,h-36,w-170);
        }
    }
}
