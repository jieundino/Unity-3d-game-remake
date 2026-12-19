# Guilty Escape 성능 기준선 측정 지침

## 1. 작업 범위

- 원본 저장소 `D:\Users\jieun\Unity\3D-Contents-Game-Moon_Final`은 보존한다. 확인 기준은 `main`의 `4475fc3d`다.
- 코드, 에셋, 메타파일, 패키지, Unity 설정은 최적화 승인 전까지 변경하지 않는다.
- 재개 시 지정된 **데스크톱**에 짧은 경로의 사본 하나를 만든다. 예시는 `D:\GE\Legacy`다. 에셋·패키지·설정과 메타파일을 포함하고 `Library`, `Temp`, `obj`, `Logs` 등 기존 생성물은 사본에 포함하지 않는다.
- 디스크 여유와 Windows Commit 여유를 먼저 확인한다. 스냅샷은 기존 위치에서 읽을 수 있으면 복제하지 않는다. 분석에 가져오기가 필요한 경우 한 개씩 사용하고 다음 캡처를 열기 전에 닫는다. Unity Editor의 임포트 캐시와 빌드 산출물을 같은 작업 폴더에 모아 정리 범위를 명확히 한다.

## 2. 확인된 스냅샷 결과

Unity `2022.3.62f2`의 Memory Profiler `1.1.6` 배치 로더로 2026-12-11의 기존 스냅샷 세 개를 개별 로드했다. 셋 모두 Windows Editor 캡처다.

| 캡처 시각(KST) | 씬 | 결과 |
|---|---|---|
| 13:26:14 | `GameStart` | Smartphone Texture2D 0개 |
| 13:27:57 | `Game Main Scene` | Smartphone Texture2D 6개, 203.34 MiB |
| 13:28:47 | `Game Main Scene` | 같은 6개, 같은 참조 체인과 크기 |

- `MeshRenderer smartphone` → `Material smartphone` → `smartphone_s`, `smartphone_n`, `smartphone_ao` 각 42.67 MiB와 `smartphone_d`, `smartphone_mask` 각 37.33 MiB
- 같은 렌더러 → `Material smartphone_screen` → `smartphone_screen` 0.67 MiB
- 크기는 Editor 캡처의 네이티브 오브젝트 합계다. Windows Player에서 포맷·밉맵·Allocated/Native Size를 별도로 확인한다.
- GUI로 재확인할 때는 **Window → Analysis → Memory Profiler**의 **Unity Objects**에서 `smartphone_`으로 검색하고 **References → Referenced By**에서 머티리얼과 MeshRenderer를 확인한다.

## 3. 데스크톱 Windows Player 기준선

1. Unity `2022.3.62f2 (7670c08855a9)`의 Windows Build Support로 사본을 열고 기존 빌드 씬 목록을 사용한다. 첫 씬은 `GameStart`다. **Windows x64 Release**를 먼저 빌드한다.
2. Unity Editor와 Profiler를 종료하고 Release Player 단독으로 화면 조건과 입력 경로를 맞춰 최소 3회 측정한다. 해상도·품질·그래픽 API·VSync·프레임 제한, CPU/GPU/드라이버/RAM, 전원 모드, Commit 한도를 기록한다.
3. 타이틀, 메인 씬 첫 진입, 서재·책 게임·욕실·애너그램, 메인 복귀, 엔딩과 재시작을 같은 순서로 통과한다. 첫 로딩과 웜 로딩을 구분한다. 씬 왕복은 1·3·5회 뒤 같은 지점에서 비교한다.
4. Player Private Bytes·Working Set과 시스템 Committed Bytes/Commit Limit의 시작값·최대값·안정화값, 프레임 시간 p50/p95/p99, 씬 전환 입력부터 조작 가능까지의 시간, 빌드 크기를 기록한다.
5. 추가 분석이 필요하면 같은 조건으로 Development Player를 별도 빌드한다. Deep Profiling은 끄고 CPU/GPU 프레임 시간, GC Alloc/frame, Texture2D·RenderTexture·Mesh·AudioClip을 확인한다. 스냅샷 대상 표시에서 **Windows Player**를 확인하고 프레임 측정과 스냅샷 수집을 별도 실행으로 구분한다.
6. 경고가 다시 발생하면 시각을 OS Commit, Player·Editor·Profiler별 Private Bytes와 맞춘다. 데스크톱 기준선 결과가 나온 뒤 Smartphone 텍스처부터 변경 전후를 비교하고 화면의 정상 표시와 퍼즐·씬 이동·오디오를 회귀 검증한다.

## 중단 시점

스냅샷 분석은 완료했다. 노트북에서 진행하던 Windows x64 빌드는 저장 공간 문제로 중지했다. 데스크톱 Player 실행과 기준선 측정은 미실시다.

