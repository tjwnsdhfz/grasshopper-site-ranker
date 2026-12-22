# Grasshopper Site Ranker

**대지 경계를 지정해 공동주택 배치안을 생성하고, 순위 그래프를 클릭해 Rhino 모델을 바꿉니다.**

[Grasshopper 파일 받기](https://github.com/tjwnsdhfz/grasshopper-site-ranker/releases/latest/download/SiteRanker.gh) · [비정형 대지 예제](https://github.com/tjwnsdhfz/grasshopper-site-ranker/releases/latest/download/Irregular.gh) · [스킬 ZIP](https://github.com/tjwnsdhfz/grasshopper-site-ranker/releases/latest/download/grasshopper-site-ranker.zip) · [English](README.md)

### 11B · 세대수를 유지한 일조 개선

![77세대를 유지한 채 Auto를 켜고 끄며 주동 위치와 일조 미달 세대 수가 바뀌는 Rhino·Grasshopper 녹화](assets/daylight-11b.gif)

**구 경주역 3위안(GJ2065)에서 6동 77세대를 유지했습니다.** 네 동의 위치를 조정하자 동지 일조 추정치가 2시간 미만인 세대는 4세대에서 0세대로 줄고, 평균 일조는 6.21시간에서 6.98시간으로 늘었습니다. 영상은 Auto를 켜고 끈 뒤 다시 켜는 과정입니다.

지형과 주변 건물 높이는 제외했습니다. 별도 [비정형 예제](examples/Irregular-Daylight.csv)에서는 313세대를 유지하며 미달이 63세대에서 29세대로 줄었고, 조망 개방률은 48.06%에서 46.55%로 낮아졌습니다.

순위 그래프에서 안을 고르고 **11B → Auto**를 켜세요. 일조 기준 미달 동과 인접 동 최대 두 개를 함께 옮긴 후 전체 창을 다시 계산합니다. **Radius**는 회당 반경(m), **Passes**는 최대 채택 횟수입니다. 끄면 원안으로 돌아갑니다.

조망도 지켜야 하면 **View limit**를 켜고 **Max loss %p**에 원안 대비 조망 개방률의 최대 하락폭을 입력하세요. 여러 번 이동해도 누적 하락폭을 원안과 비교합니다. 기본값은 꺼짐이며 이때는 조망을 제한하지 않습니다. 313세대 비정형 예제의 [결과](examples/Irregular-ViewLimit.csv)입니다.

| 설정 | 2시간 미만 세대 | 평균 일조(h) | 조망 개방률(증감 %p) |
| --- | ---: | ---: | ---: |
| 원안 | 63 | 3.56 | 48.06% |
| 한도 0%p | 35 | 3.68 | 48.61% (+0.55) |
| 한도 1%p | 31 | 3.75 | 47.51% (-0.55) |
| 한도 없음 | 29 | 3.69 | 46.55% (-1.51) |

기존 대지·제외 영역·이격 조건을 통과한 격자 위치만 사용합니다. 층수와 세대수를 유지하고 새 미달 세대, 기존 미달 세대의 일조 악화, 평균 일조 감소를 허용하지 않습니다. 조망은 재계산하며 감소할 수 있습니다. 한도를 켜면 설정한 폭 안에서만 감소합니다. 11은 원순위, 12–15는 현재 결과입니다. 14의 검산 후 내보내면 `Daylight.csv`에서 원안과 조정안을 비교할 수 있습니다. **UNCHANGED**는 제한된 탐색에서 채택한 이동이 없다는 뜻입니다. 법정 일조는 별도로 검토하세요.


[**브라우저에서 7개 대지 비교하기**](https://tjwnsdhfz.github.io/grasshopper-site-ranker/#courtyard/1/ko) · Rhino 없이 대지별로 실제 계산한 1·5·12위 화면을 비교할 수 있습니다.

[**3D 모형을 돌려 보세요**](https://tjwnsdhfz.github.io/grasshopper-site-ranker/massing.html#ko) · 비정형 대지 1위 안은 9개 동이 11개 솔리드로 나뉩니다. 주황색 건물의 한쪽을 눌러 같은 동에 속한 두 조각을 확인하세요. [이 예제용 변환 코드](examples/rank_glb.py)

[![중정형과 비정형 대지에서 선택한 순위에 따라 바뀌는 배치안](assets/rank-switch.gif)](https://github.com/tjwnsdhfz/grasshopper-site-ranker/releases/latest/download/SiteRanker-demo.mp4)

[7가지 대지의 전환 영상 · 42초](https://github.com/tjwnsdhfz/grasshopper-site-ranker/releases/latest/download/SiteRanker-demo.mp4)는 각 선택 직후 Rhino 뷰포트와 순위 그래프를 캡처해 비교하기 좋은 간격으로 편집했습니다.

[**270세대 이상, 조망 지표 55% 이상이면 몇 개 안이 남을까요?**](https://tjwnsdhfz.github.io/grasshopper-site-ranker/shortlist.html) 비정형 대지 상위 15개 안에 두 조건을 적용해 보세요. 휴대폰에서도 바로 열립니다.

[조망을 위해 41세대를 줄일까요?](https://colab.research.google.com/github/tjwnsdhfz/grasshopper-site-ranker/blob/main/examples/compare.ipynb) Colab에서 비정형 대지 상위 15개 안을 세대수와 조망 조건으로 거르고 [선택한 이유를 남겨 주세요](https://github.com/tjwnsdhfz/grasshopper-site-ranker/discussions/1).

[같은 12동인데 왜 39세대 더 많은 안이 5위일까요?](https://tjwnsdhfz.github.io/grasshopper-site-ranker/passage.html) 중앙 통로를 비운 두 안의 배치와 일조·조망을 비교하고 Grasshopper에서 재현해 보세요.

> **Irregular.gh의 내부 경계 좌표는 밀리미터입니다.** Rhino의 밀리미터 문서에서 열고 02단계에서 면적이 **12,408㎡**인지 확인하세요. 다른 단위라면 저장소를 내려받아 [rebuild_irregular.py](examples/rebuild_irregular.py)를 실행하세요. SiteRanker.gh에 내장된 여섯 대지는 모델 단위에 맞춰 변환됩니다.

## 바로 실행하기

Windows용 Rhino 8.30에서 검증했습니다. 기본 Grasshopper 컴포넌트와 내장 C#, Windows Forms를 사용합니다. GH 파일만으로 실행할 수 있습니다.

1. 길이 단위가 지정된 Rhino 모델에서 Grasshopper를 열고 [SiteRanker.gh](SiteRanker.gh)를 불러옵니다. 다운로드한 정의의 [내장 코드](skills/grasshopper-site-ranker/scripts/src)를 확인하고 신뢰하는 파일만 여세요.
2. Rhino의 Perspective 뷰에서 전체 확대합니다. 모델이 보이지 않으면 Grasshopper 미리보기를 음영으로 설정하고 선택 항목만 표시하는 옵션을 끄세요.
3. 순위 그래프 왼쪽에서 **1위 → 5위 → 12위 → 1위**를 누르거나 선을 클릭합니다. 파란색 선택선과 함께 Rank 슬라이더, 매스, 창 패널, 세대 정보, 검산 결과가 바뀝니다. 별도의 Bake 과정은 필요 없습니다.
4. Grasshopper의 **Named Views**에서 원하는 단계로 바로 이동합니다. 순위 창을 닫았다면 **11**의 순위 그래프 스위치를 껐다 켜세요. 통과한 배치 중 최대 15개를 표시합니다.

## 내 대지에서 배치안 만들기

**01**에서 목록을 **07 직접 입력**으로 바꿉니다. **Site**를 우클릭해 수평 폐합 폴리라인 한 개를 지정하세요. 같은 높이의 건축 제외 영역은 **KeepOut**, 차폐를 검토할 주변 건물 Brep은 **Context**에 연결합니다. 보존할 건물의 바닥선도 KeepOut에 추가해야 건물이 겹치지 않습니다.

| 단계 | 조정하거나 확인할 내용 |
| --- | --- |
| 01–04 | 대지, 주동 정면 방향, 격자와 이동값, 외곽 이격, 주동 유형과 세대 폭 |
| 05–06 | 동 수, 층수, 동간격, 건폐율과 용적률 상한, 시드와 탐색 수 |
| 07–09 | 위도, 진남 방향, 태양시, 주변동, 창 표본 높이와 조망 거리 |
| 10–11 | 최소 공급 비율, 순위 기준, 가중치, 선택 그래프와 순위표 |
| 12–14 | 바닥 윤곽, 닫힌 입체, 세대별 표본, 체적과 연면적 검산 |
| 15–16 | 입면 색상, 층선, 창, 주변 건물과 배치 가이드 |

거리 입력은 m 단위이고 각도는 세계 +X축에서 반시계 방향으로 잽니다. 북쪽이 +Y라면 진남은 **−90°**입니다. 대지의 방향과 위도, 02의 면적을 먼저 확인하세요. 여러 조건을 조정할 때는 05의 탐색을 끄고 입력한 다음 다시 켭니다. 생성 한도는 4,096개이며 결과가 없으면 격자 간격과 방향, 밀도 조건도 점검하세요.

## Rhino 스크립트와 Codex 스킬

[스킬 ZIP](https://github.com/tjwnsdhfz/grasshopper-site-ranker/releases/latest/download/grasshopper-site-ranker.zip)을 풀고 폴더 구조를 유지하세요. Grasshopper를 연 상태에서 Rhino의 `_RunPythonScript`로 **scripts/site_ranker.py**를 실행합니다. IronPython 2.7을 사용합니다.

- **직접 입력**을 고르면 Rhino에서 경계, 제외 영역, 주변동을 순서대로 선택할 수 있습니다. 제외 영역과 주변동이 없으면 Enter로 넘어갑니다. 새 탭에 16단계 정의가 생성됩니다. Rhino 참조를 사용한 경우 해당 3DM과 GH를 함께 보관하세요.
- **순위 자동 시연**은 그래프의 선택 기능을 이용해 순위별 모델을 차례로 보여 주고 처음 순위로 돌아갑니다. 다른 순위를 직접 선택하거나 그래프를 닫으면 멈춥니다.
- **Export selected rank**는 14단계 검산을 통과한 입체를 새 3DM에 저장해 다시 열어 확인합니다. 같은 폴더에 순위표, 세대별 CSV, 선택안 정보가 저장됩니다.

Codex에서는 `%USERPROFILE%\.codex\skills\grasshopper-site-ranker\SKILL.md`가 보이도록 설치하고 Rhino에 접근할 수 있는 새 세션에서 요청하세요. 자동화 예제는 [스킬 안내](skills/grasshopper-site-ranker/SKILL.md)에 있습니다.

> $grasshopper-site-ranker 선택한 대지에서 용적률 220%, 건폐율 35%, 동간격 7m로 배치안을 생성해 줘. 1위와 5위, 12위를 비교하고 선택안을 검산한 뒤 3DM과 CSV로 내보내 줘.

## 실행 결과

가상 대지 6종은 직사각형, 사다리꼴, L자형, 중정형, 중앙 통로형, 주변 고층동 조건으로 구성했습니다. 일곱 번째 [비정형 대지](examples/Irregular.gh)는 12,408㎡의 경계, 제외 영역 한 개, 주변동 한 개를 직접 입력한 예제입니다. 저장소 전체를 받은 경우 [예제 재생성 스크립트](examples/rebuild_irregular.py)로도 열 수 있습니다.

| 대지 | 생성 | 공급 기준 통과 | 1위 | 5위 | 12위 |
| --- | ---: | ---: | ---: | ---: | ---: |
| 중정형 | 1,024안 | 46안 | 379세대 | 349세대 | 352세대 |
| 비정형 | 768안 | 30안 | 313세대 | 272세대 | 294세대 |

순위 숫자 위치에 마우스 클릭 이벤트를 보내 28개 상태를 검증했습니다. 순위 변경 21회 모두 Rhino 화면이 바뀌었고, 1위 복귀 7회 모두 처음 차트와 모델 이미지가 일치했습니다. [시험 기록](examples/checks.csv) · [비정형 대지 상위 15안](examples/Irregular-Top15.csv) · [알고리즘과 한계](skills/grasshopper-site-ranker/references/method.ko.md)

이 도구는 초기 설계 비교용입니다. 표본 배치를 탐색하며 일조와 조망은 세대마다 정면 한 점과 단순화한 주변 건물로 추정합니다. 법규 적합성, 인허가용 일조, 소방 동선, 사업 수익성은 별도 검토가 필요합니다. 이미 Bake한 객체는 순위를 바꿔도 그대로 남습니다.

[MIT 라이선스](LICENSE) · [사용법과 계산 기준](skills/grasshopper-site-ranker/references/method.ko.md)

도움이 됐다면 GitHub에서 Star를 눌러 주세요. 오류 제보에는 Rhino 빌드명과 공개 가능한 작은 예제를 함께 남겨 주세요.
