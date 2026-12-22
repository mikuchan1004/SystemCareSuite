<div align="center">

# 🛡️ SystemCareSuite

<p>
  <a href="https://github.com/mikuchan1004/SystemCareSuite/releases/latest">
    <img src="https://img.shields.io/github/v/release/mikuchan1004/SystemCareSuite?style=for-the-badge&logo=github&logoColor=white&label=Release&color=93C5FD" alt="GitHub Release" />
  </a>
  <a href="https://github.com/mikuchan1004/SystemCareSuite/releases">
    <img src="https://img.shields.io/github/downloads/mikuchan1004/SystemCareSuite/total?style=for-the-badge&logo=github&logoColor=white&label=Downloads&color=86EFAC" alt="GitHub Downloads" />
  </a>
  <a href="https://www.virustotal.com/gui/file/4e796e2fb6456c39f0ff189402661ed98d466ea15273c85d0e77f1b02c6359bc?nocache">
    <img src="https://img.shields.io/badge/VirusTotal-Safe%20%26%20Clean-22C55E?style=for-the-badge&logo=virustotal&logoColor=white" alt="VirusTotal Safe & Clean" />
  </a>
  <img src="https://img.shields.io/badge/Windows-10%2F11%20x64-0078D4?style=for-the-badge" alt="Windows 10/11 x64" />
  <br />
  <a href="https://dotnet.microsoft.com/download/dotnet/8.0">
    <img src="https://img.shields.io/badge/.NET-8.0%20WPF-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 8.0 WPF" />
  </a>
  <img src="https://img.shields.io/badge/C%23-12-239120?style=for-the-badge&logo=dotnet&logoColor=white" alt="C# 12" />
  <a href="https://opensource.org/licenses/MIT">
    <img src="https://img.shields.io/badge/License-MIT-4479A1?style=for-the-badge&logo=opensourceinitiative&logoColor=white" alt="License: MIT" />
  </a>
  <img src="https://img.shields.io/badge/Co--Created%20with-Google%20Gemini%20AI-8E75B2?style=for-the-badge&logo=google-gemini&logoColor=white" alt="Co-Created with Google Gemini AI" />
  <br />
  <img src="https://img.shields.io/badge/AI%20Partner-Antigravity%20%26%20Luna-C4B5FD?style=for-the-badge&logo=google-gemini&logoColor=1E1B4B" alt="AI Partner Antigravity & Luna" />
</p>

</div>

**SystemCareSuite**는 내 컴퓨터의 상태를 한눈에 확인하고, 느려진 메모리(RAM) 정리, 불필요한 임시·캐시 파일 청소, 오래된 설정 찌꺼기(레지스트리) 정리, Windows 업데이트 백업 공간(`WinSxS`) 관리까지 한 번에 해결해 주는 **올인원 PC 관리 프로그램**입니다.

---

### 🖼️ 스크린샷 (Screenshot)

<img width="1488" height="804" alt="image" src="https://github.com/user-attachments/assets/f457dced-69f6-48cd-a548-824b0430564c" />


### ✨ 주요 기능 (Key Features)

1. **📊 대시보드 & 원클릭 RAM 메모리 부스트**
   * **실시간 PC 상태 확인**: CPU 사용량, 메모리(RAM) 사용률과 남은 공간, 컴퓨터가 켜진 시간을 1초마다 실시간으로 보여줍니다.
   * **버튼 한 번으로 메모리 정리 & 자동 정리**: 사용하지 않고 남아 있는 메모리 공간을 클릭 한 번으로 깔끔하게 비워줍니다. 작업 중인 중요한 프로그램은 **제외 목록**에 넣어 보호할 수 있고, Windows가 정상 작동하는 데 꼭 필요한 핵심 프로그램은 자동으로 보호됩니다. **메모리 사용량이 88%를 넘으면 알아서 정리하는 자동 기능**도 지원합니다.
   * **드라이브 용량 확인 & 실행 중인 앱 관리**: 각 드라이브의 남은 용량을 한눈에 보고 클릭해서 바로 폴더를 열 수 있습니다. 메모리를 많이 쓰는 상위 6개 프로그램을 우클릭하면 **정리 제외 목록 추가 · 설치 폴더 열기 · 프로그램 종료**를 바로 실행할 수 있습니다.

2. **🧹 통합 시스템 & 개발 폴더 클리너**
   * **지우기 전에 직접 확인하고 선택 삭제**: 무조건 한 번에 지우지 않고, 정리할 파일 목록을 먼저 보여준 뒤 원하는 파일만 골라서 지울 수 있습니다. 작업 중에는 실시간 진행률이 표시되며, 한 항목에 파일이 2,500개를 넘을 경우 별도로 안내해 줍니다.
   * **안전 보호 옵션 & 설정 자동 기억**: 최근 24시간 안에 바뀐 파일은 실수로 지우지 않도록 보호하는 옵션을 제공하며, 자주 쓰는 폴더 위치와 선택한 정리 항목은 프로그램이 자동으로 기억합니다.
   * **정리할 수 있는 항목**:
     * **Windows 기본 임시 파일**: 사용자 임시 파일, 시스템 임시 파일, 실행 속도 보조 파일(프리패치), Windows 업데이트 다운로드 찌꺼기, 업데이트 공유 캐시, 오류 기록, 미리보기 썸네일, 휴지통 비우기
     * **웹 브라우저 · 앱 캐시**: Chrome / Edge 인터넷 임시 파일, Discord 임시 파일, **Steam 임시 파일** *(게임 본체, 세이브 파일, 로그인 정보, 라이브러리 이미지는 안전하게 보호)*
     * **개발자용 임시 파일**: 프로젝트 빌드 결과 폴더(`bin`, `obj`, `.vs`), 코드 에디터(VS Code, Visual Studio, JetBrains) 임시 파일과 기록, 패키지 다운로드 캐시(NuGet, npm, pip, uv, pnpm, yarn)

3. **🗂️ 레지스트리 스캐너 & 시작프로그램 관리**
   * **남아 있는 설정 찌꺼기 정리**: 이미 지운 프로그램의 흔적, 빈 설정 폴더, 불필요한 기록, 깨진 파일 연결 정보 등 PC 설정 정보(레지스트리)에 남은 찌꺼기를 찾아 깔끔하게 정리합니다.
   * **자동 백업으로 안심 복구**: 삭제하기 직전에 복구용 파일(`.reg`)을 `Backups` 폴더에 자동으로 저장합니다. 혹시 되돌리고 싶을 때는 그 파일을 더블 클릭하기만 하면 원래대로 복구할 수 있습니다.
   * **시작프로그램 간편 켜기/끄기**: 컴퓨터를 켤 때 자동으로 실행되는 프로그램들을 한곳에 모아 보여줍니다. 완전히 삭제하지 않고도 **켜기 ↔ 끄기**를 자유롭게 바꿀 수 있습니다.

4. **📦 WinSxS 저장소 관리 & Windows 시스템 복구**
   * **업데이트 백업 공간 분석 및 정리**: Windows 업데이트가 쌓아두는 시스템 백업 공간(`WinSxS`)이 얼마나 용량을 차지하고 있고, 얼마나 줄일 수 있는지 쉽게 분석해 줍니다. 최근 분석 결과는 자동으로 저장되며, 한국어·영문 Windows 모두에서 사용할 수 있습니다.
   * **일반 정리 / 심층 정리 & 시스템 자가 복구**: 가벼운 일반 정리와 용량을 더 많이 확보하는 심층 정리를 선택할 수 있으며, Windows가 스스로 오류를 찾아 고치는 공식 복구 도구(**`SFC /scannow`** 시스템 파일 검사, **`DISM /RestoreHealth`** 시스템 복구)도 실시간 진행률과 함께 간편하게 실행할 수 있습니다.

---

### 🛠️ 기술 스택 (Tech Stack)

프로그램이 어떤 기술로 만들어졌는지 궁금한 분들을 위한 참고 정보입니다.

* **실행 기반 (Framework)**: .NET 8.0 (`net8.0-windows`)
* **화면 구성 (UI)**: WPF (Windows Presentation Foundation)
* **개발 언어 (Language)**: C# 12

---

### ⚙️ 설치 및 실행 방법

1. [Releases](https://github.com/mikuchan1004/SystemCareSuite/releases) 페이지에서 최신 `SystemCareSuite.exe` 파일을 내려받습니다.
2. 별도의 프로그램 설치나 압축 해제 없이 **파일 하나만 열면 바로 실행**할 수 있습니다. (Windows 10/11 64비트 지원)
3. 모든 정리 및 복구 기능을 100% 사용하려면, 파일을 **마우스 오른쪽 버튼으로 클릭 → "관리자 권한으로 실행"**을 선택해 주세요.

> 💡 **백신 오탐(False Positive) 안내:**  
> 본 프로그램은 별도 전자서명이 없는 개인 오픈소스 **무설치 단일 실행 파일**로 제작되어 있으며, 임시 파일·레지스트리·메모리 정리처럼 Windows 시스템 영역을 다루기 때문에 일부 백신(VirusTotal 내 소수 백신)이나 Windows SmartScreen에서 오탐 경고가 뜰 수 있습니다. 모든 소스 코드가 GitHub에 투명하게 공개되어 있으며, **Microsoft Defender 등 주요 백신 검사에서 안전하게 통과**했으니 안심하고 사용하셔도 됩니다. (SmartScreen 창이 뜨면 `추가 정보` → `실행`을 눌러주세요.)

---

### 👤 개발자 (Author)

* **GitHub**: [@mikuchan1004](https://github.com/mikuchan1004)

---

### 📄 라이선스 (License)

본 프로젝트는 MIT 라이선스에 따라 자유롭게 이용할 수 있습니다.
