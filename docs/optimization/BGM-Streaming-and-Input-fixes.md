# BGM Streaming 및 입력 처리 수정

작성일: 2026-12-31. 정적 분석을 근거로 수정했으며, **Unity 컴파일·빌드·실행과 변경 후 성능 측정은 아직 하지 않았다.** 아래 예상값은 실측 결과가 아니다.

## 변경 요약

| 항목 | 파일 | 변경 전 | 변경 후 |
|---|---|---|---|
| BGM 로드 방식 | `Assets/Sounds/BGM/`의 `.meta` 3개 | `loadType: 0` (Decompress On Load) | `loadType: 2` (Streaming) |
| 마우스 감도 | `Assets/Scripts/CamRotate.cs`, `Assets/Scripts/PlayerRotate.cs` | `* rotSpeed * Time.deltaTime` | `* rotSpeed * Time.timeScale / ReferenceFrameRate` |
| 이동 정지 지연 | `Assets/Scripts/PlayerMove.cs` | `Input.GetAxis` | `Input.GetAxisRaw` |

## 1. BGM Streaming

대상은 `BgMusicManager`가 참조하는 세 곡이다.

| 필드 | 파일 |
|---|---|
| `MainBg` | `Graveyard Blues  (Bonus Track from Piano Solo).wav` |
| `BookGameBg` | `RedMoon2 (mp3cut.net).mp3` |
| `AnagramBg` | `Tabletop Jazz Cafe.wav` |

- **원인:** 타이틀의 `BgMusicManager`가 세 곡을 동시에 참조하고, 각 곡이 압축 해제된 PCM으로 메모리에 올라간다.
- **근거:** 기존 Development WindowsPlayer 측정에서 타이틀 AudioClip 3개의 합계는 58,999,778 B(56.27 MiB)였다([measurements.txt](measurements.txt)). WAV 두 곡을 16-bit PCM으로 환산하면 약 43.7 MiB이며, 나머지는 MP3 한 곡의 해제 크기로 추정한다.
- **수정:** Load Type만 변경했다. 압축 포맷(Vorbis), Quality, 원본 음원, 재생 코드는 그대로다.
- **예상:** AudioClip 메모리 약 50 MiB 감소. 실제 감소량은 미측정이다.
- **비용:** 재생 중 디스크 읽기와 디코딩 CPU가 추가된다. 곡 전환 시 시작 지연이 생길 수 있어 청취 확인이 필요하다.
- 짧은 효과음은 즉시 재생이 중요하므로 변경하지 않았다.

## 2. 마우스 감도의 FPS 의존성

- **원인:** `Mouse X/Y`는 이미 프레임당 이동량인데 `Time.deltaTime`을 다시 곱했다. 같은 거리를 움직여도 FPS가 높을수록 회전량이 줄었다.
- **수정:** `Time.deltaTime` 대신 고정값 `1 / 165`을 사용한다. 기존 측정 환경인 165 Hz의 감도를 유지하기 위한 기준값이다. Inspector의 `rotSpeed: 200`은 바꾸지 않았다.
- `Time.timeScale`을 곱해, 일시정지(`timeScale = 0`) 중 시점이 회전하지 않는 기존 동작을 유지한다.

축 입력 합계 100에 대한 회전량 계산값:

| FPS | 변경 전 | 변경 후 |
|---:|---:|---:|
| 60 | 333.3° | 121.2° |
| 165 | 121.2° | 121.2° |
| 300 | 66.7° | 121.2° |

**주의:** 60 FPS 환경에서는 이전보다 감도가 약 64% 낮아진다. 필요하면 Player와 카메라의 `rotSpeed`를 같은 값으로 함께 조정한다.

## 3. 이동 정지 지연

- **원인:** 키보드 축 설정은 `gravity: 3`이라 키를 떼면 `GetAxis` 값이 1에서 0까지 약 0.33초 동안 줄어든다. 뒤이은 `dir.normalized`가 작은 값도 길이 1로 만들어, 그동안 최고 속도로 계속 이동했다.
- **수정:** 보간하지 않는 `GetAxisRaw`를 사용해 키를 떼면 다음 `Update`에서 수평 입력이 0이 되도록 했다.
- **예상:** 키를 뗀 뒤의 추가 이동이 걷기(3.5) 약 1.17 unit, 달리기(7) 약 2.33 unit에서 거의 0으로 줄어든다. 수평 시점에서 충돌이 없다고 본 계산값이다.
- `normalized`를 유지했으므로 누르는 즉시 최고 속도로 움직이는 기존 출발 동작과 대각선 속도는 같다. 점프와 발소리 코드는 변경하지 않았다.

## 검증 상태

확인:

- [x] 변경 diff와 대상 BGM GUID 3개가 `BgMusicManager` 참조와 일치함
- [x] `PlayerMove.cs`의 기존 문자 인코딩과 나머지 내용 유지

데스크톱에서 확인 필요(각 1회):

- [ ] Unity 2022.3.62f2 컴파일 및 Windows x64 빌드
- [ ] 타이틀·메인·Bookgame·Anagram의 BGM 재생, 반복, 전환, 일시정지/재개
- [ ] 타이틀 AudioClip Native Size: 기존과 같은 Development 조건으로 측정해 58,999,778 B와 비교
- [ ] VSync On(165 Hz)과 Off에서 같은 마우스 이동의 회전량 비교, 일시정지 중 회전 없음
- [ ] 걷기·달리기·대각선·점프 중 키를 뗐을 때의 정지 동작

## 이번에 수정하지 않은 항목

`TimerControl.isEnd`는 시간 초과 후 재시작해도 초기화되지 않는다. 종료 패널이 다시 표시될 가능성이 있는 별도 버그로, 이번 수정 범위에 포함하지 않았다.
