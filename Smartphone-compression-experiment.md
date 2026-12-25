# Smartphone 압축 실험 01

2026-12-20, Unity 2022.3.62f2, Windows x64, D3D11, 2048×2048·밉맵 유지.

## 적용

개인 프로젝트 Assets/Prefabs/Smartphone의 본체 텍스처 5개 .meta에서 Standalone override와 format만 변경했다. ao/d/mask/s는 BC7(25), normal은 BC5(27)이다. specular의 RGB와 smoothness alpha를 BC7로 보존했다. normal의 import type NormalMap과 선형 설정을 유지했다. screen은 기존 DXT1이다. 원본 저장소와 원본 프로젝트는 보존했다.

## 실측 (압축 단독 초기 빌드)

| 항목 | 이전 WindowsPlayer | 이번 WindowsPlayer | 감소 |
| --- | ---: | ---: | ---: |
| Smartphone 6개 Native Size | 112,200,680 B (107.00 MiB) | 28,314,740 B (27.00 MiB) | 83,885,940 B (80.00 MiB), 74.76% |
| 본체 맵 1개 Native Size | 22,370,126 B | 5,592,938 B | 16,777,188 B |
| screen Native Size | 350,050 B | 350,050 B | 0 |
| 메인 Texture2D 전체 | 753,652,649 B | 669,766,709 B | 83,885,940 B |
| Release 배포 파일 크기 | 1,067,052,864 B | 994,357,751 B | 72,695,113 B |

Native Size는 별도 Development WindowsPlayer의 Profiler.GetRuntimeMemorySizeLong 합계다. 실제 BC7/BC5 로드, 2048², 12 mip, screen DXT1을 확인했다. Build Size는 BurstDebugInformation_DoNotShip을 제외한 파일 합계다. 빌드 사본의 진단 코드는 -ge-probe를 준 Development 실행에서만 동작한다. Release 정상 플레이에서 진단 오브젝트를 생성하지 않는다.

## 품질 및 기능

같은 카메라 조건의 비압축/압축 근접 렌더 3장을 생성했다. 휴대폰 외형·표면·반사·화면의 뚜렷한 시각 회귀는 관측하지 못했다. view-2의 x235,y440,w590,h160 영역에서 RGB 평균 절대차 0.076/255, 최대차 27, 차이가 8보다 큰 채널은 0.0357%였다. 전체 플레이의 단서 판독과 상호작용, GameClear 회귀는 미확인이다. 기존 안내 화면 텍스트 잘림과 UV 겹침 경고는 압축 전 기준선에도 있던 항목이다.

책 왕복 5회는 제어된 Development 진단 경로로 실행됐다. 기존 기준선의 사용자 Release 책·화장실 확인은 각각 1회라는 제한을 유지한다.

## 진행 중인 검증

사용자 최종 지시에 따라 변경 후 검증은 항목별 1회로 축소했다. 최종 Release는 빌드와 타이틀 1회 계측을 완료했으나 Windows 자동 조작 연결 실패로 메인 진입·상호작용·GameClear는 수동 검증이 필요하다. P01은 다른 창 전환이 있어 비교에서 제외했다. 메인 Private Bytes, Working Set 또는 FPS 개선을 주장하지 않는다. 1024 실험은 진행하지 않았다. 최종 빌드 크기와 책 GC를 포함한 최신 결과는 [포트폴리오 기록](docs/optimization/README.md)을 기준으로 한다.

## 로그

MEASUREMENT_ROOT/PhoneExperiment/Logs의 Release.log, Development.log, Player-diagnostic.log, ReferenceVisual-build.log, ReferenceVisual/Player.log에 빌드 및 런타임 결과가 있다. phone-view-*.png와 ReferenceVisual/phone-view-*.png가 시각 비교 자료다. 기존 MEASUREMENT_ROOT/Release 및 기준선 CSV는 보존했다.

최종 타이머 변경을 포함한 Release 배포 크기는 994,366,402 B이며, 이 문서의 압축 단독 초기 빌드 994,357,751 B와 구분한다. 최신 결과는 [공개 최적화 기록](docs/optimization/README.md)을 참고한다.

## 다음 대상

Timer.wav 후속 조사 결과는 Timer-audio-followup.md에 있다. 이번 압축 실험과 분리해 판단한다.
