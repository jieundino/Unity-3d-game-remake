# Guilty Escape — Windows 최적화

## 최종 정량 결과와 근거

Smartphone 텍스처 Native Size는 **107.00→27.00 MiB (80.00 MiB, 74.76% 감소)**다. Bookgame은 공통 타이머의 매프레임 문자열 생성을 추가로 줄인 C 빌드에서 GC Alloc/frame p50 **0 B**를 관측했다. 모든 프레임의 할당 제거 또는 FPS 개선을 뜻하지 않는다.

| 무입력 Bookgame 조건 | A | B | C |
|---|---|---|---|
|코드|변경 전 BookGameTimer|BookGameTimer 표시 초 변경 시 갱신|B + TimerControl 분·초 변경 시 갱신|
|비교 횟수|1회|1회|3회, 실행별 통계 중앙값|
|240프레임 p50/p95/p99 (B)|88 / 88 / 216|50 / 50 / 178|0 / 0 / 128|
|240프레임 total (B)|22,222|13,164|1,190|
|진행 약2~20초 p50/p95/p99 (B)|88 / 216 / 320|50 / 178 / 282|0 / 128 / 214|
|진행 약2~20초 total (B)|331,052|205,964|58,082|
|진입 포함 약0~20초 total (B)|412,096|270,372|106,204|

전체 실행은 현재 Smartphone 압축, Unity 2022.3.62f2 Windows x64 Development, RX6600/D3D11, 1280×720 창, Ultra, VSync1, seed12345 조건이다. A/B는 3가지 입력 조건 중 **무입력 2회차 각각 1회**를 사용했다. C만 동일 무입력 3회다. 감소율은 단일 B 대비 참고 수치이며 통계적으로 검증된 개선을 주장하지 않는다. 입력 타이밍·OS/캐시 상태까지 동일하다고 보장하지 않는다.

B→C total 감소율은 240프레임 **90.96%**, 약2~20초 **71.80%**, 진입 포함 약0~20초 **60.72%**다. 약0~20초는 각 실행 모두 3,293프레임이며, C의 실행별 total은106,194/106,242/106,204 B다. 구간은 중복되므로 합산하지 않는다. C3 진행 max708 B는 B698 B보다 높아 모든 스파이크의 일관된 개선은 확인하지 못했다. 0초 UI max78,624 B와 전체 기능 회귀 제한도 남아 있다.

초기 p99 260→300 B 증가는 아래 원본 기록으로 보존한다. 후속 A/B 세 입력 조건에서 증가 방향은 미재현됐으며, 이후 확인한 TimerControl 할당을 초기 p99 증가의 확정 원인으로 표현하지 않는다. GC.Alloc 호출 스택 ON 진단과 OFF 정량 비교는 분리했다.

- [A/B 입력 조건별 측정 및 계측 방법](Bookgame-GC-AB-followup.md)
- [GC.Alloc 호출 스택: TimerControl·책 생성/충돌·0초 UI](Bookgame-GC-CallStacks.md)
- [B 1회/C 3회 실행별 결과·감소율·검증 한계](Bookgame-GC-BC-results.md)
- [초기 Development 측정 발췌](measurements.txt)
- [TimerControl 구현 커밋](https://github.com/jieundino/Unity-3d-game-remake/commit/91875033b2ea920d602d3e5134822cd3ee3fec49)

## 초기 기준선 및 1차 최적화 기록

2026-12-20. Unity 클라이언트 포트폴리오를 위한 개인 최적화 실험이다. 원본 `jieundino/3D-Contents-Game-Moon_Final@4475fc3d`의 Windows 기준선을 재사용했고, 변경은 개인 `Unity-3d-game-remake`에만 적용했다.

## 변경

- `Assets/Prefabs/Smartphone/`의 ao/d/mask/s `.meta`: Windows Standalone BC7, normal `.meta`: BC5. 머티리얼 참조·2048²·Mipmap·색 공간·NormalMap 설정 유지. screen은 기존 DXT1 그대로다. BC7은 색상/마스크/스페큘러의 채널과 알파를 보존하고 BC5는 노멀 XY를 저장한다.
- `Assets/Scripts/BookGameTimer.cs`: 매 프레임 float 문자열 생성 대신 올림한 정수 초가 바뀔 때만 Text 갱신. 표시가 소수 초에서 정수 초로 변경된다. 내부 float 시간·20초 제한·종료/복귀 로직은 유지했다.
- 후속 `Assets/Scripts/TimerControl.cs`: 분·초 표시값이 바뀔 때만 문자열 생성·UI 갱신. 원래 계산·표시 형식·시간 만료 처리는 유지했다. 위 최종 C 결과에 해당하며 아래 초기 측정에는 포함되지 않는다.
- BulletSpawner/Bullet의 생성·파괴가 실제 병목이라는 근거가 없어 변경하지 않았다. Pooling과 메모리 정리 코드는 추가하지 않았다.

## 측정 조건과 결과

Unity 2022.3.62f2, Windows 11 Home 26300, Ryzen 7 5800X, RAM 63.92 GiB, Radeon RX 6600(32.0.21030.2001), D3D11, 1280×720 창, Ultra, VSync 1, 165 Hz. targetFrameRate -1은 Development에서 확인했고 기존 Release에서는 직접 계측하지 않았다. 기존 빌드 씬 목록과 GameStart 시작 씬을 사용했다. Editor/Profiler를 종료한 뒤 Release를 실행했다.

| 항목 | 기존 | 변경 후 | 해석 |
| --- | ---: | ---: | --- |
| Smartphone 6개 Native Size | 112,200,680 B (107.00 MiB) | 28,314,740 B (27.00 MiB) | 80.00 MiB, 74.76% 감소 |
| 메인 Texture2D Native Size | 753,652,649 B | 669,766,709 B | 83,885,940 B 감소 |
| 책 GC Alloc/frame p50 | 88 B | 50 B | 참고 비교 43.18% 감소 |
| 책 GC p95 / p99 | 214 / 260 B | 178 / 300 B | 꼬리 구간의 일관된 개선은 확인하지 못함 |
| Release 배포 파일 합계 | 1,067,052,864 B | 994,366,402 B | 72,686,462 B, 6.81% 감소 |
| Release 첫 타이틀 Private Bytes | 336.4 MiB | 337.46 MiB | 메인 메모리 개선 근거로 사용할 수 없음 |
| Release 첫 타이틀 Working Set | 208.5 MiB | 202.43 MiB | 시스템 상황에 따라 변동 |
| Release 타이틀 프레임 간격 p50/p95/p99 | 6.057 / 6.158 / 6.207 ms | 6.056 / 6.158 / 6.266 ms | FPS 개선 주장 없음 |
| Release 전체 경로 최고 Private / WS | 2,463.7 / 1,014.4 MiB | 미확인 | 변경 후 타이틀만 실행 |

기존 Release는 **3회 중앙값**, 변경 후 Release는 **1회 타이틀 측정**이다. 기존 프레임 기준선은 별도 3회, 변경 후 프레임은 PresentMon의 TimeInSeconds [10,12) 330개 msBetweenPresents 표본에서 nearest-rank로 산출했다. 변경 후 메모리는 실행 후 10~12초 표본 중앙값이다. 입력 경로가 달라 전체 게임 전후 성능 비교는 성립하지 않는다.

Texture/GC는 별도 **Development WindowsPlayer 1회**, 단계별 GC 240프레임이다. 기존 Texture는 WindowsPlayer 스냅샷, 기존 GC는 Development 측정 기록을 사용했다. Editor의 203.34 MiB 수치와 혼용하지 않았다. 최종 Development에서도 본체 각 5,592,938 B·12 mip·BC7/BC5, screen 350,050 B·11 mip·DXT1을 확인했다. 계측 코드 영향이 있으며 할당 호출 스택별 기여도는 미확인이다. 모든 개선율은 참고용이며 통계적으로 검증된 개선을 뜻하지 않는다.

Release 1회 실행 51.61초에서 최고 Private 337.46 MiB, WS 209.66 MiB, 시스템 Commit 25.47 GiB / Limit 67.92 GiB였다. 빌드 크기는 `_BurstDebugInformation_DoNotShip` 제외이며 최종 전체 폴더는 994,391,527 B다.

## 검증과 한계

- 최종 Release/Development 각 1회 빌드 성공, 각 Player 정상 종료(0). 추가 최종 빌드는 하지 않았다.
- 기존 압축 실험의 동일 카메라 근접 렌더 비교를 재사용했다. 화면 글자·표면·반사에 뚜렷한 회귀는 관측되지 않았다. 특정 영역 RGB 평균 절대차 0.076/255. 실제 휴대폰 조작·단서 판독 성공은 미확인이다.
- 최종 Development에서 `GameStart → 메인 → StudyRoom → Bookgame → StudyRoom → 메인 → GameStart` 제어 경로 1회 성공. 책 진입/복귀는 기존 게임 메서드를 호출했고 나머지는 직접 씬 로드다. 퍼즐 완료와 사용자 입력 전체를 검증한 것은 아니다. 전환 실측은 메인 첫 진입 1,121 ms, 책 진입 29 ms, 서재 복귀 181 ms, 메인 복귀 212 ms이며 Release 로딩 시간과 비교하지 않는다.
- 실제 BookGameTimer 소스를 최소 Unity 스텁으로 컴파일한 자체 점검에서 같은 초의 문자열 갱신 억제, 다음 초 표시, 0초 패널/정지, 서재 복귀를 확인했다. Unity 빌드/실행 검증과 별개인 로직 확인이다. 일시정지·충돌·20초 전체 플레이는 수동 검증 필요다.
- 씬 왕복 후 Texture2D 186개 유지(+65,536 B), RenderTexture 36개·AudioClip 8개와 각 크기 동일, Mesh 158→159개(+15,160 B). 첫 타이틀과 재시작 타이틀은 동일 상태가 아니다. 잔존 자원과 캐시를 누수로 확정하지 않았다. 장시간 누적 여부·잔존 GameObject/AudioSource 개수는 미확인이다.
- 관련 코드상 BgMusicManager는 중복 제거와 DontDestroyOnLoad를 사용하며 sceneLoaded 구독/해제가 OnEnable/OnDisable에 대응한다. DontDestoryObject도 중복 제거를 한다. CamDontDestory의 다른 타입 검색은 기존 의심 지점이나 이번 경로의 누수 원인이라는 근거가 없어 수정하지 않았다.
- Windows 자동 조작은 native pipe 연결 실패 후 복구 시 Node runtime 미발견으로 중단됐다. 최종 Release 메인 진입·재시작 경로, 스마트폰 상호작용, GameClear는 **수동 검증 필요**다. 기존 기준선에서 책·화장실은 각각 1회, GameClear 도달은 사용자 플레이로 확인했으나 변경 후 성공으로 전용하지 않는다. 기존 텍스트 잘림·UV 경고와 새 오류를 구분했다. 최종 Development 로그에 Exception/Error는 없었다.

## 재현 자료

`MEASUREMENT_ROOT`는 PC별 별도 측정 작업 폴더를 뜻하는 표기다. 원시 CSV/RAW/이미지와 재현 스크립트는 해당 폴더에 보존하며 Git에는 포함하지 않는다. 하위 상대 경로는 상세 문서의 캡처 식별자와 대응한다. 빌드/실행 전·중 Commit 여유 8 GiB, 작업 드라이브 여유 30 GiB, 시스템 드라이브 여유 10 GiB 미만이면 중지하는 보호 조건을 사용했다.

원시 자료는 로컬에 보존하며 Git에 포함하지 않았다.

원본 보존은 기준 저장소와의 읽기 전용 status 비교로 확인했다. 기존 비교 기록 대비 차이는 0건이었다.

- 기준선: `MEASUREMENT_ROOT/Guilty-Escape-Windows-baseline.md`, `Guilty-Escape-optimization-plan.md`, `Logs/Release-*.csv`, `Logs/Release-FrameRetry/`.
- 최종: `MEASUREMENT_ROOT/PhoneExperiment/Logs/Final/{Release-build.log,Development-build.log,Development-player.log}`.
- Release 1회: `MEASUREMENT_ROOT/PhoneExperiment/Logs/Final-R01/{memory.csv,frames.csv,Player.log}`.
- 압축 비교 이미지: `MEASUREMENT_ROOT/PhoneExperiment/Logs/phone-view-*.png`, `Logs/ReferenceVisual/phone-view-*.png`.
- [최종 Development 측정 발췌](measurements.txt). 진단 헬퍼는 빌드 사본에만 있으며 저장소의 게임 코드에 추가하지 않았다. Profiler.GetRuntimeMemorySizeLong, ProfilerRecorder GC Allocated In Frame, 250 ms 프로세스/시스템 샘플링, PresentMon을 사용했다.

## 개인 작업과 지원 범위

개인 작업: 원본 게임/리메이크 프로젝트, 최적화 범위·조건 결정, 수동 게임 진행 및 기준선·A/B/C 경로 확인. Codex 지원: 지정된 5개 Import override와 BookGameTimer/TimerControl 최소 수정, 분리 사본 빌드·계측 및 저장 캡처 분석 자동화, 결과 집계·문서·Git 기록. 이 기록은 전체 최적화나 전체 기능 회귀 완료를 주장하지 않는다.

다음 작업은 막힌 수동 검증을 먼저 완료하는 것이다. Timer.wav는 별도 후속 후보로만 남기며 이번 변경/측정에서 제외했다. 1024 실험·다른 에셋 최적화도 진행하지 않았다.
