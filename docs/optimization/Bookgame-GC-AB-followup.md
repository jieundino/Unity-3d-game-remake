# Bookgame GC A/B 후속 분석 및 호출 스택 수집 준비

후속 진단: [GC.Alloc 호출 스택 분석](Bookgame-GC-CallStacks.md). 아래는 호출 스택 수집 전의 분석·후보 기록이며, 새로 확인된 사실은 후속 문서에 추가했다.

기존 README·measurements·원시 CSV를 보존한 추가 기록이다. 아래 호출 스택 준비·미확인 항목은 당시 기록이며, 이후 [호출 스택 분석](Bookgame-GC-CallStacks.md)과 [C 실측](Bookgame-GC-BC-results.md)으로 후속 확인했다. 정량 측정과 호출 스택 진단을 분리한다. 게임 코드 수정·재빌드·자동 플레이는 수행하지 않았다.

## 조건 및 데이터 검증

A=현재 Smartphone 압축+변경 전 타이머, B=동일 압축+최적화 타이머. Unity 2022.3.62f2 WindowsPlayer Development, D3D11/RX6600, 1280×720 창, Ultra, VSync1, target -1, seed12345. 정량 실행은 Deep Profile/Allocation Call Stacks OFF다.

최신 3개씩을 생성 순서로 사용자 입력 조건에 대응했다. ① WASD 걷기·점프1~2회, ② 정지, ③ WASD 걷기·다수 점프. CSV에는 입력 이력이 없으므로 A/B 입력 타이밍의 일치까지 검증하지 못했다.

| 조건 | A CSV (Captures 아래) | B CSV | 행 수 A/B |
|---|---|---|---:|
|①|20261225-131608-6647786.csv|20261225-131950-6581356.csv|7463 / 5954|
|②|20261225-131728-7288450.csv|20261225-132101-4556236.csv|5600 / 5861|
|③|20261225-131836-2666738.csv|20261225-132208-2050865.csv|5902 / 5078|

경로는 MEASUREMENT_ROOT/BookGC/{A,B}/Captures/. 6개 모두 프레임 간격 누락·무효 Recorder 0건, lag=1, phaseMask=62로 진입/진행/0초/복귀가 존재한다. 초기 시험 1쌍은 이번 3조건 표에 섞지 않았다.

## 비교 결과

셀은 **A→B (감소율)**, 단위 B. 감소율=(A−B)/A×100, nearest-rank 분위수. 서로 다른 입력 조건에서 각각 1회이며 통계적으로 검증된 개선율이 아니다. 3조건 중앙값을 동일 조건 3회 결과로 제시하지 않는다. max는 단일 표본으로 변동성이 크다.

### 기존 방식의 240프레임 구간

진입 2초+warmup 후 legacy240_index 0~239. 각 240프레임, 약1.45초로 20초 전체를 대표하지 않는다.

| 입력 조건 | p50 | p95 | p99 | max | total |
|---|---:|---:|---:|---:|---:|
| ① 걷기·점프 1~2회 | 88→50 (43.18%) | 88→50 (43.18%) | 216→178 (17.59%) | 418→382 (8.61%) | 22,236→13,164 (40.80%) |
| ② 정지 | 88→50 (43.18%) | 88→50 (43.18%) | 216→178 (17.59%) | 418→382 (8.61%) | 22,222→13,164 (40.76%) |
| ③ 걷기·다수 점프 | 88→50 (43.18%) | 88→50 (43.18%) | 256→204 (20.31%) | 2,106→382 (81.86%) | 24,460→13,318 (45.55%) |

### 타이머 진행 약2~20초 (phase3)

각 2967프레임, B③만2968. 기존 후속 분석의 ‘전체 타이머’ 표는 정확히는 이 구간이다.

| 입력 조건 | p50 | p95 | p99 | max | total |
|---|---:|---:|---:|---:|---:|
| ① 걷기·점프 1~2회 | 88→50 (43.18%) | 216→178 (17.59%) | 302→274 (9.27%) | 5,172→714 (86.19%) | 330,660→206,322 (37.60%) |
| ② 정지 | 88→50 (43.18%) | 216→178 (17.59%) | 320→282 (11.88%) | 5,036→698 (86.14%) | 331,052→205,964 (37.79%) |
| ③ 걷기·다수 점프 | 88→50 (43.18%) | 216→178 (17.59%) | 318→282 (11.32%) | 4,878→2,068 (57.61%) | 335,786→210,646 (37.27%) |

### 진입 포함 약0~20초 (phase2+3)

각3293프레임, B③만3294. 씬 진입 비용이 포함돼 순수 타이머 코드 비용으로 해석할 수 없다.

| 입력 조건 | p50 | p95 | p99 | max | total |
|---|---:|---:|---:|---:|---:|
| ① 걷기·점프 1~2회 | 88→50 (43.18%) | 216→178 (17.59%) | 300→264 (12.00%) | 50,826→46,430 (8.65%) | 411,666→270,884 (34.20%) |
| ② 정지 | 88→50 (43.18%) | 216→178 (17.59%) | 320→274 (14.38%) | 50,826→46,430 (8.65%) | 412,096→270,372 (34.39%) |
| ③ 걷기·다수 점프 | 88→50 (43.18%) | 216→178 (17.59%) | 316→282 (10.76%) | 50,826→46,430 (8.65%) | 416,968→275,054 (34.03%) |

0초 이후 p50/p99는 A①②96 B·A③94 B, B 모두50 B였다. 종료·복귀 체류 시간이 달라 해당 total을 직접 비교하지 않는다. 전환 경계 프레임도 별도 구분해야 한다.

기존 p99 260→300 B 증가 방향은 이번 세 조건에서 재현되지 않았다. 무의미한 동일 반복 측정은 중단한다. 현재 데이터로 점프·Instantiate·UI 중 어느 함수가 스파이크 원인인지 확정하지 않는다. A의 타이머 말기 max와 B③ max 차이도 호출 스택 증거가 없다.

## 호출 스택 진단 준비 — 기존 빌드 재사용

- 빌드 도우미 Source/BookGcBuild.cs와 B/GuiltyEscape_Data/boot.config에서 Development, connectProfiler=false, Deep Profiling Support=false, player-connection-mode=Listen을 확인했다. 수동 연결 가능한 구성이다. 실제 연결 성공은 Player를 실행하지 않아 미검증이다.
- 우선 B/Run-B.cmd 사용. 최적화 후 남은 할당을 진단하고 비교가 필요할 때만 A를 같은 절차로 진단한다. 새 빌드는 필요하지 않다.
- Unity2022.3.62f2에서 분리 사본 MEASUREMENT_ROOT/PhoneExperiment/Project를 열고 Window > Analysis > Profiler. Editor Play Mode가 아닌 해당 WindowsPlayer를 Attach to Player/Active Profiler에서 선택한다.
- Deep Profile OFF, Call Stacks 드롭다운의 GC.Alloc ON. CPU Usage의 Timeline 또는 Hierarchy/Raw Hierarchy를 사용한다.
- 중요: 기존 BookGcCapture는 시작 시와 F8에서 Profiler.enabled 및 enableAllocationCallstacks를 false로 만든다. **F8 이후 Profiler의 Record를 OFF→ON, GC.Alloc Call Stacks도 OFF→ON으로 다시 적용**해야 한다. 이후 매 프레임 끄는 코드는 없다. 체크 상태만 믿지 말고 실제 GC.Alloc 표본에 호출 스택이 나오는지 확인한다.
- F7로 Manager 초기화→서재→교정 완료, F8로 Bookgame 진입. 이후 위 설정을 다시 적용하고 사용자가 직접 플레이한다. 우선 타이머가 진행되는 몇 초만 기록하고 Record OFF. 준비·창 전환으로 손실된 초는 정상 측정으로 간주하지 않는다.
- 타이머 진행 샘플에서 GC.Alloc 선택→Call Stack/Related Data 확인. 함수명·할당 크기·프레임·타이머 진행 시점/입력 조건을 기록한다. 스택이 안 보이면 진단을 멈추고 연결·재적용 여부를 확인한다. 필요할 경우에만 새 수동 진단 실행으로 0초 이후를 별도 수집한다.
- 최소 필요 구간의 Profiler capture를 MEASUREMENT_ROOT/BookGC/CallStacks/B-timer-고유시각.raw로 저장한다. 0초 진단은 B-zero-고유시각.raw로 분리한다. 이 디렉터리는 필요할 때 생성하며 큰 장시간 캡처·Memory snapshot은 추가하지 않는다.
- F9로 진단을 종료할 수 있다. 이때 생긴 CSV도 호출 스택 ON의 **진단 데이터**다. 기존 capture의 .txt는 OFF를 고정 문구로 저장하므로, 실제 설정을 반영한다고 믿으면 안 된다. 진단 실행의 시각과 파일명을 별도 메모하고 정량 비교에서 제외한다.
- 실제 연결·스택 수집·플레이는 사용자 작업으로 남아 있다. 체크한 대상은 빌드 구성과 계측 소스이며 연결 성공을 주장하지 않는다.

## 호출 스택에서 확인할 후보

| 후보 | 코드상 근거 | 확인할 사항 |
|---|---|---|
|BookGameTimer.Update의 ToString/UI Text|A 매프레임 float 문자열, B 표시 초 변경 때만 문자열|타이머 변경 프레임의 System.*.ToString/UI Text 관련 스택|
|BulletSpawner/Bullet|Instantiate/Destroy 호출 존재|생성·파괴 프레임에서 실제 managed GC.Alloc이 발생하는지|
|0초 이후 종료 처리|time<=0에서 매프레임 패널 활성·텍스트0 대입·Destroy 호출. A의 ToString은 그 전에 수행됨|호출 횟수와 실할당 스택. API 호출 자체를 할당이라고 단정하지 않음|
|기타|현재 원인 미확인|Profiler에 실제 나타난 함수만 추가|

## 별도 이슈 — 이동 정지 지연

Bookgame에 연결된 Assets/Scripts/PlayerMove.cs:96~123에서 GetAxis→normalized→CharacterController.Move를 확인했다. InputManager 키보드 축 Gravity3/Sensitivity3와 같은 이름의 조이스틱 축도 존재한다. 감소 중인 작은 입력 벡터의 정규화가 이동을 지속시키는 후보이며, 기기 입력도 확인 대상이다. A/B 타이머 실험에서 이 코드는 바꾸지 않았다. 사용자 체감1.5초는 GC CSV로 검증할 수 없고 원인 확정도 불가하다. 원래의 코드와 입력 설정은 수정하지 않는다. 향후 키 해제·축 값·실제 변위를 별도 조사한다.

## 근거

- 기존 정량 근거: 이 문서 상단 CSV 및 각 .csv.txt. 기존 docs/optimization/README.md와 measurements.txt는 별도 기준선이다.
- 계측/빌드 근거: MEASUREMENT_ROOT/BookGC/Source/{BookGcCapture.cs,BookGcBuild.cs}, A/B 실행 cmd, boot.config.
- [Unity Profiler CPU Usage 및 GC.Alloc](https://docs.unity3d.com/2022.3/Documentation/Manual/ProfilerCPU.html)
- [Allocation call stacks의 오버헤드](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Profiling.Profiler-enableAllocationCallstacks.html)

호출 스택 수집은 할당마다 오버헤드가 있어 기존 정량 수치와 분리한다. 아직 호출 스택으로 확인된 원인은 없다.

