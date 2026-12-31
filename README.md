# Better RimTalk Chat Interface

**English** · [한국어](README.ko.md)

A [RimWorld](https://rimworldgame.com/) mod that shows your colonists' [RimTalk](https://steamcommunity.com/sharedfiles/filedetails/?id=3551203752)
conversations as a messenger chat and as a visual novel dialogue box, and lets you talk to them. A small desktop app can
show the same chat outside the game, with notifications.

[Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3844104692) · RimWorld 1.6 and 1.7 · English, 한국어, 日本語, 繁體中文, 简体中文

![The mod in the game](BetterRimTalkChat/About/Preview.png)

## What it does

| Chat window | Pop-ups while it is closed |
|---|---|
| ![Chat window](docs/images/en/chat-window.png) | ![Pop-ups](docs/images/en/pop-ups.png) |

![Visual novel box](docs/images/visual-novel-box.jpg)

- **Chat window** with speech bubbles, portraits, names and the in-game hour. The history is saved with your game. Filter
  by colonist, search, copy a line, or click a portrait to go to that colonist.
- **Talk to your colonists** from the box at the bottom. *Talk*: they answer you. *Make say*: they say your text out loud.
- **Visual novel box** at the bottom of the screen for new lines, with typed-out text and standing character art.
- **Game messages in the same chat**: raids, quests, births and other letters, and the short notices at the top left.
- **Alerts and warnings**: the game's list at the right edge ("need beds", "low food") also stands at the top of the chat,
  the most serious first. Click one to go there, click the number to fold the list. Each new alert gets a line too.
- **Pop-ups** beside the chat button while the chat is closed: raids and other danger, urgent warnings, letters, answers to
  you. You choose which kinds.
- **Portraits**: the colonist's own, or any PNG/JPG you choose. Works with
  [Rim AI Expressive Portraits](https://steamcommunity.com/sharedfiles/filedetails/?id=3807141622), Rim AiVinci and Bottom Left Portrait.
- **Bubble shapes**: on 1.7, [BubbleShapes](https://steamcommunity.com/sharedfiles/filedetails/?id=3840158324) can draw the chat's
  talk in its own shapes (its settings, Compatibility tab).
- **Colony Messenger**, an optional desktop app, and a small [HTTP API](ColonyMessenger/API.md) for your own programs.

## Install

You need [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077) and
[RimTalk](https://steamcommunity.com/sharedfiles/filedetails/?id=3551203752). RimTalk writes the conversations, so its AI
has to be set up first (a local model or a cloud service; a cloud service can cost money).

- **Steam**: subscribe on the [Workshop page](https://steamcommunity.com/sharedfiles/filedetails/?id=3844104692).
- **From here**: *Code > Download ZIP*, and put the `BetterRimTalkChat` folder from it into RimWorld's `Mods` folder.

Load it after Harmony and RimTalk. You can add it to a save you are already playing.

## Use it

1. **Open the chat** with the round button over the map (drag it anywhere) or the chat button on the bottom bar.
2. **Talk**: pick a colonist at the bottom left, type, press Enter. RimTalk only answers while the game runs, so sending
   resumes a paused game. You can turn that off.
3. **Choose what you see** with the tabs: *All*, *Talk* or *Game*. *Person* shows one colonist only.
4. **Pause or resume** the game with the button at the top. The dot beside the colony's name is green while the game runs.
5. **Pop-ups**: click one to open the chat, right-click to dismiss it.
6. **Set portraits** with the portrait icon at the top, or right-click a portrait. *Open portraits folder* shows where your
   pictures go. Tall pictures stand in front of the visual novel box.

## Options

Everything can be turned on and off. The gear at the top of the chat opens the quick switches, and *All settings...* below
them opens the full page (also in *Options > Mod settings > Better RimTalk Chat*).

| The gear: quick switches | All settings |
|---|---|
| <img src="docs/images/en/options.png" alt="Quick switches" width="330"> | <img src="docs/images/en/settings.png" alt="The settings page" width="520"> |

- **Show in the chat**: alerts and warnings, letters, short notices. A switch works at once, and what you turn on again comes
  back with everything from the meantime.
- **Hide the game's own display** (off at first): the game no longer draws its letters, alerts or short notices, because you
  read them in the chat. Sounds and automatic pausing stay. Letters that need an answer, such as somebody who wants to join,
  stand at the top of the chat until you answer them. Answers to your own clicks ("can't build here") still appear in the
  game. A kind you turned off in the chat is never hidden in the game.
- **Pop-ups while the chat is closed**: all of them, or each kind. Conversations only pop up while the visual novel box is
  off, because that box already shows them.
- **Other features**: the visual novel box, the floating chat button, the message bar and the desktop app connection.
- **All settings** has the rest: text size, opacity, history length, bubble colors, portraits, the visual novel box in
  detail and the desktop app.

## Desktop app: Colony Messenger

<img src="docs/images/en/colony-messenger.png" alt="Colony Messenger" width="360">
<img src="docs/images/en/colony-messenger-options.png" alt="The app's options" width="300">

One small program for **Windows 10 and 11**: the in-game chat in a window of its own, with the same conversations, game
messages, alerts, tabs and search. It sends Windows notifications (raids, warnings, letters, answers to you) and can pause
the game. A click on an alert or a game message shows the place in the game.

1. In RimWorld, open *Mod settings > Better RimTalk Chat > Desktop app* and tick **Let programs on this PC connect**.
2. Tick **Keep RimWorld running when it isn't in front**, or the game stops while you use other windows.
3. Start `ColonyMessenger.exe`. It finds the game by itself. Get it from this repository's
   [Releases](https://github.com/whoareyou0x3F/rimworldmod-BRTC/releases), or [build it](#whats-in-this-repository).

The gear has the app's own switches: what the window shows, and the notifications (all of them, or each kind). Closing the
window keeps the app in the tray; right-click the icon to exit.

**Is it safe?** The connection is off until you turn it on, only your own computer can reach it, and every request needs
a random key that changes each time it starts. Programs running under your account can read that key, as they can read
your other files. Don't share `app.json`. Details: [API.md](ColonyMessenger/API.md).

## Linux and Mac

| | Windows | Linux | Mac |
|---|---|---|---|
| The mod | Tested on 1.6 and 1.7¹ | Should work, not tested | Should work, not tested |
| Connection for programs | Tested on 1.7 | Should work, not tested | Should work, not tested |
| Colony Messenger | Yes | No | No |

¹ Version 0.5.0 was tested on 1.7; for 1.6 it is compiled, and earlier versions were tested there.

The mod has no Windows-only parts. Colony Messenger is a Windows program, but the [HTTP API](ColonyMessenger/API.md) is plain HTTP
and JSON, so an app for another system can use it. If you play on Linux or Mac, please open an issue and say how it went.

## What's in this repository

| Folder | What is in it |
|---|---|
| [`BetterRimTalkChat`](BetterRimTalkChat) | The released mod, version 0.5.0, the way RimWorld loads it |
| [`ColonyMessenger`](ColonyMessenger) | The desktop app's complete source code (C#, Windows Forms, no other libraries) |
| [`ColonyMessenger/API.md`](ColonyMessenger/API.md) | How your own program can talk to the game |

To build the desktop app you need Windows and the [.NET SDK 10](https://dotnet.microsoft.com/download):

```
dotnet build -c Release ColonyMessenger
```

`ColonyMessenger.exe` is then in `ColonyMessenger/bin/Release/net472`.

## License

[MIT](LICENSE): use, change and share it, and keep the copyright notice. RimTalk's logo in the preview picture, and what the
screenshots show of RimWorld and other mods, belong to their authors and are not covered.

## Credits

- [RimTalk](https://steamcommunity.com/sharedfiles/filedetails/?id=3551203752) by juicy writes the conversations. This is an
  independent add-on.
- [Harmony](https://github.com/pardeike/HarmonyRimWorld) by Andreas Pardeike.
- Coding: Claude. Translation: ChatGPT.

RimWorld is a trademark of Ludeon Studios. This mod is not made or endorsed by them.
