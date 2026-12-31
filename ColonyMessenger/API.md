# App connection (HTTP API)

A small server inside the game for programs **on the same PC**. Switch it on in RimWorld: Options > Mod settings >
Better RimTalk Chat > Desktop app > "Let programs on this PC connect".

- Address: `http://127.0.0.1:28737` (the next free port if that one is taken).
- Port and key are in `app.json`:
  - Windows: `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Config\BetterRimTalkChat\app.json`
  - Linux (1.6): `~/.config/unity3d/Ludeon Studios/RimWorld by Ludeon Studios/Config/BetterRimTalkChat/app.json`
  - Mac: `~/Library/Application Support/RimWorld/Config/BetterRimTalkChat/app.json`
  - Anywhere: "Open portraits folder" in the mod settings opens the folder next to it.

  It holds `{"port":28737,"token":"..."}`. The key is a new one at every start of the server, so read the file again when you get a 401.
- Send the key with every request in an `X-Token` header. Answers are JSON (UTF-8).

| Request | What it does |
|---|---|
| `GET /` | This list as text (no key needed) |
| `GET /v1/state` | The game now: `playing`, `colony`, `date`, `hour`, `paused`, `speed`, `canTalk`, `asleep`, `runInBackground`, `session`, `last`, and `alerts`: what is wrong right now, the most serious first, each with `id`, `label`, `text`, `level`, `color` |
| `GET /v1/events?session=S&after=N&wait=25` | Events after number N. Waits up to `wait` (30 at most) seconds for the first one, so one open request is enough |
| `GET /v1/pawns` | Who can be talked to: `id`, `name`, `color`, `colonist` |
| `GET /v1/portrait?pawn=ID` | Round PNG portrait (`player` for your own); 404 if there is none |
| `POST /v1/say?to=ID&mode=talk` | Says the body to a pawn, who answers. `mode=say`: the pawn says it out loud. 1 to 500 characters |
| `POST /v1/pause?on=1` | Pause (`on=0`: resume) |
| `POST /v1/jump?alert=ID` or `?event=N` | Moves the game's camera to what an alert, or a game event with `canJump`, is about; 404 if there is no such place now |
| `POST /v1/notify?title=T&level=neutral` | Shows the body in the game: top-left message and a row in the chat. `level`: `neutral`, `good`, `bad`, `danger` |

**Events** have `id`, `kind`, `date`, `hour`, `text`, `color`, `old` (true: history from before you connected) and

- `kind: "talk"`: a line somebody said: `name`, `pawn`, `to`, `toPawn`, `me` (you said it), `type`
- `kind: "letter"`, `"message"`, `"alert"`, `"app"`: a letter, a short notice, an alert that has just begun, a program's message: `title`, `level`, `canJump`

Start with `after=0` and an empty `session`. Keep `session` and `last` from each answer for the next request. When
another game is loaded the session changes and the list starts over.

At most 12 `say` and 30 `notify` a minute (a `say` makes RimTalk ask its AI, which costs money with a paid one).

**Errors** are `{"error":"...","message":"..."}`: 401 key, 429 `too_many`, 409 `no_game`, 503 `asleep` (the game draws no frames: it isn't
in front and its "run in background" option is off).

## Example: PowerShell

```powershell
$i = Get-Content "$env:USERPROFILE\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Config\BetterRimTalkChat\app.json" | ConvertFrom-Json
$h = @{ 'X-Token' = $i.token }
Invoke-RestMethod "http://127.0.0.1:$($i.port)/v1/state" -Headers $h
Invoke-RestMethod "http://127.0.0.1:$($i.port)/v1/notify?title=Build&level=good" -Method Post -Headers $h -Body 'Finished without errors.'
```
