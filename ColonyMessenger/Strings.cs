using System.Collections.Generic;
using System.Globalization;

namespace ColonyMessenger
{
    /// <summary>The app's texts, in the language Windows uses: English, Korean, Japanese, Chinese (both).</summary>
    internal static class T
    {
        private static int lang = Pick(CultureInfo.CurrentUICulture.Name);

        /// <summary>--lang en, ko, ja, zh-TW or zh-CN: another language than the one of Windows.</summary>
        public static void Use(string name) => lang = Pick(name);

        private static int Pick(string name)
        {
            if (name.StartsWith("ko")) return 1;
            if (name.StartsWith("ja")) return 2;
            if (name.StartsWith("zh")) return name.Contains("Hant") || name.EndsWith("TW") || name.EndsWith("HK") || name.EndsWith("MO") ? 3 : 4;
            return 0;
        }

        public static string S(string key) => table.TryGetValue(key, out string[] v) ? v[lang] : key;

        public static string S(string key, object a) => string.Format(S(key), a);

        private static readonly Dictionary<string, string[]> table = new Dictionary<string, string[]>
        {
            ["all"] = new[] { "All", "전체", "すべて", "全部", "全部" },
            ["talk"] = new[] { "Talk", "대화", "会話", "對話", "对话" },
            ["game"] = new[] { "Game", "게임", "ゲーム", "遊戲", "游戏" },
            ["searching"] = new[] { "Looking for RimWorld...", "RimWorld를 찾는 중...", "RimWorldを探しています...", "正在尋找 RimWorld...", "正在寻找 RimWorld..." },
            ["notsetup"] = new[] {
                "Not connected to the game yet.\n\nIn RimWorld: Options > Mod settings > Better RimTalk Chat > Desktop app, and tick \"Let programs on this PC connect\".",
                "아직 게임과 연결되지 않았습니다.\n\nRimWorld에서: 설정 > 모드 설정 > Better RimTalk Chat > 데스크톱 앱에서 \"이 PC의 프로그램 연결 허용\"을 켜세요.",
                "まだゲームに接続していません。\n\nRimWorldで: オプション > MOD設定 > Better RimTalk Chat > デスクトップアプリの「このPCのプログラムの接続を許可」をオンにしてください。",
                "尚未連線到遊戲。\n\n在 RimWorld 中:選項 > 模組設定 > Better RimTalk Chat > 桌面應用程式,勾選「允許這台電腦上的程式連線」。",
                "尚未连接到游戏。\n\n在 RimWorld 中:选项 > 模组设置 > Better RimTalk Chat > 桌面应用,勾选\"允许这台电脑上的程序连接\"。" },
            ["nogame"] = new[] {
                "RimWorld isn't running, or the app connection is off in the mod's settings.\n\nThis window connects by itself when the game starts.",
                "RimWorld가 실행 중이 아니거나, 모드 설정에서 앱 연결이 꺼져 있습니다.\n\n게임이 시작되면 자동으로 연결됩니다.",
                "RimWorldが起動していないか、MOD設定でアプリの接続がオフになっています。\n\nゲームが始まると自動で接続します。",
                "RimWorld 未執行,或模組設定中的應用程式連線已關閉。\n\n遊戲啟動後會自動連線。",
                "RimWorld 未运行,或模组设置中的应用连接已关闭。\n\n游戏启动后会自动连接。" },
            ["menu"] = new[] { "In the main menu", "메인 메뉴", "メインメニュー", "主選單", "主菜单" },
            ["empty"] = new[] { "Nothing here yet.", "아직 아무것도 없습니다.", "まだ何もありません。", "這裡還沒有內容。", "这里还没有内容。" },
            ["asleep"] = new[] {
                "RimWorld stands still while it isn't in front. Turn on \"Keep RimWorld running when it isn't in front\" in the mod's settings.",
                "RimWorld 창이 앞에 없어 게임이 멈춰 있습니다. 모드 설정에서 \"RimWorld 창이 앞에 없어도 계속 실행\"을 켜세요.",
                "RimWorldが前面にないため止まっています。MOD設定の「RimWorldが前面になくても動かし続ける」をオンにしてください。",
                "RimWorld 不在最前面,因此停住了。請在模組設定中開啟「RimWorld 不在最前面時仍繼續執行」。",
                "RimWorld 不在最前面,因此停住了。请在模组设置中开启\"RimWorld 不在最前面时仍继续运行\"。" },
            ["paused"] = new[] { "Paused", "일시정지", "一時停止中", "已暫停", "已暂停" },
            ["pause"] = new[] { "Pause the game", "게임 일시정지", "ゲームを一時停止", "暫停遊戲", "暂停游戏" },
            ["resume"] = new[] { "Resume the game", "게임 재개", "ゲームを再開", "繼續遊戲", "继续游戏" },
            ["settings"] = new[] { "Settings", "설정", "設定", "設定", "设置" },
            ["who"] = new[] { "Who?", "상대 선택", "相手は?", "選擇對象", "选择对象" },
            ["whotip"] = new[] { "Who you talk to", "대화 상대", "話しかける相手", "說話的對象", "说话的对象" },
            ["hint"] = new[] { "Message {0}...", "{0}에게 메시지 보내기...", "{0}にメッセージ...", "傳訊息給{0}...", "给{0}发消息..." },
            ["hintsay"] = new[] { "What should {0} say?", "{0}에게 시킬 말", "{0}に言わせるセリフ", "要讓{0}說什麼?", "要让{0}说什么?" },
            ["hintnone"] = new[] { "No one to talk to now", "지금은 대화할 상대가 없습니다", "今は話せる相手がいません", "目前沒有可以說話的對象", "目前没有可以说话的对象" },
            ["modetalk"] = new[] { "Talk", "대화", "話す", "對話", "对话" },
            ["modesay"] = new[] { "Make say", "말 시키기", "言わせる", "讓他說", "让他说" },
            ["modetip"] = new[] { "Talk: they answer you. Make say: they say your text out loud.", "대화: 상대가 나에게 대답합니다. 말 시키기: 상대가 그 말을 소리 내어 합니다.", "話す: 相手が返事をします。言わせる: 相手がそのセリフを声に出して言います。", "對話:對方會回答你。讓他說:對方會大聲說出這句話。", "对话:对方会回答你。让他说:对方会大声说出这句话。" },
            ["send"] = new[] { "Send (Enter)", "보내기 (Enter)", "送信 (Enter)", "傳送 (Enter)", "发送 (Enter)" },
            ["typing"] = new[] { "{0} is typing...", "{0} 입력 중...", "{0}が入力中...", "{0}正在輸入...", "{0}正在输入..." },
            ["waitpause"] = new[] { "The game is paused: {0} answers once it runs.", "일시정지 중입니다. 게임이 진행되면 {0}의 대답이 옵니다.", "一時停止中: ゲームが進むと{0}が返事をします。", "遊戲已暫停:繼續後{0}才會回答。", "游戏已暂停:继续后{0}才会回答。" },
            ["failed"] = new[] { "Not sent: {0}", "보내지 못함: {0}", "送信できません: {0}", "未傳送:{0}", "未发送:{0}" },
            ["noanswer"] = new[] { "the game doesn't answer", "게임이 응답하지 않습니다", "ゲームが応答しません", "遊戲沒有回應", "游戏没有响应" },
            ["s_title"] = new[] { "Show in this window", "이 창에 표시", "このウィンドウに表示", "顯示在此視窗", "显示在此窗口" },
            ["s_alerts"] = new[] { "Alerts and warnings", "경보와 경고", "警報と警告", "警報與警告", "警报与警告" },
            ["s_letters"] = new[] { "Letters", "편지", "手紙", "信件", "信件" },
            ["n_on"] = new[] { "Notifications on", "알림 켜기", "通知をオンにする", "開啟通知", "开启通知" },
            ["n_title"] = new[] { "Windows notifications for", "Windows 알림", "Windowsの通知", "Windows 通知", "Windows 通知" },
            ["n_danger"] = new[] { "Raids, deaths and other danger", "습격, 사망 등 위험", "襲撃や死亡などの危険", "襲擊、死亡等危險", "袭击、死亡等危险" },
            ["nomatch"] = new[] { "Nothing matches.", "해당하는 내용이 없습니다.", "該当するものがありません。", "沒有符合的內容。", "没有符合的内容。" },
            ["person"] = new[] { "Person", "인물", "人物", "人物", "人物" },
            ["persontip"] = new[] { "Show only one person's conversations", "한 사람의 대화만 보기", "一人の会話だけを表示", "只顯示一個人的對話", "只显示一个人的对话" },
            ["search"] = new[] { "Search...", "검색...", "検索...", "搜尋...", "搜索..." },
            ["alerts"] = new[] { "Alerts {0}", "경보 {0}", "警報 {0}", "警報 {0}", "警报 {0}" },
            ["alertsshow"] = new[] { "Show the alerts", "경보 펼치기", "警報を表示", "展開警報", "展开警报" },
            ["alertsfold"] = new[] { "Fold the alerts", "경보 접기", "警報をたたむ", "收起警報", "收起警报" },
            ["showingame"] = new[] { "Click: show it in the game", "클릭: 게임에서 보기", "クリック: ゲームで表示", "點擊:在遊戲中顯示", "点击:在游戏中显示" },
            ["n_alerts"] = new[] { "Warnings such as low food", "식량 부족 같은 경고", "食料不足などの警告", "食物不足等警告", "食物不足等警告" },
            ["n_letters"] = new[] { "Other letters", "그 밖의 편지", "その他の手紙", "其他信件", "其他信件" },
            ["n_talk"] = new[] { "Conversations", "대화", "会話", "對話", "对话" },
            ["n_reply"] = new[] { "Answers to me", "나에게 온 대답", "自分への返事", "給我的回答", "给我的回答" },
            ["n_notices"] = new[] { "Short notices", "짧은 알림", "短い通知", "簡短通知", "简短通知" },
            ["n_quiet"] = new[] { "Quiet while RimWorld is in front", "RimWorld를 보고 있을 때는 알리지 않기", "RimWorldが前面にある間は通知しない", "RimWorld 在最前面時不通知", "RimWorld 在最前面时不通知" },
            ["topmost"] = new[] { "Always on top", "항상 위에 표시", "常に手前に表示", "永遠置頂", "始终置顶" },
            ["autostart"] = new[] { "Start with Windows", "Windows와 함께 시작", "Windowsと同時に起動", "隨 Windows 啟動", "随 Windows 启动" },
            ["pickfile"] = new[] { "Choose app.json...", "app.json 직접 고르기...", "app.jsonを選ぶ...", "選擇 app.json...", "选择 app.json..." },
            ["open"] = new[] { "Open", "열기", "開く", "開啟", "打开" },
            ["exit"] = new[] { "Exit", "종료", "終了", "結束", "退出" },
            ["intray"] = new[] { "Still running here. Right-click the icon to exit.", "여기에서 계속 실행됩니다. 종료하려면 아이콘을 우클릭하세요.", "ここで動き続けます。終了するにはアイコンを右クリックしてください。", "仍在這裡執行。右鍵點擊圖示可結束。", "仍在这里运行。右键点击图标可退出。" },
            ["more"] = new[] { "{0} new messages", "새 메시지 {0}개", "新しいメッセージ {0}件", "{0} 則新訊息", "{0} 条新消息" },
            ["copy"] = new[] { "Copy", "복사", "コピー", "複製", "复制" },
            ["me"] = new[] { "me", "나", "自分", "我", "我" },
        };
    }
}
