// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>The letters the game can draw.</summary>
internal static class Signs
{
    /// <summary>Letters whose codes follow one another: the code of the first. One byte each.</summary>
    public static readonly (byte First, string Signs)[] One =
    [
        (0xFF, " "), (0xC4, "『』?!,-🡄🡆….~"), (0xCE, "～"), (0xD8, "'"), (0xD8, "’"), (0xDD, "%^="), (0xE0, "↑↓→←≥"), (0x00, "あいうえおやゆよかきくけこわをんさしすせそがぎぐたちつてとげござ"),
        (0x20, "なにぬねのじずぜはひふへほぞだぢまみむめもづでどらりるれろばびぶ"), (0x40, "べぼぱぴぷぺぽゃゅょっぁぃぅぇぉアイウエオヤユヨカキクケコワヲン"), (0x60, "サシスセソガギグタチツテトゲゴザナニヌネノジズゼハヒフヘホゾダ"),
        (0x80, "マミムメモヅデドラリルレロバビブベボパピプペポャュョッァィゥェォ"),
    ];

    /// <summary>The kanji: another byte comes before each, to say it is one.</summary>
    public static readonly (byte First, string Signs)[] Kanji =
    [
        (0x00, "娘城行教会神父訪頼通願平和司書戻様子湖達彼女言祭早雨剣盾解抜者味"), (0x20, "方無事出本当私他救倒度国退魔伝説必要良地図印思気人間兵病法屋手住"), (0x40, "連恵表金王信裏取引入口開見正幸運呼物付紋章所家闇読左側札穴道男大"),
        (0x60, "声下犯花深森水若美探今士店好代名迷立上光点目的押前夜十字北急昔果"), (0x80, "奥選続結定悪向歩時使古何村長配匹殿守精知山誰足冷黄力宝求先消封捕"), (0xA0, "勇年姿話色々真紅場炎空面音吹中祈起右念再生庭路部川血完矢現在全体"),
        (0xC0, "文秘密感賢陣残百近朝助術粉火注意走敵玉復活塔来帰忘東青持込逃銀勝"), (0xE0, "集始攻撃命老心新世界箱木対特賊洞支盗族能"), (0xF5, "多聖両民予小強投服月姫"),
    ];

    /// <summary>What takes more than one letter, or a command: a zero comes before each letter.</summary>
    public static readonly (string Sign, byte[] Codes)[] Long =
    [
        ("@", [0x6A]), (">", [0x00, 0xD2, 0x00, 0xD3]), ("¼", [0x00, 0xE5, 0x00, 0xE7]), ("½", [0x00, 0xE6, 0x00, 0xE7]), ("¾", [0x00, 0xE8, 0x00, 0xE9]),
        ("♥", [0x00, 0xEA, 0x00, 0xEB]), ("ᚋ", [0x6C, 0x00]), ("ᚌ", [0x6C, 0x01]), ("ᚍ", [0x6C, 0x02]), ("ᚎ", [0x6C, 0x03]),
    ];

    /// <summary>What a small letter and a digit add to their own number.</summary>
    public const int Letter = 0x49, Digit = 0x70;
}
