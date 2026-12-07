namespace G26W12WPFDialog;

// 응용: 파일럿(선택 입력) 추가
public sealed record Gundam(string Name, string Model, string Faction, string? Pilot = null);

public static class KoreanExtensions {
    /// <summary>주격 조사 (이/가)</summary>
    public static string WithSubject(this string text)
        => $"{text}{(HasJongsung(text) ? "이" : "가")}";

    /// <summary>목적격 조사 (을/를)</summary>
    public static string WithObject(this string text)
        => $"{text}{(HasJongsung(text) ? "을" : "를")}";

    /// <summary>보조사 (은/는)</summary>
    public static string WithTopic(this string text)
        => $"{text}{(HasJongsung(text) ? "은" : "는")}";

    /// <summary>마지막 글자의 받침(종성) 유무 판별. 한글이 아니면 false</summary>
    public static bool HasJongsung(this string text) {
        if (string.IsNullOrEmpty(text)) return false;

        char last = text[^1]; // 맨 마지막 글자
        if (last < '가' || last > '힣') return false;

        return (last - '가') % 28 != 0;
    }
}
