# Better RimTalk Chat Interface

[English](README.md) · **한국어**

정착민들의 [RimTalk](https://steamcommunity.com/sharedfiles/filedetails/?id=3551203752) 대화를 메신저 채팅창과 비주얼 노벨 대화창으로 보여
주고, 직접 말을 걸 수 있게 해 주는 [RimWorld](https://rimworldgame.com/) 모드입니다. 작은 데스크톱 앱을 쓰면 게임 밖에서도 같은 채팅을
보고 알림을 받을 수 있습니다.

[Steam 창작마당](https://steamcommunity.com/sharedfiles/filedetails/?id=3844104692) · RimWorld 1.6, 1.7 · English, 한국어, 日本語, 繁體中文, 简体中文

![게임 속 모습](BetterRimTalkChat/About/Preview.png)

## 기능

| 채팅창 | 닫혀 있을 때의 팝업 알림 |
|---|---|
| ![채팅창](docs/images/ko/chat-window.png) | ![팝업 알림](docs/images/ko/pop-ups.png) |

![비주얼 노벨 대화창](docs/images/visual-novel-box.jpg)

- **채팅창**: 말풍선, 초상화, 이름, 게임 속 시간이 표시되고 대화 기록은 세이브에 저장됩니다. 정착민별로 보거나 검색하고, 대사를 복사하고,
  초상화를 클릭해 그 정착민에게 이동할 수 있습니다.
- **정착민에게 말 걸기**: 아래 입력창에서 보냅니다. *대화*는 상대가 나에게 대답하고, *말 시키기*는 상대가 그 말을 소리 내어 합니다.
- **비주얼 노벨 대화창**: 새 대사가 화면 아래에 한 글자씩 나타나고, 캐릭터 일러스트가 앞에 섭니다.
- **게임 메시지**: 습격, 퀘스트, 출산 같은 편지와 왼쪽 위의 짧은 알림도 같은 채팅에 나옵니다.
- **경보와 경고**: 화면 오른쪽 가장자리의 목록("침대 부족", "식량 부족" 등)이 채팅 맨 위에도 심각한 순서로 나옵니다. 클릭하면 그 위치로
  이동하고, 숫자를 클릭하면 목록이 접힙니다. 새 경보는 채팅에 한 줄로도 남습니다.
- **팝업 알림**: 채팅창이 닫혀 있으면 습격 같은 위험, 긴급 경고, 편지, 나에게 온 대답이 채팅 버튼 옆에 뜹니다. 종류별로 켜고 끌 수 있습니다.
- **초상화**: 정착민 자신의 초상화나 원하는 PNG/JPG를 씁니다.
  [Rim AI Expressive Portraits](https://steamcommunity.com/sharedfiles/filedetails/?id=3807141622), Rim AiVinci, Bottom Left Portrait와 함께 쓸 수 있습니다.
- **말풍선 모양**: 1.7에서는 [BubbleShapes](https://steamcommunity.com/sharedfiles/filedetails/?id=3840158324)의 말풍선 모양을 채팅 대화에 쓸 수
  있습니다(BubbleShapes 설정의 호환성 탭).
- **Colony Messenger**: 선택해서 쓰는 데스크톱 앱입니다. 직접 만든 프로그램을 위한 작은 [HTTP API](ColonyMessenger/API.md)(영어 문서)도 있습니다.

## 설치

[Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)와
[RimTalk](https://steamcommunity.com/sharedfiles/filedetails/?id=3551203752)가 필요합니다. 대화는 RimTalk가 만들기 때문에 RimTalk의 AI를 먼저
설정해야 합니다. 로컬 모델이나 클라우드 서비스를 쓸 수 있고, 클라우드 서비스는 비용이 들 수 있습니다.

- **Steam**: [창작마당 페이지](https://steamcommunity.com/sharedfiles/filedetails/?id=3844104692)에서 구독합니다.
- **여기에서**: *Code > Download ZIP*으로 받아 그 안의 `BetterRimTalkChat` 폴더를 RimWorld의 `Mods` 폴더에 넣습니다.

Harmony와 RimTalk 다음에 불러오세요. 진행 중인 세이브에 추가해도 됩니다.

## 사용법

1. **채팅 열기**: 맵 위의 둥근 버튼(드래그해서 옮길 수 있음)이나 하단 바의 채팅 버튼을 누릅니다.
2. **말 걸기**: 왼쪽 아래에서 정착민을 고르고, 입력하고, Enter를 누릅니다. RimTalk는 게임이 진행 중일 때만 대답하므로 메시지를 보내면
   일시정지가 풀립니다. 설정에서 끌 수 있습니다.
3. **볼 내용 고르기**: *전체*, *대화*, *게임* 탭을 누릅니다. *인물*에서는 정착민 한 명만 볼 수 있습니다.
4. **일시정지와 재개**: 위쪽 버튼을 누릅니다. 게임이 진행 중이면 정착지 이름 옆의 점이 초록색입니다.
5. **팝업 알림**: 클릭하면 채팅이 열리고, 우클릭하면 사라집니다.
6. **초상화 지정**: 위쪽의 초상화 아이콘을 누르거나 초상화를 우클릭합니다. *초상화 폴더 열기*를 누르면 그림을 넣을 폴더가 열립니다. 세로로 긴
   그림은 비주얼 노벨 대화창 앞에 섭니다.

## 옵션

모든 기능을 켜고 끌 수 있습니다. 채팅창 위쪽의 톱니바퀴를 누르면 빠른 설정이 열리고, 그 아래의 *모든 설정...*을 누르면 전체 설정이
열립니다. 전체 설정은 *설정 > 모드 설정 > Better RimTalk Chat*에도 있습니다.

| 톱니바퀴: 빠른 설정 | 모든 설정 |
|---|---|
| <img src="docs/images/ko/options.png" alt="빠른 설정" width="330"> | <img src="docs/images/ko/settings.png" alt="전체 설정" width="520"> |

- **채팅에 표시**: 경보와 경고, 편지, 짧은 알림. 바로 적용되며, 다시 켜면 그동안의 내용도 함께 나옵니다.
- **게임 원래 표시 숨기기** (처음에는 꺼져 있음): 채팅에서 읽으므로 게임의 편지, 경보, 짧은 알림을 화면에 그리지 않습니다. 소리와 자동
  일시정지는 그대로입니다. 합류 요청처럼 대답이 필요한 편지는 대답할 때까지 채팅 맨 위에 표시됩니다. 클릭에 대한 안내("여기에 지을 수
  없음")는 게임에 계속 나옵니다. 채팅에서 끈 종류는 게임에서도 숨기지 않습니다.
- **채팅창이 닫혀 있을 때 알림 표시**: 팝업 알림을 전체 또는 종류별로 켜고 끕니다. 대화는 비주얼 노벨 대화창에 이미 나오므로 그 대화창을
  껐을 때만 팝업으로 뜹니다.
- **그 밖의 기능**: 비주얼 노벨 대화창, 떠 있는 채팅 버튼, 메시지 입력창, 데스크톱 앱 연결.
- **모든 설정**에는 글자 크기, 불투명도, 기록 길이, 말풍선 색, 초상화, 비주얼 노벨 대화창 세부 설정, 데스크톱 앱 설정이 있습니다.

## 데스크톱 앱: Colony Messenger

<img src="docs/images/ko/colony-messenger.png" alt="Colony Messenger" width="360">
<img src="docs/images/ko/colony-messenger-options.png" alt="앱의 옵션" width="300">

**Windows 10, 11**용 작은 프로그램입니다. 게임 속 채팅을 별도의 창에 그대로 보여 줍니다. 대화, 게임 메시지, 경보, 탭, 검색이 모두 같습니다. 습격,
경고, 편지, 나에게 온 대답을 Windows 알림으로 알려 주고, 게임을 일시정지할 수 있습니다. 경보나 게임 메시지를 클릭하면 게임에서 그 위치를 보여
줍니다.

1. RimWorld에서 *모드 설정 > Better RimTalk Chat > 데스크톱 앱*을 열고 **이 PC의 프로그램 연결 허용**을 켭니다.
2. **RimWorld 창이 앞에 없어도 계속 실행**도 켭니다. 꺼져 있으면 다른 창을 쓰는 동안 게임이 멈춥니다.
3. `ColonyMessenger.exe`를 실행하면 게임을 알아서 찾습니다. 이 저장소의
   [Releases](https://github.com/whoareyou0x3F/rimworldmod-BRTC/releases)에서 받거나 [직접 빌드](#저장소-구성)하세요.

톱니바퀴에서 창에 표시할 것과 알림(전체 또는 종류별)을 켜고 끌 수 있습니다. 창을 닫아도 트레이에서 계속 실행되며, 종료하려면 아이콘을
우클릭하세요.

**안전한가요?** 직접 켜기 전에는 연결이 열리지 않고, 내 컴퓨터에서만 접속할 수 있으며, 모든 요청에는 켤 때마다 바뀌는 무작위 키가 필요합니다. 다만
내 계정으로 실행되는 프로그램은 다른 파일과 마찬가지로 그 키를 읽을 수 있습니다. `app.json`을 다른 사람에게 주지 마세요. 자세한 내용:
[API.md](ColonyMessenger/API.md).

## Linux와 Mac

| | Windows | Linux | Mac |
|---|---|---|---|
| 모드 | 1.6과 1.7에서 테스트함¹ | 작동할 것으로 보이나 테스트하지 않음 | 작동할 것으로 보이나 테스트하지 않음 |
| 프로그램 연결 | 1.7에서 테스트함 | 작동할 것으로 보이나 테스트하지 않음 | 작동할 것으로 보이나 테스트하지 않음 |
| Colony Messenger | 지원 | 지원 안 함 | 지원 안 함 |

¹ 0.5.0 버전은 1.7에서 테스트했습니다. 1.6용은 빌드만 했고, 1.6에서는 이전 버전을 테스트했습니다.

모드에는 Windows 전용 부분이 없습니다. Colony Messenger는 Windows 프로그램이지만 [HTTP API](ColonyMessenger/API.md)는 일반 HTTP와 JSON이라 다른
시스템용 앱도 쓸 수 있습니다. Linux나 Mac에서 써 보셨다면 이슈로 결과를 알려 주세요.

## 저장소 구성

| 폴더 | 내용 |
|---|---|
| [`BetterRimTalkChat`](BetterRimTalkChat) | 배포용 모드 0.5.0. RimWorld가 불러오는 그대로입니다 |
| [`ColonyMessenger`](ColonyMessenger) | 데스크톱 앱의 전체 소스 코드 (C#, Windows Forms, 다른 라이브러리 없음) |
| [`ColonyMessenger/API.md`](ColonyMessenger/API.md) | 직접 만든 프로그램을 게임에 연결하는 방법 (영어) |

데스크톱 앱을 빌드하려면 Windows와 [.NET SDK 10](https://dotnet.microsoft.com/download)이 필요합니다.

```
dotnet build -c Release ColonyMessenger
```

`ColonyMessenger.exe`는 `ColonyMessenger/bin/Release/net472`에 만들어집니다.

## 라이선스

[MIT](LICENSE): 저작권 표시를 남기면 자유롭게 쓰고, 고치고, 공유할 수 있습니다. 미리 보기 그림의 RimTalk 로고와 스크린샷에 나오는 RimWorld 및 다른
모드의 그림은 각 제작자의 것이며 이 라이선스에 포함되지 않습니다.

## 만든 사람들

- 대화는 juicy의 [RimTalk](https://steamcommunity.com/sharedfiles/filedetails/?id=3551203752)가 만듭니다. 이 모드는 독립적으로 만든 추가 모드입니다.
- [Harmony](https://github.com/pardeike/HarmonyRimWorld): Andreas Pardeike
- 코딩: Claude. 번역: ChatGPT.

RimWorld는 Ludeon Studios의 상표입니다. 이 모드는 Ludeon Studios가 만들거나 보증하지 않습니다.
