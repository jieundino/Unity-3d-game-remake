# Guilty Escape 최적화 작업 — GPT 인계용 포트폴리오 원고

> 아래 원고는 측정값과 검증 범위를 보존해 Notion에 옮길 수 있도록 구성했다. 변경 후 Release 전체 플레이 검증은 완료되지 않았으며, 통계적으로 확정된 성능 개선이라고 표현하지 않는다.

## 프로젝트

**Guilty Escape | Unity Windows Player 성능 최적화**  
Unity 2022.3.62f2 · Windows x64 · D3D11 · 개인 리메이크 저장소  
원본 기준: `jieundino/3D-Contents-Game-Moon_Final` commit `4475fc3d`  
개인 저장소: [Unity-3d-game-remake](https://github.com/jieundino/Unity-3d-game-remake/tree/perf/guilty-escape-optimization)  
작업 브랜치: `perf/guilty-escape-optimization` · 초기 기록 기준 커밋 `2abb5c00e6819328549a32ec29357b2dd22dc25a`

## 목표와 접근

Windows Player에서 확인한 큰 텍스처 메모리 점유를 줄이고, 책 미니게임 타이머의 프레임별 문자열 생성을 줄였다. 원본 프로젝트는 수정하지 않고 개인 리메이크 저장소에만 적용했다. 기존 Windows 기준선과 정적 분석을 재사용하고, 초기 변경 후 측정은 항목별1회였고, 이후 TimerControl은 기존 무입력 B1회와 추가 C3회를 별도로 비교했다.

## 기준 장비와 조건

- Windows 11 Home build 26300, AMD Ryzen 7 5800X 8코어/16스레드, RAM 63.92 GiB
- AMD Radeon RX 6600, driver 32.0.21030.2001, Direct3D 11
- Unity 2022.3.62f2 (`7670c08855a9`), Windows x64 Player, 1280×720 창 모드, Ultra, VSync 1, 165 Hz 모니터
- 시작 씬 GameStart. 플레이어 측정 시 Editor와 Profiler 종료

## 변경 사항과 수치

### Smartphone 텍스처 압축

본체 텍스처 5개의 Windows Standalone import override만 조정했다. AO/albedo/mask/specular는 BC7, normal은 BC5. 2048×2048 해상도와 mipmap을 유지했으며, 화면 텍스처는 기존 DXT1 그대로 뒀다.

| 측정 항목 | 변경 전 | 변경 후 | 차이 |
|---|---:|---:|---:|
| Smartphone 6개 Native Size 합 | 112,200,680 B (107.00 MiB) | 28,314,740 B (27.00 MiB) | −83,885,940 B (−80.00 MiB, −74.76%) |
| 본체 맵 1개 | 22,370,126 B | 5,592,938 B | −16,777,188 B |
| smartphone_screen | 350,050 B | 350,050 B | 변화 없음 |
| 메인 씬 전체 Texture2D | 753,652,649 B | 669,766,709 B | −83,885,940 B |
| Release 배포 파일 크기 | 1,067,052,864 B | 994,366,402 B | −72,686,462 B (−6.81%) |

최종 Development Player에서 5개 본체 텍스처의 실제 로드 포맷(BC7/BC5), 2048 크기, 12 mip을 확인했다. Screen은 DXT1, 512×1024, 11 mip으로 유지됐다. 압축 전후 동일 카메라 근접 렌더 영역의 RGB 평균 절대 차이는 0.076/255, 최대 차이는 27, 8 초과 채널은 0.0357%였다. 눈에 띄는 화면 회귀는 관측하지 못했지만 실제 게임 내 단서 판독과 상호작용은 미검증이다.

### 책 미니게임 GC 할당

`Assets/Scripts/BookGameTimer.cs`에서 매 프레임 `time.ToString()`을 호출하던 코드를 정수 초가 바뀔 때만 UI 문자열을 갱신하도록 바꿨다. float 타이머와 20초 제한, 종료 및 씬 복귀 로직은 유지했다. 표시 방식은 매 프레임 소수 시간이던 기존 동작에서 올림한 정수 초로 바뀐다.

| Development Player GC Alloc/frame | 기준선 | 변경 후 1회 | 참고 변화 |
|---|---:|---:|---:|
| 책 씬 p50 | 88 B | 50 B | −38 B (−43.18%) |
| 책 씬 p95 | 214 B | 178 B | −36 B |
| 책 씬 p99 | 260 B | 300 B | +40 B |

변경 전 기준선은 기존 Development 측정, 변경 후는 제어된 Player 측정 240프레임이다. 꼬리 할당(p99)은 증가했으므로 전체 프레임 할당이 일관되게 개선됐다고 결론 내리지 않는다. 이 초기 측정만으로 원인을 확정하지 않았다. 이후 호출 스택에서 확인한 잔여 TimerControl 할당과 C3회 후속 결과는 아래 별도 절에 기록한다. BulletSpawner의 Instantiate와 Bullet의 Destroy는 실제 병목이라는 근거가 없어 건드리지 않았고 Object Pooling을 추가하지 않았다.

## TimerControl 추가 최적화 — B 1회/C 3회

### 호출 스택으로 확인한 문제와 최소 수정

Bookgame 최적화 B에 남은 지속적인50 B/frame을 별도 GC.Alloc 진단으로 조사했다. RAW233028/233455에서 각300프레임·TimerControl.Update 상위 샘플600건/15,000 B를 확인했고, 233455의 Int32.ToString 스택과 분·초 문자열을 매프레임 만드는 코드가 대응했다. 별도로 책 생성/충돌 할당과 0초 패널의 단발 UI 할당도 확인했으나 이번 수정 대상에서 제외했다.

Assets/Scripts/TimerControl.cs에서 마지막 분·초를 저장하고 표시값이 달라질 때만 ToString 및 UI Text를 갱신했다. 캐시 초기값-1로 첫 Update의00→0 표시도 보존했다. 기존 시간 감소·분/초 계산·표시 형식·씬/종료 처리는 유지했다. 책 pooling,0초 UI,이동 지연 코드는 수정하지 않았다. 수정 전후 소스의 최소 Unity 스텁 비교60,100회에서 시간·문자열·isEnd 동등성을 확인했고 C Development 빌드를 생성했다.

### 정량 조건과 실행별 결과

기존 무입력 B1회 데이터를 재사용하고, 사용자 C 무입력3회를 분석했다. Unity2022.3.62f2 WindowsPlayer Development/RX6600/D3D11/1280×720/Ultra/VSync1/target-1/seed12345. Deep Profile·Allocation Call Stacks OFF. 3회 모두 유효 Recorder·lag1·연속 프레임·진입/진행/0초/복귀 구간을 확인했다. 호출 스택 ON 진단과 정량 CSV는 분리했다.

| C 실행 | 약0~20초 프레임 | p50/p95/p99 B | max B | total B |
|---|---:|---:|---:|---:|
|1회|3,293|0 / 128 / 214|46,332|106,194|
|2회|3,293|0 / 128 / 214|46,356|106,242|
|3회|3,293|0 / 128 / 206|46,380|106,204|

다음 표는 **기존 B1회 대비 C 실행별 통계의 중앙값**이며, 전체 프레임을 합쳐 산출한 분위수가 아니다. 모든 숫자는 할당량 B, 감소율은 참고 비교다.

| 구간 | p50 B→C | p95 B→C | p99 B→C | max B→C | total B→C | total 감소율 |
|---|---:|---:|---:|---:|---:|---:|
|240프레임|50→0|50→0|178→128|382→332|13,164→1,190|90.96%|
|진행 약2~20초|50→0|178→128|282→214|698→648|205,964→58,082|71.80%|
|진입 포함 약0~20초|50→0|178→128|274→214|46,430→46,356|270,372→106,204|60.72%|

240프레임 구간은 C3회 모두 p50/p95/p99=0/0/128 B로 동일했다. 약2~20초의 C p99는214/214/208 B, total은58,082/58,082/58,044 B였다. 이 구간의 p99 중앙값 감소율은24.11%다. 단, C3 max708 B는 B698 B보다 높았으므로 모든 스파이크가 줄었다고 주장하지 않는다. p50=0도 전체 게임의 모든 프레임 무할당을 의미하지 않는다.

### 검증 범위와 포트폴리오 해석

- 이번 결과는 TimerControl의 지속적 할당 감소가 C3회에서 일관되게 관측됐다는 근거다. B1회/C3회이므로 통계적으로 검증된 개선이라고 표현하지 않는다.
- 0초·복귀 체류 시간이 달라 해당 total 비교는 제외했다. 0초 UI max78,624 B가 C3회 모두 남았고 이를 해결한 성과로 기록하지 않는다.
- 기존 BookGameTimer 초기 p99 증가260→300 B와 이번 TimerControl 후속 결과는 별도 실험이다. 초기 측정값을 덮어쓰거나 초기 증가 원인이 확정됐다고 표현하지 않는다.
- 사용자 C3회에서 Bookgame20초 진행·0초·서재 복귀를 확인했다. 전역10분 타이머 만료,전체 씬/GameClear,모든 일시정지·표시 회귀를 확인한 것은 아니다. FPS·Frame Time·Private Bytes 개선은 이번 측정으로 주장하지 않는다.
- TimerControl 변경은 아직 미커밋이며 기존 구현 커밋2abb5c0/6b8281a의 성과에 섞지 않는다. 이전 B 빌드와 모든 CSV/RAW는 보존했다.

[실행별 상세 비교와 한계](Bookgame-GC-BC-results.md) · [호출 스택 근거](Bookgame-GC-CallStacks.md)

원본: D:/GE/BookGC/B/Captures/20261225-132101-4556236.csv, C/Captures/20261225-{153123-1108535,154055-2780767,154321-0313844}.csv. 각 .csv.txt에 환경 기록이 있다. RAW는 CallStacks/B-timer-20261225_{233028,233455}.raw이며 정량 결과에 합치지 않는다. C 빌드 로그 Logs/Build-C.log, 비교 소스 C-source/TimerControl.{B,C}.cs.txt를 보존했다.
## Release 측정

기준선은 기존 Release 3회 중앙값이고, 변경 후는 Release 1회뿐이다. 프레임 비교는 같은 GPU/해상도/품질/VSync 조건의 타이틀 안정 구간이며 전체 메인 게임 측정이 아니다.

| 항목 | 기준선: 3회 중앙값 | 변경 후: 1회 | 해석 |
|---|---:|---:|---|
| 타이틀 Private Bytes | 336.4 MiB | 337.46 MiB | 유의미한 메모리 감소 증거 없음 |
| 타이틀 Working Set | 208.5 MiB | 202.43 MiB | 단일 관측치, 변동 가능 |
| 프레임 간격 p50 | 6.057 ms | 6.056 ms | 사실상 동일 |
| p95 | 6.158 ms | 6.158 ms | 사실상 동일 |
| p99 | 6.207 ms | 6.266 ms | 단일 측정에서 더 높음 |
| 변경 후 전체 실행 최고 Private / WS | 기준선 전체 경로 2,463.7 / 1,014.4 MiB | 337.46 / 209.66 MiB | 변경 후는 타이틀 구간만 관측해 직접 비교 불가 |

변경 후 Release 실행은 51.61초였다. 시스템 Commit 최대 25.47 GiB, Commit Limit 67.92 GiB. 메인 씬에 진입하지 못해 로딩·재시작의 변경 후 Private Bytes와 Working Set은 미확인이다. 따라서 Release 프레임 성능 개선이나 전체 게임 메모리 절감을 주장하지 않는다.

## 씬 복귀와 자원 유지 조사

최종 Development Player 제어 경로 1회에서 `GameStart → Game Main Scene → StudyRoom → Bookgame → StudyRoom → Game Main Scene → GameStart` 전환을 완료했다. 책 진입/복귀는 기존 게임 함수를 호출했고 나머지는 직접 씬 로드했다.

| 로드 단계 | Texture2D | RenderTexture | AudioClip | Mesh |
|---|---:|---:|---:|---:|
| 메인 첫 진입 | 186 / 669,766,709 B | 36 / 187,089,216 B | 8 / 64,421,718 B | 158 / 15,544,730 B |
| 책 씬 복귀 후 메인 | 186 / 669,832,245 B | 36 / 187,089,216 B | 8 / 64,421,718 B | 159 / 15,559,890 B |

Texture2D 차이는 +65,536 B, Mesh는 +1개/+15,160 B. RT와 AudioClip 수 및 크기는 동일했다. 이것만으로 누수를 확정하지 않았다. 첫 타이틀과 재시작 타이틀도 같은 씬/동일 로드 상태가 아니며, 장시간 누적 추세와 잔존 GameObject/AudioSource 개수는 미확인이다. `BgMusicManager`는 DontDestroyOnLoad 싱글톤과 sceneLoaded 등록/해제를 사용한다. 중복 방지 코드가 보이나 `CamDontDestory`의 다른 타입 검색 등 의심 지점은 남아 있다. 명확한 누수 증거가 없어 코드를 수정하지 않았다.

## 기능 검증 및 한계

- 최종 Windows x64 Release 및 Development 빌드 각각 1회 성공, Player 정상 종료 코드 0.
- Development 제어 경로의 메인/책/복귀/타이틀 전환은 1회 성공. Unity 수동 퍼즐 플레이 전체를 통과한 검증은 아니다.
- 타이머 소스를 최소 Unity 스텁에서 점검해 동일 초 갱신 억제, 초 감소, 타임아웃 패널/정지, StudyRoom 복귀 동작을 확인했다. 실제 플레이 중 일시정지·충돌·20초 만료 동작은 수동 확인이 필요하다.
- 스마트폰의 근접 렌더 비교는 완료. Release에서 실제 상호작용·단서 판독은 미확인.
- 변경 후 Release의 메인 진입, 재시작, GameClear 회귀는 미검증이다. 기존 기준선에서는 사용자 플레이로 책/화장실 경로를 각각 1회, GameEnding→GameClear를 확인했으나 변경 후 검증으로 간주하지 않는다.
- 초기 Release 비교는 기준선3회 대 변경 후1회이며, 후속 TimerControl 비교는 Development B1회/C3회다. 플레이 경로·빌드 유형·측정 구간을 구분하며 감소율은 참고 수치다. 통계적 유의성이나 전체 게임 회귀 완료를 주장하지 않는다.
- Timer.wav와 기타 에셋, 1024 해상도, RenderTexture, 미사용 에셋 정리는 이번 범위에 포함하지 않았다.

## 작업 범위

개인 작업 범위: 원본 프로젝트와 개인 리메이크 저장소 설정 및 기준선·게임 플레이 경로 제공. Codex 지원 범위: 지정된 텍스처 import 설정과 타이머 최소 수정, 분리 빌드 사본·계측 실행, 수치 집계 및 문서화. 변경 사항은 개인 리메이크 저장소 브랜치에만 기록했다.

## 근거 자료

- [최적화 기록 및 코드](https://github.com/jieundino/Unity-3d-game-remake/tree/perf/guilty-escape-optimization)
- [최종 커밋](https://github.com/jieundino/Unity-3d-game-remake/commit/2abb5c00e6819328549a32ec29357b2dd22dc25a)
- 원본 기준선: `D:/GE/Guilty-Escape-Windows-baseline.md`
- 실험 계획: `D:/GE/Guilty-Escape-optimization-plan.md`
- 최종 Release 실행 로그: `D:/GE/PhoneExperiment/Logs/Final-R01/`
- 최종 Development 측정 로그: `D:/GE/PhoneExperiment/Logs/Final/Development-player.log`
- 텍스처 시각 비교 캡처: `D:/GE/PhoneExperiment/Logs/` 및 `ReferenceVisual/`

### Notion 편집 시 GPT에게 전달할 유의사항

이 원고를 대상 Notion 포트폴리오 페이지의 최적화/프로젝트 섹션에 반영한다. 페이지 기존 구조와 사용자가 작성한 내용을 보존하고, 수치·측정 횟수·검증 한계를 축약 과정에서 삭제하지 않는다. 변경 후 Release 측정은 1회 타이틀만이므로 전체 게임 Release 성능 개선으로 과장하지 않는다. 수동 검증 필요 항목을 성공 처리하지 않는다.
