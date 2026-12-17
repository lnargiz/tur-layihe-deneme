-- Əlavə yoxlama. Baza və cədvəlləri dəyişmir.
SELECT SourceText, Keyword,
       CASE WHEN CHARINDEX(Keyword, SourceText COLLATE Turkish_100_CI_AS) > 0
            THEN N'Uyğundur' ELSE N'Yoxlayın' END AS Netice
FROM (VALUES
    (N'Qəbələ həftəsonu turu', N'QƏB'),
    (N'Şəki', N'şƏKİ'),
    (N'Sumqayıt', N'SUMQAYIT'),
    (N'İsmayıllı', N'İSMAYILLI'),
    (N'Nərgiz', N'NƏR')
) AS Examples(SourceText, Keyword);
