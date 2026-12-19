# Timer.wav 후속 실험 계획

이번 작업에서는 파일과 게임 동작을 변경하지 않았다.

- 현재 데스크톱 개인 프로젝트 경로는 Assets/Sounds/EffectSounds/Timer.wav다. 파일은 82,400,800 bytes, WAV data 79,488,000 bytes, PCM 24-bit stereo 48 kHz, 276초다. 원본 78.5 MB라는 값은 단위를 구분한다.
- AudioImporter의 기본 loadType은 DecompressOnLoad, compressionFormat은 Vorbis, preloadAudioData는 true다. Standalone override는 없다. 설정만으로 상주 메모리 사용을 단정하지 않는다.
- GUID 9db7068d2c6af0349b4b00531ae835b0에 대한 현재 Assets의 텍스트 씬·프리팹 참조를 찾지 못했다. TimerControl에는 AudioSource나 AudioClip 연결 코드가 없다.
- 별도 WindowsPlayer 감사에서 타이틀·메인·서재·책·복귀 시 로드된 AudioClip을 나열했다. Timer라는 AudioClip은 관측되지 않았다. 관측한 단계에서 Timer의 런타임 메모리는 로드된 항목 기준 0개다. 욕실·애너그램·엔딩 단계의 상주 여부는 미확인이다.
- 10초 구간별 RMS는 약 0.00070~0.00083이었다. 이 분석은 소리의 동일성·반복 주기·장기 효과 부재 또는 루프의 청각적 무결성을 입증하지 않는다. 전체 청취와 정확한 반복 주기, 10초 루프 연결 품질은 미확인이다.

후속 작업은 실제 사용처 확인 → 전체 청취·주기 분석 → 별도 짧은 클립 후보 생성 → 원음과 루프의 청취 비교 순서로 진행한다. 정확히 10초로 자르기 전에 반복 주기의 정수 배 구간과 zero crossing·필요한 crossfade를 검토한다. 원본 WAV는 보존한다.

사용이 확인되고 루프가 적합하면 기존 타이머의 재생 수명에 맞춰 AudioSource.loop, 시작·Time Over·GameClear·씬 이동·재시작·일시정지/재개 동작을 설계한다. 현재 연결을 찾지 못한 상태에서 새 초침 소리를 게임에 도입하지 않는다. 구현 후 별도 Release 3회, 오디오 메모리·CPU·용량과 루프 경계 클릭음·간격을 검증한다. 효과는 실측 후 기록한다.
