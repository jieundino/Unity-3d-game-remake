# Guilty Escape — Remake

**Unity 3D Game Remake & Performance Optimization**

2022년에 제작한 3D 퍼즐·추리 게임 Guilty Escape를 기반으로 진행하는 개인 리메이크 프로젝트입니다.

![Unity](https://img.shields.io/badge/Unity-000000?style=flat-square&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-512BD4?style=flat-square&logo=csharp&logoColor=white)
![Project](https://img.shields.io/badge/Project-Personal%20Remake-blue?style=flat-square)
![Status](https://img.shields.io/badge/Status-In%20Development-orange?style=flat-square)

---

## 01. Project Overview

Guilty Escape Remake는 2022년 팀 프로젝트로 개발한 Unity 기반 3D 1인칭 퍼즐·추리 게임을 재구현하는 개인 프로젝트입니다.

기존 프로젝트의 게임 콘셉트와 핵심 콘텐츠를 기반으로 코드 구조, 게임 시스템, 리소스 관리 및 렌더링 성능을 분석하고 개선하는 것을 목표로 합니다.

단순한 게임 콘텐츠 리메이크에 그치지 않고, 기존 프로젝트의 기술적 한계를 파악하고 개선 효과를 정량적으로 검증하는 데 중점을 둡니다.

| 구분 | 내용 |
|---|---|
| 프로젝트명 | Guilty Escape Remake |
| 원본 개발 시기 | 2022년 |
| 리메이크 시작 | 2026년 12월 |
| 개발 형태 | 개인 프로젝트 |
| 장르 | 3D Puzzle / Mystery / Escape Room |
| 개발 엔진 | Unity |
| 개발 언어 | C# |
| 개발 상태 | In Development |

## 02. Original Project

기존 Guilty Escape는 밀실 살인사건 현장을 배경으로 제한 시간 안에 단서를 수집하고 사건의 진실을 추리하는 게임입니다.

- 3D 1인칭 시점 기반 공간 탐색
- 10분 제한 시간 시스템
- 오브젝트 조사 및 단서 수집
- 체스, 책 피하기, 욕조 청소, 애너그램 미니게임
- 경찰 심문을 통한 엔딩 분기

**Original Repository:** [Guilty Escape — Legacy](https://github.com/jieundino/3D-Contents-Game-Moon_Final)

## 03. Remake Objectives

### Performance Optimization

- Unity Profiler 기반 CPU 및 GPU 병목 분석
- Memory Profiler 기반 메모리 사용량 분석
- Texture, Mesh 및 Audio 리소스 최적화
- Draw Call 및 렌더링 비용 개선
- GC Allocation 및 불필요한 메모리 할당 개선
- Scene 로딩 및 빌드 용량 개선

### Code Refactoring

- 기존 C# 스크립트 및 의존성 분석
- 게임 시스템별 책임 분리
- 코드 결합도 감소 및 유지보수성 개선
- 플레이어 조작 및 상호작용 시스템 개선
- 게임 진행 및 상태 관리 구조 개선
- 재사용 가능한 컴포넌트 설계

### Gameplay & UI/UX

- 기존 게임 플레이 흐름 개선
- 단서 수집 및 퍼즐 시스템 개선
- 플레이어 상호작용 피드백 개선
- UI 가독성 및 사용자 경험 개선

## 04. Legacy Analysis

기존 프로젝트의 소스코드, Scene, Prefab 및 에셋 구조를 분석하고 성능 측정을 통해 개선 대상을 선정합니다.

초기 분석 항목은 다음과 같습니다.

| 분석 영역 | 검증 대상 |
|---|---|
| CPU | Main Thread, Script Execution |
| GPU | GPU Frame Time, Rendering Cost |
| Memory | Texture, Mesh, Audio, Managed Memory |
| Rendering | Draw Calls, Batches, SetPass Calls |
| Garbage Collection | GC Allocation, GC Collection |
| Assets | 에셋 크기, 중복 리소스, Import Settings |
| Architecture | 스크립트 책임, 의존성 및 유지보수성 |

## 05. Performance Benchmark

동일한 테스트 환경에서 기존 버전과 리메이크 버전의 성능을 측정하고 비교합니다.

| Metric | Legacy | Remake | Improvement |
|---|---:|---:|---:|
| Average FPS | TBD | TBD | TBD |
| CPU Frame Time | TBD | TBD | TBD |
| GPU Frame Time | TBD | TBD | TBD |
| Total Used Memory | TBD | TBD | TBD |
| Texture Memory | TBD | TBD | TBD |
| Mesh Memory | TBD | TBD | TBD |
| GC Alloc / Frame | TBD | TBD | TBD |
| Draw Calls | TBD | TBD | TBD |
| SetPass Calls | TBD | TBD | TBD |
| Scene Loading Time | TBD | TBD | TBD |
| Build Size | TBD | TBD | TBD |

※ 성능 측정값은 동일한 하드웨어 및 테스트 조건에서 검증한 결과를 기반으로 업데이트할 예정입니다.

## 06. Development Roadmap

- [x] 기존 프로젝트 확보 및 원본 보존
- [x] Legacy GitHub Repository 구성
- [x] Remake Repository 구성
- [ ] 기존 게임 정상 실행 및 빌드 검증
- [ ] Legacy Baseline 성능 측정
- [ ] 프로젝트 및 코드 구조 분석
- [ ] 리소스 및 메모리 최적화
- [ ] 렌더링 성능 최적화
- [ ] 게임 시스템 리팩터링
- [ ] 게임 플레이 및 UI/UX 개선
- [ ] 통합 테스트 및 품질 검증
- [ ] 최적화 전후 성능 비교
- [ ] 기술 문서 및 포트폴리오 작성

## 07. Technical Documentation

프로젝트 분석 과정과 기술적 개선 사항은 별도의 기술 문서로 관리할 예정입니다.

- Legacy Project Analysis
- Performance Profiling Report
- Memory Optimization
- Rendering Optimization
- Code Architecture & Refactoring
- Performance Comparison
- Troubleshooting & Development Log

## 08. Development Principles

- 성능 측정을 기반으로 개선 대상 선정
- 개선 전후의 정량적 검증
- 변경 목적이 명확한 단위별 Git Commit
- 기존 기능에 대한 회귀 테스트
- 기술적 의사결정 및 문제 해결 과정 문서화

---

Guilty Escape Remake

Personal Game Client Programming Project · 2026

## Windows 최적화 기록 · 2026-12-20

Smartphone Native Size 107.00 → 27.00 MiB를 확인했습니다. 후속 TimerControl 최적화는 무입력 B 1회/C 3회 비교에서 Bookgame GC p50 50 → 0 B/frame을 관측했습니다. 약0~20초 할당 합계는 C 실행별 중앙값 기준 60.72% 감소했습니다. 모든 프레임의 무할당이나 FPS 개선을 뜻하지 않으며, Release 전체 기능 회귀와 휴대폰 상호작용은 수동 검증이 필요합니다.

- [최적화 결과·측정 조건·한계](docs/optimization/README.md)
