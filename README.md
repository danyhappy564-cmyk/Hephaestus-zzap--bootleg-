<p align="center">
  <a href="README.md"><img alt="한국어 (현재 문서)" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%98%84%EC%9E%AC%20%EB%AC%B8%EC%84%9C-1f6feb?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English" src="https://img.shields.io/badge/English-Read%20in%20English-6e7681?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** alexkarpen (Alexandros)
- **Original Repository:** Hephaestus
- **Original Link:** [https://github.com/alexkarpen/Hephaestus](https://github.com/alexkarpen/Hephaestus)
- **License:** MIT (원본 `package.json` 표기)

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## 변경 이력

전체 변경 이력 6개는 [`changelog/`](changelog/) 폴더에 10개씩 나눠 있습니다 (번호가 클수록 최신, 최신 파일: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). 릴리즈별 요약은 [Releases](../../releases).

# Hephaestus

내가 저장해 둔 **무기 프리셋을 완성된 총으로 파는 상인** "헤파이스토스"를 더하는 모드입니다. 값은 부품 시세를 모두 합친 뒤 할인한 금액이며, 기본은 90% 할인에 유로입니다.

**현재 기준 SPT 5.0**

SPT 4.1을 쓰시면 [이전 판(v1.2.0)](https://github.com/danyhappy564-cmyk/Hephaestus-zzap--bootleg-/releases/tag/v1.2.0)을 받으십시오. 소스는 [`4.1` 브랜치](https://github.com/danyhappy564-cmyk/Hephaestus-zzap--bootleg-/tree/refs/heads/4.1)에 있습니다.

원작: [alexkarpen/Hephaestus](https://github.com/alexkarpen/Hephaestus) (MIT). F12 설정 화면은 이 포크에서 넣은 것입니다.

## 쓰는 법

1. 무기 프리셋 화면에서 총을 조립해 저장합니다.
2. 상인 **헤파이스토스**를 열면 저장한 프리셋이 상품으로 나옵니다. 우호도 1단계부터 살 수 있고 재고는 2000개입니다.

방금 저장한 프리셋이 안 보이면 상인 화면을 나갔다가 다시 들어갑니다. 장비 프리셋과 탄창 프리셋은 팔지 않습니다.

## 설정

F12 화면에서 바꾸면 잠시 뒤 서버의 `config.json`에 저장되고, 상인 화면을 다시 열 때 새 값이 나옵니다. 여러 명이 한 서버를 쓰면 모두에게 적용됩니다.

| F12 항목 | `config.json` | 기본 | 뜻 |
|---|---|---|---|
| 할인율 (%) | `discount` | 90 | 0은 시세 그대로, 100은 거의 공짜 |
| 가격 화폐 | `currency` | 유로 | 유로 / 루블 / 달러. 파일에는 아이템 번호로 적음 |
| 대체 가격 | `cost` | 123 | 시세를 하나도 못 구했을 때 쓰는 값 |
| 서버 디버그 로그 | `debugLogging` | 꺼짐 | 상품을 만들 때마다 서버 창에 한 줄 |
| 언어 | (F12에만) | 자동 | F12 화면의 글. 자동은 게임 언어를 따름 |
| 서버 연결 상태 | (F12에만) | | 마지막 저장 결과. 읽기만 됨 |

파일로 바꿀 때 `HELP_`로 시작하는 줄은 설명이라 그대로 둡니다.

## 설치

`Hephaestus-2.0.0.zip`을 SPT 폴더에 풉니다.

| 부분 | 위치 |
|---|---|
| 서버 (꼭 필요) | `SPT_Runtime/user/mods/Hephaestus/` |
| F12 화면 (골라서) | `BepInEx/plugins/HephaestusClient.dll` |

저장소의 `user/` 폴더는 원작 코드를 남겨 둔 것이니 설치하지 않습니다.

## 빌드

```
dotnet build Hephaestus/Hephaestus.csproj -c Release
dotnet run --project tests/Hephaestus.Tests -c Release -- Hephaestus
```

첫 줄은 F12 화면까지 함께 빌드해 `release/Hephaestus-<버전>.zip`을 만들고, 둘째 줄은 자체 시험을 돌립니다. 게임 설치 없이 빌드됩니다.

## 라이선스

MIT. 원작 권리는 alexkarpen에게 있습니다.
