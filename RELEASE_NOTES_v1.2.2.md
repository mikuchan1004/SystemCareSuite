# SystemCareSuite v1.2.2 릴리즈 노트

**릴리즈 날짜:** 2026년 12월 22일  
**배포 형태:** .NET 8.0 Single-file Executable (무설치 포터블)

---

## 🚀 새로운 기능 및 주요 개선 사항

### 1. 통합 클리너 정리 대상 대폭 확장
* **에디터 / IDE 자체 캐시(`ide_cache`) 추가:**
  * **VS Code:** `%APPDATA%\Code` 내 `Cache`, `CachedData`, `CachedExtensionVSIXs`, `Code Cache`, `GPUCache`, `logs`
  * **Visual Studio:** `%LOCALAPPDATA%\Microsoft\VisualStudio\*` 내 `ComponentModelCache`, `ImageLibrary`
  * **JetBrains IDE:** `%LOCALAPPDATA%\JetBrains\*` 내 `caches`, `log` *(설정 폴더인 `%APPDATA%\JetBrains`는 안전하게 보호)*
  * 실행 중인 에디터 충돌 방지를 위해 **최근 24시간 파일 보호** 옵션이 적용됩니다.
* **패키지 관리자 캐시(`pkg_cache`) 확장:**
  * 기존 `NuGet(v3-cache, plugins-cache)` 및 `npm-cache`에 더해 **Python `pip`**, **Python `uv`**, **`pnpm` (`pnpm-cache`, `pnpm\cache`)**, **`yarn` (`Yarn\Cache`)** 캐시를 추가 지원합니다.
  * 하드링크 패키지 저장소인 `pnpm-store`는 프로젝트 손상 방지를 위해 정리 대상에서 제외했습니다.
* **Steam 캐시(`steam_cache`) 추가:**
  * 레지스트리(`HKCU\Software\Valve\Steam`, `HKLM\SOFTWARE\WOW6432Node\Valve\Steam` 등) 및 기본 경로(`Program Files (x86)\Steam`)를 통해 Steam 설치 경로를 자동 탐지합니다.
  * `%LOCALAPPDATA%\Steam\htmlcache` 및 `<Steam>\appcache\httpcache`, `logs`, `dumps`만 안전하게 정리하며, 게임 본체·세이브·로그인 정보·라이브러리 아트워크(`librarycache`)는 보호됩니다.
  * **최근 24시간 파일 보호** 옵션이 적용됩니다.

### 2. 클리너 UI 및 안전 보호 강화
* **분류 필터 & 배지 연동:** 파일 목록의 분류 필터 콤보박스와 컬러 배지에 **`스팀 캐시`** 및 **`IDE 캐시`** 항목을 추가했습니다.
* **빈 폴더 정리 시 루트 보호 보강:** 신규 추가된 IDE·패키지·Steam 캐시 및 상위 베이스 폴더를 보호 목록(`BuildProtectedRootSet`)에 등록해, 빈 폴더 정리 시 루트 디렉터리가 삭제되지 않도록 보호합니다.

---

## 📦 배포 파일 안내
* **SystemCareSuite.exe** (단일 실행 파일, win-x64, Self-Contained)
  * 별도의 .NET 런타임 설치 없이 Windows 10/11 64비트 환경에서 즉시 실행 가능한 무설치 포터블 버전입니다.
  * 관리자 권한으로 실행 시 모든 시스템 캐시 정리, WinSxS 최적화 및 메모리 부스트 기능이 100% 정상 작동합니다.
