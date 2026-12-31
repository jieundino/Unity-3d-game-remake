# Guilty Escape — Remake

2022년 팀 프로젝트로 제작한 Unity 3D 1인칭 퍼즐·추리 게임을 기반으로 한 개인 리메이크 프로젝트입니다. WindowsPlayer에서 리소스 메모리와 GC.Alloc을 측정하고, 텍스처 압축과 타이머 UI 갱신을 수정해 변경 전후를 비교했습니다.

## Preview

![WindowsPlayer에서 캡처한 Smartphone 근접 렌더](docs/images/smartphone-windowsplayer.png)

기존 Development WindowsPlayer의 동일 카메라 시각 비교에 사용한 Smartphone 근접 렌더 캡처입니다.

## Optimization Highlights

- **Smartphone Native Size 107→27 MiB:** 2048 해상도·Mipmap을 유지하고 본체 맵 5개의 Windows 포맷을 BC7/BC5로 변경해 **74.76% 감소**.
- **Release 배포 크기 6.81% 감소:** 동일한 배포 제외 기준으로 1,067,052,864→994,366,402 B.
- **Bookgame 지속 할당 감소:** 무입력 약 2~20초 구간의 GC Alloc/frame p50 **88→50→0 B**, 할당 합계 A→C **82.46% 감소**. A/B 각 1회, C 3회 실행별 통계 중앙값의 참고 비교입니다.
- **호출 스택으로 잔여 원인 확인:** `TimerControl.Update → Int32.ToString`의 매프레임 분·초 문자열 생성을 확인하고, 표시값 변경 시에만 갱신하도록 수정했습니다.

## Project Overview

밀실 살인사건 현장을 배경으로 10분 안에 단서를 모으고 사건의 진실을 추리하는 게임입니다. 원본에는 공간 탐색·오브젝트 조사, 체스·책 피하기·욕조 청소·애너그램 미니게임, 경찰 심문을 통한 엔딩 분기가 있습니다.

| 항목 | 내용 |
|---|---|
| 원본 / 개인 리메이크 시작 | 2022년 팀 프로젝트 / 2026년 12월 |
| 장르 | 3D Puzzle / Mystery / Escape Room |
| 기술 | Unity 2022.3.62f2 · C# · Windows x64 · Direct3D 11 |
| 현재 범위 | 원본 소스 보존, 개인 저장소에서 성능 분석·최소 수정·측정 비교 |
| 원본 기준 | `4475fc3d` |

[Original Repository — Guilty Escape](https://github.com/jieundino/Guilty-Escape-Legacy)

## Technical Improvements

### Smartphone Texture — BC7 / BC5

`Assets/Prefabs/Smartphone/`의 AO·Albedo·Mask·Specular에 BC7, Normal에 BC5를 적용했습니다. Windows Standalone override만 바꾸고 2048×2048·Mipmap·머티리얼 참조를 유지했습니다. 이미 DXT1인 `smartphone_screen`은 변경하지 않았습니다.

Development WindowsPlayer에서 실제 로드 포맷과 Native Size를 확인했습니다. 동일 카메라의 압축 전후 근접 렌더에서는 뚜렷한 회귀를 관측하지 못했으며, 실제 단서 판독·상호작용 회귀는 별도 검증이 남아 있습니다.

### BookGameTimer — 표시 변경 시 갱신

`Assets/Scripts/BookGameTimer.cs`의 매프레임 `float.ToString()`을 표시 초가 바뀔 때만 호출하도록 수정했습니다. 내부 float 시간과 20초 제한·종료·복귀 처리는 유지하고, 화면 표시는 올림한 정수 초로 변경했습니다.

### A/B 비교 — 초기 p99 증가 추적

초기 240프레임 측정에서는 p99가 260→300 B로 증가했습니다. 이후 걷기·소수 점프, 무입력, 걷기·다수 점프 조건을 A/B 각각 1회씩 비교했으며, 세 조건에서 증가 방향은 재현되지 않았습니다. **초기 증가의 정확한 원인은 미확정**입니다. 서로 다른 입력 조건의 3개 실행을 동일 조건 3회로 취급하지 않았습니다.

### GC.Alloc 호출 스택 — 지속 할당과 간헐 할당 구분

정량 측정과 분리한 Allocation Call Stacks ON 진단에서 다음을 확인했습니다. Deep Profile은 OFF로 유지했습니다.

- `TimerControl.Update`: 300프레임에서 600건·15,000 B, 매프레임 두 번의 `Int32.ToString`에 대응하는 **50 B/frame**.
- `BulletSpawner.Update → Instantiate`, `Bullet.Start`, `Bullet.OnTriggerEnter` 아래의 간헐 할당. `Destroy` 단독 원인으로 확정하지 않았습니다.
- 0초 패널 활성화 시 `Text.OnEnable`, `TextGenerator`, UI 메시 생성 경로. 해당 프레임 전체 **78,674 B**를 확인했지만 매프레임 반복되는 대규모 할당이라고 일반화하지 않았습니다.

### TimerControl — 분·초 변경 시 갱신

`Assets/Scripts/TimerControl.cs`에 직전 표시 분·초를 저장해, 값이 달라질 때만 문자열 생성과 UI Text 갱신을 하도록 수정했습니다. 기존 계산·초기 표시·표시 형식·시간 진행·만료 처리를 유지했습니다. B 빌드와 측정 원본을 보존하고 이 변경만 적용한 C 빌드를 비교했습니다.

책 Object Pooling, 0초 UI, 이동 입력 코드는 수정하지 않았습니다.

## Performance Benchmark

### Texture 및 Release 배포 크기

| 항목 | 변경 전 | 변경 후 | 감소 |
|---|---:|---:|---:|
| Smartphone 6개 Native Size | 107.00 MiB | 27.00 MiB | 80.00 MiB / **74.76%** |
| Release 배포 파일 합계 | 1,067,052,864 B | 994,366,402 B | 72,686,462 B / **6.81%** |

Texture는 WindowsPlayer Native Object 크기 합계이며 프로세스 메모리 전체를 뜻하지 않습니다. 배포 크기는 양쪽 모두 `BurstDebugInformation_DoNotShip` 파일을 제외했습니다. Release 크기는 Smartphone·BookGameTimer 반영 빌드의 기존 결과이며, C는 Development GC 추가 실험입니다.

### 무입력 Bookgame 약 2~20초

| GC Alloc 지표 | A: 변경 전 타이머 | B: BookGameTimer 수정 | C: TimerControl 추가 수정 |
|---|---:|---:|---:|
| p50 (B/frame) | 88 | 50 | 0 |
| p95 (B/frame) | 216 | 178 | 128 |
| p99 (B/frame) | 320 | 282 | 214 |
| total (B) | 331,052 | 205,964 | 58,082 |

**A/B는 무입력 각 1회, C는 동일 무입력3회의 실행별 통계 중앙값**입니다. 표본 전체를 합친 분위수가 아닙니다. A/B는 3가지 입력 비교 중 무입력 실행만 사용했습니다. 진행 구간은 B 2,967프레임, C 2,966~2,967프레임입니다.

- A→C total 감소: **82.46%** / B→C: **71.80%**.
- C의 240프레임 비교 구간은 3회 모두 p50/p95/p99 **0/0/128 B**로 동일했습니다.
- C 3회차 진행 max는 708 B로 B 698 B보다 높았습니다. 모든 스파이크가 개선된 것은 아닙니다.

측정 환경은 Windows 11 Home 26300, Ryzen 7 5800X, RAM 63.92 GiB, RX6600(driver 32.0.21030.2001), Unity 2022.3.62f2 Development WindowsPlayer, D3D11, 1280×720 창, Ultra, VSync 1, 165 Hz, targetFrameRate -1, seed 12345입니다. A/B/C 모두 현재 Smartphone 압축 설정과 같은 계측 코드를 사용했습니다.

`ProfilerRecorder`의 `GC Allocated In Frame`을 사전 할당 버퍼에 수집하고 종료 후 CSV로 저장했습니다. 프레임 교정·Recorder 유효성·누락을 확인했고, 정량 측정에서는 Deep Profile/Allocation Call Stacks를 껐습니다. 감소율은 횟수가 다른 실행 간 참고 비교이며 통계적 유의성을 주장하지 않습니다.

## Validation & Limitations

- **확인:** Windows x64 Release/Development 빌드, 실제 Texture 포맷·Native Size, C 3회 Bookgame 20초 진행·0초·서재 복귀, CSV 프레임 연속성과 교정.
- **로직 점검:** 기존/수정 TimerControl 소스를 최소 Unity 스텁에서 60,100회 Update 비교해 초기 표시·시간 진행·분 경계·일시정지 deltaTime0·만료 상태의 동등성을 확인했습니다. Player 전체 회귀를 대체하지는 않습니다.
- **남은 검증:** 전역10분 타이머 만료, 모든 씬·일시정지·표시 조건, 최적화 후 스마트폰 상호작용과 전체 GameClear 경로. 기존 원본의 수동 책·화장실 각 1회 및 GameClear 도달 기록을 최적화 후 성공으로 전용하지 않습니다.
- **비교 제외:** 0초·서재 체류 시간이 달라 해당 total은 직접 비교하지 않았습니다. 호출 스택 ON 진단 수치도 정량 A/B/C 결과에 합치지 않았습니다.
- **성과 범위:** p50=0은 모든 프레임 또는 전체 게임의 GC 할당 제거를 뜻하지 않습니다. FPS 개선·전체 게임 프로세스 메모리 감소·누수 해결은 입증하지 않았습니다. 0초 UI의 단발 할당도 남아 있습니다.
- Release 기준선은 3회 중앙값, 변경 후 Release는 타이틀 1회여서 전체 게임 전후 비교가 성립하지 않습니다. Bookgame 결과는 Development 측정입니다.

## Technical Documentation

| 문서 | 내용 |
|---|---|
| [최적화 결과 요약](docs/optimization/README.md) | 초기 기준선·최종 결과·조건·한계 |
| [Bookgame A/B 비교](docs/optimization/Bookgame-GC-AB-followup.md) | 입력 조건 3가지, 초기 p99 증가 미재현, 프레임 계측 |
| [GC.Alloc 호출 스택](docs/optimization/Bookgame-GC-CallStacks.md) | 지속 할당·책 생성/충돌·0초 UI 경로 |
| [TimerControl B/C 결과](docs/optimization/Bookgame-GC-BC-results.md) | C 3회 통계·감소율·검증 범위 |
| [BGM Streaming·입력 수정](docs/optimization/BGM-Streaming-and-Input-fixes.md) | 수정 위치·원인·예상 효과·남은 검증(변경 후 미측정) |
| [초기 Development 측정 발췌](docs/optimization/measurements.txt) | WindowsPlayer 포맷·자원 크기·GC 표본 |

개인 작업은 개선 범위·실험 조건 결정, 수동 플레이와 경로 확인, 결과 검토입니다. Codex는 Import Settings와 타이머 최소 수정, 분리 사본 빌드·계측 도구·저장 캡처 분석, 집계·문서·Git 작업을 지원했습니다. 원본 게임은 팀 프로젝트이며 현재 분석·개선은 개인 리메이크 저장소에서 진행했습니다.

## Development Roadmap

완료한 작업:

- [x] 원본 보존 및 WindowsPlayer 기준선 확보
- [x] Smartphone BC7/BC5 적용·Native Size 및 근접 렌더 비교
- [x] BookGameTimer 갱신 최소화·입력 조건별 A/B 확인
- [x] GC.Alloc 호출 스택 분석·TimerControl 수정·C 3회 비교
- [x] 구현·측정 조건·한계를 기술 문서로 기록

다음 작업:

- [ ] 최적화 후 전역 타이머·스마트폰 상호작용·GameClear 전체 회귀 검증
- [ ] BGM Streaming·마우스 감도·이동 정지 지연 수정(코드 반영 완료)의 빌드·플레이 검증 및 AudioClip 메모리 측정
- [ ] 필요성이 확인된 경우에만 책 생성/충돌 및 0초 UI 비용 개선 검토
