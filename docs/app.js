'use strict';
const $ = id => document.getElementById(id);
const keys = Object.keys(sites);
const choices = [1,5,12];
const ko = {
  download:'GH 다운로드',title:'주거 배치안 비교',lead:'대지와 순위를 선택해 건물 배치와 세대수 변화를 살펴보세요.',
  saved:'저장된 Rhino 화면',notice:'실시간 연산·파일 업로드 없음',select:'순위 선택',copy:'링크 복사',
  footnote:'순위는 여러 지표에 가중치를 적용한 결과입니다. 1위 배치안의 세대수가 가장 많지는 않을 수 있습니다.',
  chart:'상위 15개 배치안',blue:'파란 선은 선택한 순위',
  chartNote:'Grasshopper의 실제 비교 그래프입니다. 왼쪽부터 순위, 세대수, 용적률, 건폐율, 동 수, 최고 층수, 조망, 일조 충족률, 평균 일조 시간입니다.',
  own:'내 대지로 실험하기',how:'Windows용 Rhino 8에서 SiteRanker.gh를 열고 01단계에서 07 직접 입력을 선택하세요. 수평 폐합 폴리라인 한 개를 연결하면 됩니다. 결과는 설계 초기 대안 비교용입니다.',
  shortlist:'15개 안을 조건별로 비교 ↗',guide:'GitHub에서 시작하기 ↗',star:'☆ 유용했다면 GitHub에서 Star를 눌러 주세요',data:'예제 데이터 보기 ↗'
};
const labels = [...document.querySelectorAll('[data-t]')].map(el=>[el,el.textContent]);
let key='courtyard', rank=1, lang='en', timer;
const isKo=()=>lang==='ko';
const tr=(en,kr)=>isKo()?kr:en;
const fmt=(n,d=0)=>n.toLocaleString('en-US',{maximumFractionDigits:d,minimumFractionDigits:d});
const rankName=r=>tr('Rank '+r,r+'위');
const asset=(type,r=rank)=>'assets/'+key+'-'+r+'-'+type+'.png';
function icon(site) {
  const [xs,ys]=[0,1].map(j=>site.shape.map(p=>p[j]));
  const w=Math.max(...xs),h=Math.max(...ys),s=Math.max(w,h);
  const path=ring=>ring.map(([x,y])=>x+','+(h-y)).join(' ');
  const rects=site.context.map(([x,y,a,b])=>'<rect x="'+x+'" y="'+(h-y-b)+'" width="'+a+'" height="'+b+'" fill="currentColor" opacity=".45"/>').join('');
  const cuts=site.holes.map(p=>'<polygon points="'+path(p)+'" fill="white" stroke="currentColor" stroke-width="4"/>').join('');
  return '<svg aria-hidden="true" viewBox="'+[-.2*s,-.3*s,w+.45*s,h+.6*s].join(' ')+'"><polygon points="'+path(site.shape)+'" fill="currentColor" fill-opacity=".16" stroke="currentColor" stroke-width="'+(s*.045)+'" stroke-linejoin="round"/>'+cuts+rects+'</svg>';
}
function build(){
  document.documentElement.lang=lang;
  document.title=tr('Site Ranker · Grasshopper housing studies','Site Ranker · 그래스호퍼 주거 배치안 비교');
  labels.forEach(([e,txt])=>e.textContent=isKo()?ko[e.dataset.t]:txt);
  document.querySelectorAll('[data-lang]').forEach(el=>el.setAttribute('aria-pressed',el.dataset.lang===lang));
  $('sites').setAttribute('aria-label',tr('Choose a site','대지 선택'));
  $('mobileSelect').setAttribute('aria-label',tr('Choose a site','대지 선택'));
  $('ranks').setAttribute('aria-label',tr('Choose a rank','순위 선택'));
  $('prev').setAttribute('aria-label',tr('Previous site','이전 대지'));
  $('next').setAttribute('aria-label',tr('Next site','다음 대지'));
  $('close').setAttribute('aria-label',tr('Close','닫기'));
  $('guide').href='https://github.com/tjwnsdhfz/grasshopper-site-ranker'+tr('','/blob/main/README.ko.md');
  $('sites').innerHTML=keys.map(k=>'<button data-key="'+k+'">'+icon(sites[k])+'<span>'+sites[k][lang]+'</span></button>').join('');
  $('mobileSelect').innerHTML=keys.map((k,i)=>'<option value="'+k+'">'+(i+1)+' / 7　'+sites[k][lang]+'</option>').join('');
  $('ranks').innerHTML=choices.map(r=>'<button data-rank="'+r+'">'+rankName(r)+'</button>').join('');
  draw();
}
function draw(){
  const site=sites[key], row=site.ranks[rank], diff=row.units-site.ranks[1].units;
  const name=site[lang];
  const direct=key==='direct';
  $('shortlist').href='shortlist.html'+(direct?'?homes=240&view=35&rank='+rank:'')+'#'+lang;
  $('shortlist').textContent=tr('Filter 15 irregular-site layouts ↗','비정형 대지 15개 안 비교 ↗');
  $('inspect').hidden=!(direct&&rank===1);
  $('inspect').href='massing.html#'+lang;
  $('inspect').textContent=tr('Orbit this layout in 3D ↗','이 배치안 3D로 보기 ↗');
  document.querySelectorAll('[data-key]').forEach(el=>el.setAttribute('aria-pressed',el.dataset.key===key));
  document.querySelectorAll('[data-rank]').forEach(el=>el.setAttribute('aria-pressed',Number(el.dataset.rank)===rank));
  $('mobileSelect').value=key;$('mobileIcon').innerHTML=icon(site);
  $('caseName').textContent=name;$('area').textContent=fmt(site.area,site.area%1?1:0)+' m²';
  $('chosen').textContent=rankName(rank)+'  /  ID '+String(row.id).padStart(4,'0');
  $('budget').textContent=tr(fmt(site.eligible)+' of '+fmt(site.sampled)+' eligible',fmt(site.sampled)+'개 중 '+fmt(site.eligible)+'개 통과');
  for(const id of ['view','chart']){
    const img=$(id);img.src=asset(id);img.alt=name+' · '+rankName(rank)+' · '+(id==='view'?tr('Rhino massing','Rhino 건물 배치'):tr('Grasshopper comparison chart, Korean','Grasshopper 순위 그래프'));
    $(id==='view'?'modelButton':'chartButton').setAttribute('aria-label',tr('Enlarge ','확대 · ')+img.alt);
  }
  const delta=(diff>0?'+':'')+diff;
  $('info').innerHTML='<b>'+fmt(row.units)+'</b><span>'+tr('homes','세대')+'</span><small>'+(rank===1?tr('Top-ranked layout','종합 1위'):tr(delta+' vs rank 1','1위 대비 '+delta+'세대'))+'</small>';
  const fields=[['units','Homes','세대수',0,''],['bldgs','Buildings','동 수',0,''],['gfa','GFA (m²)','연면적 (㎡)',1,''],['far','FAR','용적률',2,'%'],['bcr','Coverage','건폐율',2,'%']];
  const cells=(tag,cb)=>choices.map(r=>'<'+tag+(r===rank?' class="active"':'')+'>'+cb(r)+'</'+tag+'>').join('');
  $('table').innerHTML='<thead><tr><th scope="col">'+tr('Measure','지표')+'</th>'+cells('th',rankName)+'</tr></thead><tbody>'+fields.map(([k,en,kr,d,suffix])=>'<tr><th scope="row">'+tr(en,kr)+'</th>'+cells('td',r=>fmt(site.ranks[r][k],d)+suffix)+'</tr>').join('')+'</tbody>';
  history.replaceState(null,'','#'+key+'/'+rank+'/'+lang);
  for(const r of choices)if(r!==rank)for(const type of ['view','chart']){const pre=new Image();pre.src=asset(type,r)}
}
function move(delta){key=keys[(keys.indexOf(key)+delta+keys.length)%keys.length];draw()}
$('prev').onclick=()=>move(-1);$('next').onclick=()=>move(1);
$('mobileSelect').onchange=e=>{key=e.target.value;draw()};
$('sites').onclick=e=>{const btn=e.target.closest('[data-key]');if(btn){key=btn.dataset.key;draw()}};
$('ranks').onclick=e=>{const btn=e.target.closest('[data-rank]');if(btn){rank=Number(btn.dataset.rank);draw()}};
document.querySelectorAll('[data-lang]').forEach(el=>el.onclick=()=>{lang=el.dataset.lang;build()});
for(const [button,image] of [['modelButton','view'],['chartButton','chart']]){
  $(button).onclick=()=>{const big=$('large');big.src=$(image).src;big.alt=$(image).alt;$('zoom').showModal();big.parentNode.scrollLeft=0}
}
$('close').onclick=()=>$('zoom').close();
$('zoom').onclick=e=>{if(e.target===$('zoom'))$('zoom').close()};
$('copy').onclick=async()=>{
  try{await navigator.clipboard.writeText(location.href);$('copy').textContent=tr('Copied ✓','복사 완료 ✓')}
  catch{window.prompt(tr('Copy this view link','이 화면의 링크 복사'),location.href)}
  clearTimeout(timer);timer=setTimeout(()=>$('copy').textContent=tr('Copy link','링크 복사'),1700);
};
function init(){
 const [site,choice,language]=location.hash.slice(1).split('/');
 key=keys.includes(site)?site:'courtyard';rank=choices.includes(Number(choice))?Number(choice):1;
 lang=['ko','en'].includes(language)?language:(navigator.language.startsWith('ko')?'ko':'en');
 build();
}
window.addEventListener('hashchange',init);init();
