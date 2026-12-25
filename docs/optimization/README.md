# Guilty Escape — Windows 최적화

추가 기록: [TimerControl B/C 무입력 1회 실측 비교](Bookgame-GC-BC-results.md). 기존 아래 수치는 초기 실험 기록으로 보존한다.

추가 기록: [Bookgame GC A/B 3가지 입력 조건 비교 및 호출 스택 수집 절차](Bookgame-GC-AB-followup.md). 아래 기존 기준선·실험 기록은 그대로 보존한다.

2026-12-20. Unity 클라이언트 포트폴리오를 위한 개인 최적화 실험이다. 원본 `jieundino/3D-Contents-Game-Moon_Final@4475fc3d`의 Windows 기준선을 재사용했고, 변경은 개인 `Unity-3d-game-remake`에만 적용했다.

## 변경

- `Assets/Prefabs/Smartphone/`의 ao/d/mask/s `.meta`: Windows Standalone BC7, normal `.meta`: BC5. 머티리얼 참조·2048²·Mipmap·색 공간·NormalMap 설정 유지. screen은 기존 DXT1 그대로다. BC7은 색상/마스크/스페큘러의 채널과 알파를 보존하고 BC5는 노멀 XY를 저장한다.
- `Assets/Scripts/BookGameTimer.cs`: 매 프레임 float 문자열 생성 대신 올림한 정수 초가 바뀔 때만 Text 갱신. 표시가 소수 초에서 정수 초로 변경된다. 내부 float 시간·20초 제한·종료/복귀 로직은 유지했다.
- BulletSpawner/Bullet의 생성·파괴가 실제 병목이라는 근거가 없어 변경하지 않았다. Pooling과 메모리 정리 코드는 추가하지 않았다.

## 측정 조건과 결과

Unity 2022.3.62f2, Windows 11 Home 26300, Ryzen 7 5800X, RAM 63.92 GiB, Radeon RX 6600(32.0.21030.2001), D3D11, 1280×720 창, Ultra, VSync 1, 165 Hz, targetFrameRate -1. 기존 빌드 씬 목록과 GameStart 시작 씬을 사용했다. Editor/Profiler를 종료한 뒤 Release를 실행했다.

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

빌드 사본은 `D:/GE/PhoneExperiment/Project`, 최종 빌드는 `D:/GE/PhoneExperiment/Final/{Release,Development}/GuiltyEscape.exe`다. 캐시와 임시 파일도 같은 작업 폴더에 모았다. 빌드/실행 전·중 Commit 여유 8 GiB, D 여유 30 GiB, C 여유 10 GiB 미만이면 중지하는 보호 조건을 사용했다.

원시 자료는 로컬에 보존하며 Git에 포함하지 않았다.

원본 데스크톱 폴더는 Git 메타데이터가 없어 기존 참조 저장소를 이용한 읽기 전용 status 비교를 수행했다. 기존 기록과 동일 옵션(core.quotepath=false)의 최종 비교에서 차이는 0건이었다. 개인 저장소에서 기존 사용자 README 체크 항목 변경과 기존 미추적 파일은 커밋에서 제외했다.

- 기준선: `D:/GE/Guilty-Escape-Windows-baseline.md`, `Guilty-Escape-optimization-plan.md`, `Logs/Release-*.csv`, `Logs/Release-FrameRetry/`.
- 최종: `D:/GE/PhoneExperiment/Logs/Final/{Release-build.log,Development-build.log,Development-player.log}`.
- Release 1회: `D:/GE/PhoneExperiment/Logs/Final-R01/{memory.csv,frames.csv,Player.log}`.
- 압축 비교 이미지: `D:/GE/PhoneExperiment/Logs/phone-view-*.png`, `Logs/ReferenceVisual/phone-view-*.png`.
- [최종 Development 측정 발췌](measurements.txt). 진단 헬퍼는 빌드 사본에만 있으며 저장소의 게임 코드에 추가하지 않았다. Profiler.GetRuntimeMemorySizeLong, ProfilerRecorder GC Allocated In Frame, 250 ms 프로세스/시스템 샘플링, PresentMon을 사용했다.

## 개인 작업과 지원 범위

개인 작업: 원본 게임/리메이크 프로젝트, 최적화 범위·조건 결정, 기존 수동 게임 진행 및 기준선 경로 확인. Codex 지원: 지정된 5개 Import override와 타이머 최소 수정, 분리 사본 빌드·계측 자동화, 결과 집계·문서·Git 기록. 이 기록은 전체 최적화나 전체 기능 회귀 완료를 주장하지 않는다.

다음 작업은 막힌 수동 검증을 먼저 완료하는 것이다. Timer.wav는 별도 후속 후보로만 남기며 이번 변경/측정에서 제외했다. 1024 실험·다른 에셋 최적화도 진행하지 않았다.
