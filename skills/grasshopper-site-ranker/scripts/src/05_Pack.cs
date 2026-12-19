Component.Message="";
Layouts=new object[0];
if(Empty(Slots)||string.IsNullOrEmpty(Slots[0])||SiteArea<=0){Info="가능한 주동 위치가 필요합니다.";return;}
if(!RunStudy){Info="탐색 대기\n탐색 실행을 켜세요.";Component.Message="READY";return;}
if(Low>High){Info="최저층이 최고층보다 높습니다.";Issue(Info.ToString());return;}
var options=Pack.Layouts(Slots.ToArray(),SiteArea,MaxBlocks,Low,High,FARmax,BCRmax,Gap,Seed,Budget);
Layouts=options;
Info=F("확보한 배치   {0:N0} / {1:N0}안\n{2}–{3}층   ·   최대 {4}동\n최소 동간격  {5} m",options.Length,Budget,Low,High,MaxBlocks,Gap);
if(options.Length==0)Issue("층수·면적 상한을 만족하는 안이 없습니다.");
Component.Message=F("{0:N0} plans",options.Length);
