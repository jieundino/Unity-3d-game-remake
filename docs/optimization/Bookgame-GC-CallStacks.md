# Bookgame GC.Alloc 호출 스택 진단

기존 정량 결과를 보존하는 추가 진단이다. 본 문서는 C 구현 전 진단 시점의 기록이며, 후속 구현과 실측은 [B/C 결과](Bookgame-GC-BC-results.md)를 참고한다. 게임 코드 수정·게임 빌드·자동 플레이는 수행하지 않았다. 저장된 RAW를 Unity 2022.3.62f2의 별도 소형 Reader로 읽었다.

| RAW (MEASUREMENT_ROOT/BookGC/CallStacks 아래) | 프레임 | GC.Alloc 표본 | 스택 주소 포함 | 총 할당 B | 최대 프레임 B |
|---|---:|---:|---:|---:|---:|
|B-timer-20261225_233028.raw|300|828|828|22,484|758 (49번)|
|B-timer-20261225_233455.raw|300|784|784|97,922|78,674 (211번)|

두 캡처 모두 BookGameTimer.Update와 PlayerMove.Update가 300프레임 존재한다. 233455에는 BookGameTimer.Update가 패널을 활성화하며 발생하는 UI 초기화·메시 생성 구간이 포함된다. 프레임 번호는 RAW 안의 인덱스이며 기존 CSV의 게임 프레임 번호와 직접 대응하지 않는다. 스택 주소는 전 표본에 존재하지만 일부 메서드 이름은 해석되지 않았다. 아래에서는 해석된 호출 스택과 RawFrameDataView의 상위 샘플 경로를 구분했다.

## 확인된 할당 경로

- **TimerControl.Update:** 두 파일 모두 상위 샘플 기준 600건/15,000 B, 300프레임 내내 2건/50 B씩이다. 233455에서 TimerControl.Update → Int32.ToString → Number.FormatInt32가 해석됐다. Assets/Scripts/TimerControl.cs:71~72의 분·초 ToString 매프레임 호출과 부합한다. 기존 B의 공통 50 B/frame을 설명하는 실제 게임 코드 할당 근거다. 단, 이전 CSV 모든 프레임을 이 RAW와 일대일 대응한 것은 아니다.
- **BookGameTimer.Update:** 각 캡처에서 직접 상위 샘플로 2건/48 B. Int32.ToString 스택과 표시 초 변경 코드가 부합한다. 프레임마다 할당하는 경로로 관측되지 않았다.
- **책 생성·충돌 경로:** 233028에서 Instantiate.Produce ← Instantiate ← BulletSpawner.Update 26건/1,456 B, BulletSpawner.Update 직접 하위 30건/720 B, Bullet.Start 26건/624 B, Bullet.OnTriggerEnter 126건/4,010 B. 233455에서도 동일 계열 경로가 존재한다. 네이티브/미해석 스택은 이 상위 샘플 경로로 분류했으며, Destroy 자체가 할당의 단독 원인이라고 확정하지 않는다. Bullet.OnTriggerEnter의 어느 내부 호출에서 발생했는지는 추가 분리가 필요하다.
- **0초 패널 표시와 UI:** 233455의 211번 프레임에서 Text.OnEnable ← GameObject.Activate ← BookGameTimer.Update 24건/32,960 B, CanvasUpdate.PreRender 아래 UI 메시 재구성 21건/45,216 B. 해석된 스택에 TextGenerator 생성, Text.OnPopulateMesh, VertexHelper.AddVert/AddTriangle이 존재한다. 해당 프레임 전체는 78,674 B다. 큰 일회성 UI 활성화/메시 생성 할당은 확인했으나, 종료 코드가 매프레임 실행된다는 사실만으로 같은 대규모 할당이 계속 반복된다고 주장하지 않는다.
- **기타:** 233028의 PlayerMove.OnTriggerEnter 관련 Mono.JIT 10건/392 B와 직접 구간 3건/114 B가 보인다. 이동 지연 원인이나 상시 비용으로 일반화하지 않는다.

## 해석과 다음 단계

이 두 파일은 호출 스택 진단에 사용할 수 있다. 다만 각 300프레임의 서로 다른 구간이고 호출 스택 수집 오버헤드가 있으므로, 기존 A/B p50/p95/p99 및 total 개선율에 합치지 않는다. 기존 p99 증가 260→300 B의 원인이 확정된 것도 아니다.

추가 수집보다 우선 기존 증거를 바탕으로 TimerControl의 표시 변경 시점 갱신을 별도 최적화 후보로 검토할 수 있다. 책 생성/충돌 경로와 0초 패널의 단발 초기화 비용은 독립적으로 다뤄야 하며, 현재 증거만으로 pooling이나 광범위한 UI 변경을 시작하지 않는다. 게임 코드는 아직 변경하지 않았다.

원시 스택 집계와 샘플별 상세: MEASUREMENT_ROOT/BookGC/CallStacks/B-{233028,233455}-{summary.txt,GC-details.tsv}. 미해석 스택의 상위 샘플 확인: 같은 경로의 B-{233028,233455}-context-{summary.txt,details.tsv}. 원본 RAW는 변경하지 않았다.
