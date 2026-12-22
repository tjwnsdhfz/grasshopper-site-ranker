# -*- coding: utf-8 -*-
# Rhino 8 / IronPython 2.7 / self-contained Grasshopper definition.
import System, os, json, codecs
import System.Drawing as D
import Rhino, Grasshopper as gh
import Grasshopper.Kernel as K
import Grasshopper.Kernel.Special as S
import Grasshopper.Kernel.Parameters.Hints as H
from Grasshopper.GUI.Base import GH_SliderAccuracy
def readsource(folder,name):
 with codecs.open(os.path.join(folder,name),'r','utf-8-sig') as f:return f.read()

def create(folder,graph=True):
 doc=K.GH_Document()
 nodes={};ports={};pos={};state=[0,0,0,None];items=[]
 proxies=json.loads(readsource(folder,'Native.json'))
 def make(id):
  obj=gh.Instances.ComponentServer.EmitObject(System.Guid(id))
  if obj is None:raise RuntimeError('Missing Grasshopper component '+str(id))
  return obj
 def add(key,o,x,y,w=0,h=0):
  x+=state[0]
  if not o.Attributes:o.CreateAttributes()
  o.Attributes.Pivot=D.PointF(x,y)
  if w:o.Attributes.Bounds=D.RectangleF(x,y,w,h)
  doc.AddObject(o,False)
  if key:
   nodes[key]=o;pos[key]=x
   if hasattr(o,'Params'):
    for i,p in enumerate(o.Params.Output):
     ports[key+'.'+str(i)]=p;ports[key+'.'+p.NickName]=p
     if not i:ports[key]=p
   else:ports[key]=o
  items.append(o)
  return o
 def connect(p,src,x):
  if not src:return
  p.AddSource(ports[src])
  d=x+state[0]-pos[src.split('.')[0]]
  if d>1620:p.WireDisplay=K.GH_ParamWireDisplay.hidden
  elif d>740:p.WireDisplay=K.GH_ParamWireDisplay.faint
 def annot(title,x,y,size=17):
  o=S.GH_Scribble();o.Text=title
  o.Font=D.Font('Malgun Gothic',System.Single(size),D.FontStyle.Bold,D.GraphicsUnit.Point)
  return add(None,o,x,y)
 def panel(key,title,txt,x,y,w,h,src=None,rgb=(247,249,249),font=10):
  a=S.GH_Panel();a.NickName=title;a.UserText=txt
  a.Properties.Multiline=True
  a.Properties.DrawIndices=False;a.Properties.DrawPaths=False
  a.Properties.Colour=D.Color.FromArgb(255,*rgb)
  a.Properties.Font=D.Font('Malgun Gothic',System.Single(font),D.FontStyle.Regular,D.GraphicsUnit.Point)
  add(key,a,x,y,w,h)
  if src:connect(a,src,x)
  return a
 def end():
  if not items:return
  g=S.GH_Group();g.NickName=state[3];g.Colour=D.Color.FromArgb(74,*state[2])
  g.Border=S.GH_GroupBorder.Box
  for o in items:g.AddObject(o.InstanceGuid)
  g.CreateAttributes();doc.AddObject(g,False)
  del items[:]
  state[0]+=state[1]+74
 def section(num,title,tag,guide,col,w=610):
  end()
  state[1:]=[w,col,tag]
  titleView=gh.GUI.Canvas.GH_NamedView(num+'   '+title,D.PointF(state[0]+w*.5,478),.84,gh.GUI.Canvas.GH_NamedViewType.center)
  doc.Properties.ViewList.Add(titleView)
  annot(num+u'   '+title,10,5,22)
  panel(None,tag,guide,0,60,w,106,None,(251,251,248),10)
 def slide(key,txt,x,y,low,hi,val,dp=0,w=230):
  a=S.GH_NumberSlider();a.NickName=txt
  a.Slider.Type=GH_SliderAccuracy.Float if dp else GH_SliderAccuracy.Integer
  a.Slider.DecimalPlaces=dp
  a.Slider.Minimum=System.Decimal(low);a.Slider.Maximum=System.Decimal(hi)
  a.SetSliderValue(System.Decimal(val))
  return add(key,a,x,y,w,22)
 def choose(key,txt,x,y,vals,sel=0,multi=False):
  a=S.GH_ValueList();a.NickName=txt
  a.ListMode=S.GH_ValueListMode.CheckList if multi else S.GH_ValueListMode.DropDown
  a.ListItems.Clear()
  for i,label in enumerate(vals):
   n=(1<<i) if multi else i
   e=S.GH_ValueListItem(label,str(n));e.Selected=multi or n==sel
   a.ListItems.Add(e)
  return add(key,a,x,y)
 def toggle(key,txt,x,y,flag):
  a=S.GH_BooleanToggle();a.NickName=txt;a.Value=flag
  return add(key,a,x,y)
 def param(key,title,kind,x,y,src=None):
  a=getattr(K.Parameters,'Param_'+kind)();a.NickName=title;a.Optional=True
  if hasattr(a,'Hidden'):a.Hidden=True
  add(key,a,x,y)
  if src:connect(a,src,x)
  return a
 def swatch(key,x,y,rgb):
  a=S.GH_ColourSwatch();a.SwatchColour=D.Color.FromArgb(255,*rgb)
  return add(key,a,x,y)
 def hist(key,label,x,y,w,h,src,rgb):
  annot(label,x+5,y-47,12)
  a=S.GH_QuickGraph();a.Optional=True
  add(key,a,x,y,w,h); connect(a,src,x)
  return a
 def native(key,name,x,y,sources):
  o=make(proxies[name]);o.NickName=name
  if hasattr(o,'Hidden'):o.Hidden=name!='Custom Preview'
  add(key,o,x,y)
  for j,src in enumerate(sources.split()):
   p=o.Params.Input[j];connect(p,src,x)
  return o
 def cs(key,idx,txt,x,y,inputs,outs,sources,extra=''):
  comp=make('a9a8ebd2-fff5-4c44-a8f5-739736d129ba')
  comp.NickName=txt
  hints={'i':H.GH_IntegerHint_CS,'d':H.GH_DoubleHint_CS,'b':H.GH_BooleanHint_CS,'s':H.GH_StringHint_CS,'p':H.GH_Point3dHint,'m':H.GH_BrepHint,'c':H.GH_CurveHint,'r':H.GH_IntervalHint,'f':H.GH_PlaneHint,'v':H.GH_Vector3dHint,'k':H.GH_ColorHint}
  assert len(inputs.split())==len(sources.split()),key
  for k,side,names in [(0,K.GH_ParameterSide.Input,inputs),(1,K.GH_ParameterSide.Output,outs)]:
   ps=comp.Params.Input if not k else comp.Params.Output
   for i,token in enumerate(names.split()):
    if ps.Count<=i+k:
     p=comp.CreateParameter(side,ps.Count)
     if k:comp.Params.RegisterOutputParam(p)
     else:comp.Params.RegisterInputParam(p)
    p=ps[i+k];p.Name=p.NickName=token.split(':')[0]
    if not k:
     t=token.split(':')[1];p.TypeHint=hints[t.lower()]()
     p.Access=K.GH_ParamAccess.list if t.isupper() else K.GH_ParamAccess.item
     p.Optional=True
  comp.VariableParameterMaintenance();comp.Params.OnParametersChanged()
  code=comp.ScriptSource.Duplicate();code.CustomUsing=True;code.UsingCode="using System.Linq;\n"
  code.ScriptCode=readsource(folder,idx+'.cs')
  code.AdditionalCode='\n\n'.join(readsource(folder,p+'.cs') for p in ['Common']+extra.split())
  comp.ScriptSource=code
  add(key,comp,x,y)
  for j,src in enumerate(sources.split()):
   p=comp.Params.Input[j]
   connect(p,src,x)
   if src in ['site','keep','near']:p.DataMapping=K.GH_DataMapping.Flatten
   if idx=='01_Input' and j>0:p.WireDisplay=K.GH_ParamWireDisplay.faint
   if idx=='16_SitePreview' and j in (1,3,6,7):p.WireDisplay=K.GH_ParamWireDisplay.hidden
  comp.Hidden=True
  return comp
 blue=(77,161,201);green=(69,183,153);gold=(231,173,71);violet=(154,135,211);red=(226,134,102)
 pale=(229,242,252);mint=(219,242,231);cream=(255,243,213);lilac=(239,234,251)
 def read(key,title,src,x=282,y=758,w=312,h=130,color=pale):
  return panel(key,title,'',x,y,w,h,src,color,11)
 def note(title,txt,w=610):
  panel(None,title,txt,0,951,w,132,None,(246,247,242),10)
 def measure(key,src,label,x,y):
  native(key+'B','Bounds',x,y,src)
  native(key+'D','Deconstruct Domain',x+158,y,key+'B')
  read(key+'Lo',label+u'  /  MIN',key+'D.0',x+287,y-72,155,58)
  read(key+'Hi',label+u'  /  MAX',key+'D.1',x+287,y+10,155,58)
 section('01',u'대지 선택과 외부 참조','A1    /    SITE INPUT',u'목록에서 대지를 고릅니다. 01–06은 가상 대지, 07은 Rhino 직접 입력입니다.\n아래 입력을 우클릭해 대지 한 개와 필요한 제외 영역·주변동을 지정합니다. 주변동은 차폐만 반영합니다.',blue)
 choose('example',u'대지',84,278,[r[0] for r in json.loads(readsource(folder,'Examples.json'))]+[u'07  직접 입력'],3)
 annot(u'경계  /  Site',24,349,11)
 annot(u'제외  /  KeepOut',24,424,11)
 annot(u'주변동  /  Context',24,499,11)
 panel(None,u'직접 입력',u'07에서만 사용합니다.\n제외 영역과 주변동은 선택입니다.',7,610,215,118,None,(249,249,247),10)
 param('site',u'Site  ·  대지 1개','Curve',186,370)
 param('keep',u'KeepOut  ·  제외 영역','Curve',186,445)
 param('near',u'Context  ·  주변동','Brep',186,520)
 cs('input','01_Input','Site',431,405,'Example:i Boundary:C KeepOut:C Context:M','Site Exclusions Surroundings Label Scale Info','example site keep near')
 read('siteinfo',u'경계 검사','input.Info',263,699,330,145)
 note('01   /   INPUT RULES',u'경계와 제외 영역은 같은 높이의 수평 폐합 폴리라인으로 그립니다.\n주변동은 Brep으로 연결합니다. 보존할 건물의 바닥선도 제외 영역에 연결하세요.\n모든 거리 슬라이더는 m입니다. Rhino 문서 단위에 맞춰 자동 변환됩니다.')
 section('02',u'면적과 배치 좌표계','A2    /    LOCAL FRAME',u'원본 경계의 무게중심을 원점으로 삼고, 배치 각도로 주동의 정면을 돌립니다.\n회전은 세계 +X에서 반시계 방향입니다. 각도 0°에서는 창이 +X를 향합니다.',blue,695)
 native('area','Area',96,268,'input.Site')
 native('per','Length',96,396,'input.Site')
 native('unit2','Multiplication',96,502,'input.Scale input.Scale')
 native('area_m','Division',282,345,'area unit2')
 native('per_m','Division',282,437,'per input.Scale')
 slide('angle',u'배치 각도 °',60,600,-180,180,0)
 cs('frame','02_Frame','Frame',545,433,'Site:c Centre:p Unit:d SiteArea:d Perimeter:d GridDegrees:d Exclusions:C Neighbors:M','Basis Polygon Avoid Shadows Proxies SpanX SpanY Info','input.Site area.1 input.Scale area_m per_m angle input.Exclusions input.Surroundings')
 read('areaP',u'대지 면적  /  ㎡','area_m',58,735,206,73)
 read('perP',u'둘레  /  m','per_m',58,831,206,73)
 read('frameP',u'측정값과 좌표계','frame.Info',361,735,312,170)
 note('02   /   METRES',u'Area 산출값을 문서 단위 배율의 제곱으로, Length는 배율로 나눕니다. 면적 분모는 전체 대지입니다.\n주변동은 회전 좌표계에 맞춘 바운딩 박스로 단순화합니다. 지형의 높이 변화는 반영하지 않습니다.',695)
 section('03',u'격자와 시작점','A3    /    SAMPLING',u'배치 좌표계의 가로·세로 범위를 등간격으로 나눕니다. 이동값은 격자 한 칸에 대한 비율입니다.\n대지가 좁으면 간격을 줄이거나 이동값을 바꿔 후보의 중심점을 조정하세요.',blue)
 slide('step',u'간격 m',26,322,1,25,6,1)
 slide('sx',u'X 이동',26,401,-.5,.5,0,2)
 slide('sy',u'Y 이동',26,480,-.5,.5,0,2)
 cs('grid','03_Grid','Grid',433,384,'XSpan:r YSpan:r Step:d ShiftX:d ShiftY:d Basis:f Unit:d','Xs Ys Points Info','frame.SpanX frame.SpanY step sx sy frame.Basis input.Scale')
 native('dotN','List Length',248,634,'grid.Points')
 read('dotP',u'격자점 수','dotN',369,591,210,85)
 read('gridP',u'샘플링 설정','grid.Info',275,760,311,118)
 note('03   /   GRID',u'격자점에는 대지 바깥 점도 포함됩니다. 다음 단계에서 주동 바닥 전체가 들어가는지 검사합니다.\n점이 3,500개보다 많으면 고정 시드로 최대 3,500개를 추출합니다. 16번에서 점을 볼 수 있습니다.')
 section('04',u'주동 유형과 배치 후보','B1    /    FOOTPRINTS',u'주동 유형과 층당 세대 수는 복수 선택할 수 있습니다. 격자점에 조합을 놓고 경계까지의 거리를 잽니다.\n제외 영역과 겹치는 조합은 제거합니다. 복합형은 두 개의 사각형으로 구성됩니다.',green,660)
 choose('types',u'주동',100,287,[u'판상형',u'복합형',u'타워형'],0,True)
 choose('combos',u'세대',100,418,[u'2호 조합',u'3호 조합',u'4호 조합'],0,True)
 slide('setback',u'외곽 이격 m',28,510,0,24,3,1)
 slide('depth',u'기준 깊이 m',28,569,7,21,10.8,1)
 slide('bay',u'세대 폭 m',28,628,4,13,8.6,1)
 cs('slots','04_Slots','Fit',488,430,'Polygon:s Avoid:S Xs:D Ys:D Types:I Combos:I Setback:d Depth:d Bay:d Basis:f Unit:d','Valid Centres Info','frame.Polygon frame.Avoid grid.Xs grid.Ys types combos setback depth bay frame.Basis input.Scale','Pack')
 native('validN','List Length',98,764,'slots.Valid')
 native('placeN','List Length',98,858,'slots.Centres')
 read('validP',u'주동 후보','validN',180,725,133,69,mint)
 read('placeP',u'서로 다른 위치','placeN',180,819,133,69,mint)
 read('slotsP',u'유형별 통과 수','slots.Info',361,735,286,150,mint)
 note('04   /   FIT TEST',u'유형과 조합을 각각 하나 이상 선택하세요. 주동마다 깊이·폭이 달라 같은 위치에서 여러 안이 나옵니다.\n가능한 위치가 적으면 이격을 줄이기 전에 격자 간격, 시작점, 배치 각도부터 확인하세요.',660)
 section('05',u'배치 조합과 밀도 제한','B2    /    PACKING',u'실행을 끈 채 조건을 조정한 후 켜세요. 동간격·층수·용적률·건폐율을 검사하며 여러 동을 조합합니다.\n같은 조건과 시드는 같은 결과를 만듭니다. 탐색 수는 생성할 고유 배치의 상한입니다.',green,660)
 toggle('run',u'탐색 실행',37,240,True)
 for ix,pars in enumerate([('maxB',u'최대 동 수',1,40,12,0),('low',u'최저층',1,40,3,0),('high',u'최고층',1,60,14,0),('farmax',u'용적률 %',20,1000,250,0),('bcrmax',u'건폐율 %',5,95,38,0),('gap',u'최소 동간격 m',0,40,6,1),('seed',u'시드',0,9999,42,0),('budget',u'탐색 수',64,4096,1024,0)]):
  slide(pars[0],pars[1],30,290+ix*53,*pars[2:])
 cs('pack','05_Pack','Pack',475,439,'Slots:S SiteArea:d RunStudy:b MaxBlocks:i Low:i High:i FARmax:d BCRmax:d Gap:d Seed:i Budget:i','Layouts Info','slots.Valid area_m run maxB low high farmax bcrmax gap seed budget','Pack')
 native('layoutN','List Length',128,802,'pack.Layouts')
 read('layoutP',u'고유 배치 수','layoutN',211,762,132,75,mint)
 read('packP',u'배치 조건','pack.Info',363,736,284,143,mint)
 note('05   /   SEARCH',u'가능한 조합을 제한된 횟수만 탐색합니다. 조건이 까다로우면 요청 수보다 적은 수의 안이 나옵니다.\n동간격은 서로 다른 주동의 바닥 외곽 사이 최단거리입니다. 설계 단계에서 정한 탐색 기준입니다.',660)
 section('06',u'면적 집계와 밀도 비교','B3    /    DENSITY',u'배치마다 바닥면적과 층수를 곱해 연면적을 구합니다. 대지면적의 1%로 나누면 백분율이 됩니다.\n아래 두 갈래에서 전체 배치의 용적률과 건폐율 범위를 비교합니다.',green,740)
 cs('area6','06_Area','Totals',143,286,'Layouts:S SiteArea:d','GFA Footprints Units Blocks Floors Info','pack.Layouts area_m')
 param('hundred','100 %','Number',85,482).SetPersistentData(100.0)
 native('pct','Division',234,478,'area_m hundred')
 native('far','Division',349,255,'area6.GFA pct')
 native('bcr','Division',349,395,'area6.Footprints pct')
 read('area6P',u'전체 배치 범위','area6.Info',450,253,275,151,mint)
 measure('far','far',u'용적률 %',143,633)
 measure('bcr','bcr',u'건폐율 %',143,827)
 note('06   /   FLOOR AREA',u'연면적과 건축면적은 직사각 매스 전체를 집계합니다. 지하, 공제 면적, 코어·주차 산정은 생략합니다.\n복합동의 두 매스는 하나의 동 번호로 집계합니다. 낮은 면적 기준으로도 탐색할 수 있습니다.',740)
 section('07',u'태양 위치와 조망 방향','C1    /    RAYS',u'세계 +X를 0°로 보고 진남의 방향을 지정합니다. 도면 위쪽이 북쪽이라면 진남을 −90°로 설정하세요.\n세대의 정면은 02의 배치 각도입니다. 두 각도의 차이로 태양의 상대 방향을 구합니다.',gold,690)
 slide('lat',u'위도 °',25,230,-85,85,35.85,2)
 choose('season',u'계절',105,302,[u'12월 지점',u'춘분 · 추분',u'6월 지점'])
 slide('south',u'진남 각도 °',25,372,-180,180,0)
 native('rel','Subtraction',355,397,'south angle')
 slide('start',u'시작 시각',25,461,4,11,8)
 slide('finish',u'종료 시각',25,516,13,20,16)
 slide('range',u'조망 거리 m',25,571,5,250,55)
 slide('cone',u'시야 반각 °',25,626,5,85,45)
 cs('sky','07_Sky','Rays',532,451,'Latitude:d Season:i RelativeSouth:d StartHour:i EndHour:i ViewRange:d HalfCone:d Basis:f','Sun Sight SunDirections ViewDirections Info','lat season rel start finish range cone frame.Basis','Light')
 native('sunN','List Length',98,801,'sky.SunDirections')
 read('sunNP',u'지평선 위 방향 수','sunN',190,761,155,80,cream)
 read('skyP',u'방향 표본','sky.Info',373,732,300,149,cream)
 note('07   /   SOLAR TIME',u'시각은 태양시입니다. 30분 구간의 가운데에서 태양을 표본 추출합니다. 위도는 북위가 양수입니다.\n조망은 창 전면의 지정한 반각 안에서 수평으로 뻗는 7개의 시선으로 평가합니다.',690)
 section('08',u'일조 시간과 기준 미달','C2    /    SUNLIGHT',u'세대마다 창 중심에 점을 놓습니다. 태양이 지평선 위에 있고 정면에서 가려지지 않으면 0.5시간을 더합니다.\n기준 시간에 못 미친 세대 수와 기준 이상 비율을 배치별로 계산합니다.',gold,645)
 slide('storey',u'층고 m',25,282,2.5,6,3.6,2)
 slide('sill',u'표본 높이 m',25,351,.4,2.4,1.5,2)
 toggle('include',u'주변동 반영',25,428,True)
 slide('target',u'기준 시간 h',25,513,.5,12,2,1)
 cs('sun','08_Sun','Solar',467,392,'Layouts:S Rays:s Storey:d Sill:d Include:b Shadows:S Target:d','MeanHours Below LitRate Info','pack.Layouts sky.Sun storey sill include frame.Shadows target','Light')
 native('meanSun','Average',115,633,'sun.MeanHours')
 read('meanP',u'전체 안 평균  /  h','meanSun',224,595,221,76,cream)
 hist('sunVis',u'배치별 평균 일조  /  h',21,765,275,139,'sun.MeanHours',gold)
 read('sunP',u'일조 분석 요약','sun.Info',342,758,293,144,cream)
 note('08   /   OCCLUSION',u'주변동 반영은 일조와 조망을 함께 바꿉니다. 15번의 주변동 표시는 화면에만 영향을 줍니다.\n단순 직육면체에 대한 누적 직사광 표본입니다. 연속 일조 시간, 법규 적합성, 날씨는 판정하지 않습니다.',645)
 section('09',u'조망 개방률','C3    /    SIGHT LINES',u'설정한 거리 안에서 다른 매스에 닿지 않는 수평 시선을 셉니다.\n세대별로 열린 시선 수를 7로 나누고, 모든 세대의 비율을 평균합니다.',gold)
 cs('view','09_View','Sight',181,304,'Layouts:S Rays:s Storey:d Sill:d Include:b Shadows:S','Openness Info','pack.Layouts sky.Sight storey sill include frame.Shadows','Light')
 read('viewP',u'전체 조망 범위','view.Info',314,265,272,116,cream)
 native('avgV','Average',170,472,'view.Openness')
 read('avgVP',u'전체 안 평균  /  %','avgV',329,440,210,74,cream)
 measure('vr','view.Openness',u'조망 %',97,629)
 hist('viewVis',u'배치별 개방률  /  %',30,794,528,125,'view.Openness',gold)
 note('09   /   VISIBILITY',u'거리와 반각을 고정하고 비교하세요. 조망값은 열린 방향의 비율입니다.\n수면이나 공원 같은 특정 경관의 가치, 실내에서 보이는 시야와 프라이버시는 별도 검토가 필요합니다.')
 section('10',u'최소 공급과 평가식','D1    /    RANKING',u'최대 세대수 대비 최소 비율을 먼저 적용하고, 통과한 안을 선택 기준으로 정렬합니다.\n가중 합계 모드에서만 아래 세 가중치가 적용됩니다. 합이 100이 아니어도 비율로 계산합니다.',violet,660)
 choose('goal',u'정렬 기준',125,283,[u'세대 수',u'평균 일조',u'조망 개방률',u'일조 기준 충족률',u'가중 합계'],4)
 slide('minsup',u'최소 공급 %',24,373,0,100,75)
 slide('wu',u'세대 가중치',24,468,0,100,50)
 slide('ws',u'일조 가중치',24,525,0,100,30)
 slide('wv',u'조망 가중치',24,582,0,100,20)
 cs('score','10_Score','Score',434,386,'Units:I Sun:D Views:D Lit:D Goal:i MinSupply:d Wunits:d Wsun:d Wview:d','Keys Indices Eligible Mode Info','area6.Units sun.MeanHours view.Openness sun.LitRate goal minsup wu ws wv')
 native('sort','Sort List',566,586,'score.Keys score.Indices')
 read('scoreP',u'공급 하한 적용','score.Info',343,739,292,144,lilac)
 native('sortedN','List Length',101,777,'sort.1')
 read('sortedP',u'정렬한 안','sortedN',197,739,120,80,lilac)
 note('10   /   WEIGHTS',u'세대수와 평균 일조는 각각 탐색 최댓값으로 나누고 조망은 0–1로 변환합니다. 이후 가중평균을 냅니다.\nSort List는 오름차순이므로 점수의 부호를 반전합니다. 두 번째 출력이 원래 배치의 인덱스입니다.',660)
 section('11',u'순위 그래프와 선택안','D2    /    INTERACTIVE SELECTION',u'그래프를 켜고 순위 숫자나 선을 클릭합니다. Rank 슬라이더가 이동하면 12–16번에 새 선택이 전달됩니다.\n창을 닫은 뒤에는 스위치를 껐다 켜세요. 결과가 15개 미만이면 마지막 유효 순위에서 멈춥니다.',violet,795)
 slide('rank','Rank',22,237,1,15,1,0,203)
 toggle('show',u'순위 그래프',23,305,graph)
 cs('ranker','11_Rank','Rank',377,388,'Rank:i ShowGraph:b Order:I Layouts:S Units:I Far:D Bcr:D Gfa:D Buildings:I Levels:I Views:D Lit:D Sun:D Below:I Goal:s Target:d Label:s','Choice Top15 ChosenId ExpectedGFA ExpectedUnits Report','rank show sort.1 pack.Layouts area6.Units far bcr area6.GFA area6.Blocks area6.Floors view.Openness sun.LitRate sun.MeanHours sun.Below score.Mode target input.Label','Chart Graph')
 annot(u'순위표  /  CSV',591,425,11)
 native('pick','List Item',632,295,'pack.Layouts ranker.Choice')
 param('topcsv','Top 15  /  CSV','String',653,384,'ranker.Top15')
 read('pickedP',u'선택한 배치','ranker.Report',490,622,293,272,lilac)
 panel('rankingP',u'순위별 지표  /  CSV','',9,616,427,277,'ranker.Top15',(250,249,254),8)
 note('11   /   SELECTION',u'순위는 1부터, List Item에 연결된 Choice는 0부터 시작합니다. 배치 ID는 탐색 조건에 따라 달라집니다.\nTop 15 출력 또는 패널은 표로 복사할 수 있습니다. 저장 위치를 정하려면 패널의 Stream Contents를 사용하세요.',795)
 section('11B',u'세대수 고정 일조 개선','D3    /    DAYLIGHT REPAIR',u'11의 원순위는 유지합니다. Auto를 켜면 미달 동을 유효 위치로 옮겨 전체 창을 다시 평가합니다.\nRadius는 회당 이동 반경(m), Passes는 최대 이동 횟수입니다. OFF로 원안을 복원합니다.\nView limit를 켜면 조망이 원안보다 Max loss(%p) 넘게 떨어지는 이동을 제외합니다.',gold,710)
 toggle('autoLight','Auto',28,254,False)
 slide('radius','Radius m',28,326,1,60,24,0,224)
 slide('passes','Passes',28,402,1,5,3,0,224)
 toggle('limitView','View limit',28,474,False)
 slide('viewLoss','Max loss %p',28,546,0,20,1,1,224)
 cs('repair','11b_Repair','Repair',456,390,'Layout:s Slots:S Apply:b Radius:d Passes:i Gap:d SunRays:s ViewRays:s Storey:d Sill:d Include:b Shadows:S Target:d LimitView:b MaxLoss:d','Result Summary Metrics','pick slots.Valid autoLight radius passes gap sky.Sun sky.Sight storey sill include frame.Shadows target limitView viewLoss','Light')
 read('repairP',u'이동 전후 / 로컬 좌표','repair.Summary',32,610,401,295,mint)
 param('comparison','Before / After CSV','String',490,696,'repair.Metrics')
 note('11B   /   LOCAL SEARCH',u'세대수와 층수를 유지하며 기준 미달 시간을 줄입니다. 새 미달 세대가 생기거나 평균 일조가 감소하는 이동은 제외합니다.\n11은 원안, 12–15는 현재 결과입니다. UNCHANGED는 채택된 이동이 없다는 뜻입니다.',710)
 section('12',u'평면에서 닫힌 매스로','E1    /    MASSING',u'선택한 배치의 사각 바닥선을 층수 × 층고만큼 수직으로 밀어 올립니다. 윗면과 아랫면을 막아 솔리드로 만듭니다.\nMass를 우클릭해 Bake하면 Rhino에서 편집할 수 있습니다. 복합형은 같은 ID의 두 매스로 나뉩니다.',red,873)
 cs('plans','12_Plans','Plans',132,311,'Layout:s Basis:f Unit:d','Bases BuildingIds Types Bays Levels Info','repair.Result frame.Basis input.Scale')
 native('dz','Multiplication',128,519,'storey input.Scale')
 native('zlen','Multiplication',324,474,'plans.Levels dz')
 native('zvec','Unit Z',447,431,'zlen')
 native('ext','Extrude',572,314,'plans.Bases zvec')
 native('cap','Cap Holes',706,314,'ext')
 annot(u'닫힌 매스  /  Bake',659,478,12)
 annot(u'바닥선',422,231,11)
 annot(u'동 번호',415,316,11)
 param('mass','Mass  /  BAKE','Brep',770,424,'cap')
 param('bases','Footprints','Curve',370,243,'plans.Bases')
 param('ids','Building ID','Integer',359,329,'plans.BuildingIds')
 native('byblock','Multiplication',239,650,'plans.Bays plans.Levels')
 native('units12','Mass Addition',438,650,'byblock')
 read('units12P',u'매스별 세대 수 합계','units12',566,609,205,76,cream)
 read('plansP',u'선택안의 주동 구성','plans.Info',525,762,327,127,cream)
 panel('levelsP',u'층수','',65,755,167,153,'plans.Levels')
 panel('baysP',u'층당 세대','',266,755,160,153,'plans.Bays')
 note('12   /   GEOMETRY',u'Brep과 층수, 층당 세대 수, 유형 코드는 같은 순서입니다. 바닥선과 건물 ID를 다음 설계에 연결하세요.\nBake한 객체는 순위를 바꿔도 남습니다. 비교하는 동안에는 미리보기만 유지하는 편이 편리합니다.',873)
 section('13',u'세대별 창과 판독값','E2    /    UNIT DATA',u'선택한 배치만 다시 계산해 각 층의 기준점과 창 패널을 만듭니다. 색상 기준을 바꿔도 순위는 유지됩니다.\n기준 시간 미만인 점과 나머지 점은 Dispatch의 두 출력에서 따로 확인할 수 있습니다.',red,710)
 choose('paint',u'입면 색상',112,283,[u'일조 시간',u'열린 시선',u'주동 유형'])
 cs('cells','13_Windows','Units',340,363,'Layout:s Basis:f Unit:d SunRays:s ViewRays:s Storey:d Sill:d Include:b Shadows:S Id:i Paint:i Threshold:d','Points Hours Open Panels Band Edges UnitCSV Info','repair.Result frame.Basis input.Scale sky.Sun sky.Sight storey sill include frame.Shadows ranker.ChosenId paint target','Light')
 annot(u'창 표본',601,219,11)
 annot(u'세대별 CSV',566,452,11)
 param('point','Window Pts','Point',554,232,'cells.Points')
 param('unitcsv','Unit  /  CSV','String',569,402,'cells.UnitCSV')
 read('cellsP',u'색상 범례','cells.Info',367,535,324,104,cream)
 native('bad','Smaller Than',112,529,'cells.Hours target')
 native('split','Dispatch',259,673,'cells.Points bad')
 native('failN','List Length',416,708,'split.0')
 native('passN','List Length',416,815,'split.1')
 read('failP',u'미달 세대','failN',521,669,162,73,(255,226,211))
 read('passP',u'기준 이상','passN',521,776,162,73,mint)
 hist('unitsVis',u'세대별 일조  /  h',19,782,250,124,'cells.Hours',red)
 note('13   /   FACADE',u'Unit CSV에는 배치·동·매스·유형·층·세대 번호, 세계 좌표(m), 일조 시간, 열린 시선 수가 들어갑니다.\n배치는 선택안 ID로 연결합니다. 세대별 일조와 시선은 각 창의 중심 표본 1개를 기준으로 계산합니다.',710)
 section('14',u'체적과 세대수 검산','E3    /    AUDIT',u'닫힌 매스에서 계산한 체적 합을 한 층 높이로 나눕니다. 문서 면적을 ㎡로 바꿔 06번의 연면적과 비교합니다.\n창 표본 수, 매스 상태와 동 번호 수를 함께 검사합니다.',red,695)
 native('vol','Volume',82,291,'mass')
 native('tv','Mass Addition',241,291,'vol')
 native('gfa0','Division',358,396,'tv dz')
 native('meas','Division',465,488,'gfa0 unit2')
 cs('check','14_Check','Audit',537,630,'Masses:M Hours:D Ids:I TargetUnits:i Measured:d Expected:d','Pass Difference Report','mass cells.Hours plans.BuildingIds ranker.ExpectedUnits meas ranker.ExpectedGFA')
 read('verifyP',u'검산 결과','check.Report',25,626,305,264,mint)
 read('matchP',u'일치 여부','check.Pass',428,783,212,86,mint)
 note('14   /   QUALITY CONTROL',u'면적 오차가 0.01㎡와 예상 연면적의 백만분의 일 중 큰 값보다 작아야 합니다.\n재검토가 뜨면 12번 Mass와 층수 개수를 확인하세요. 이 검사는 모델과 집계의 일치 여부만 판정합니다.',695)
 section('15',u'재료와 입면 표시','F1    /    CUSTOM PREVIEW',u'주변동, 층선, 창 패널을 개별로 표시합니다. 색상 견본을 더블클릭하면 재료 색을 바꿀 수 있습니다.\n일조는 13번의 구간 순서대로, 조망은 열린 시선이 적은 순서대로 색을 적용합니다.',blue,676)
 toggle('ctxshow',u'주변동 표시',27,249,True)
 toggle('lines',u'층선 표시',27,319,True)
 toggle('panes',u'창 패널 표시',27,389,True)
 for i,(k,txt,rgb) in enumerate([('body',u'본체',(220,229,233)),('c0','0',(225,85,47)),('c1','1',(255,189,64)),('c2','2',(155,203,101)),('c3','3',(17,168,155))]):
  annot(txt,26,478+i*72,12)
  swatch(k,105,481+i*72,rgb)
 cs('colors','15_Paint','Style',409,497,'Site:c Exclusions:C ShowContext:b Neighbors:M Masses:M Body:k ShowLines:b Edges:C C0:k C1:k C2:k C3:k ShowCells:b Panels:M Band:I','Geometry Colours','input.Site input.Exclusions ctxshow frame.Proxies mass body lines cells.Edges c0 c1 c2 c3 panes cells.Panels cells.Band')
 native('render','Custom Preview',570,719,'colors.Geometry colors.Colours')
 note('15   /   MATERIALS',u'기본 색은 주황, 노랑, 연두, 청록 순서입니다. 주동별 모드는 1 판상형, 2 복합형, 3 타워형입니다.\n주변동 표시만 끄면 차폐 효과는 남습니다. 주변동을 분석에서 빼려면 08의 반영 스위치를 끕니다.',676)
 section('16',u'중간 결과 겹쳐 보기','F2    /    INSPECTION',u'격자·유효 위치·방향을 하나씩 켜서 대지와 겹쳐 봅니다. 점은 평면에서, 벡터는 사시도에서 확인하세요.\n분석에 사용하는 각도와 격자를 바꿀 때 중간 결과를 확인하는 도구입니다.',blue,625)
 toggle('dots',u'전체 격자',22,302,False)
 toggle('valid',u'유효 위치',22,395,False)
 toggle('rays',u'태양과 시야',22,485,False)
 cs('aux','16_SitePreview','Guides',363,412,'Dots:b Grid:P Valid:b Allowed:P Vectors:b Basis:f Sun:V View:V Unit:d','Geometry Colours','dots grid.Points valid slots.Centres rays frame.Basis sky.SunDirections sky.ViewDirections input.Scale')
 for p in native('auxshow','Custom Preview',500,578,'aux.Geometry aux.Colours').Params.Input:p.Optional=True
 panel(None,u'가이드 범례',u'회색 점   /   03  중심 격자\n청록 점   /   04  유효한 주동 중심\n주황 선   /   07  지평선 위 태양\n파랑 선   /   07  조망 방향',34,694,259,170,None,pale,11)
 panel(None,u'연결할 출력',u'11   Top 15   순위와 지표\n12   Mass   닫힌 주동 입체\n13   Unit CSV   세대별 분석값\n14   Pass   검산 결과',323,694,275,170,None,mint,11)
 note('16   /   REUSE',u'예제를 바꾸려면 01로 돌아갑니다. 다른 대지의 설계 조건을 비교할 때는 파일을 별도 이름으로 저장하세요.\n긴 연결선은 흐리게 또는 선택할 때만 보이게 했습니다. 입력 포트를 선택해 원본 연결을 확인하세요.',625)
 end()
 doc.Properties.Description=u'Grasshopper Site Ranker v1  ·  주거 배치 스튜디오  /  16개 단계. 01에서 대지 선택 · 05에서 탐색 · 11에서 순위 선택 · 12에서 Bake. 예제는 가상 대지입니다.'
 doc.Properties.ViewTarget=D.Point(48,58)
 doc.Properties.ZoomFactor=.82
 return doc,nodes
