using UnityEngine;

public static class EndingCollectionSave
{
    private const string UnlockPrefix = "ENDING_UNLOCK_";
    private const string NewPrefix = "ENDING_NEW_";

    public static bool IsUnlocked(string endingKey)
    {
        if (string.IsNullOrEmpty(endingKey))
            return false;

        return PlayerPrefs.GetInt(
            UnlockPrefix + endingKey,
            0
        ) == 1;
    }

    public static bool Unlock(string endingKey)
    {
        if (string.IsNullOrEmpty(endingKey))
            return false;

        bool alreadyUnlocked =
            IsUnlocked(endingKey);

        if (alreadyUnlocked)
            return false;

        PlayerPrefs.SetInt(
            UnlockPrefix + endingKey,
            1
        );

        PlayerPrefs.SetInt(
            NewPrefix + endingKey,
            1
        );

        PlayerPrefs.Save();

        Debug.Log(
            $"[Collection] 신규 엔딩 해금: {endingKey}"
        );

        return true;
    }

    public static bool IsNew(string endingKey)
    {
        if (string.IsNullOrEmpty(endingKey))
            return false;

        return PlayerPrefs.GetInt(
            NewPrefix + endingKey,
            0
        ) == 1;
    }

    public static void MarkAsSeen(string endingKey)
    {
        if (string.IsNullOrEmpty(endingKey))
            return;

        PlayerPrefs.SetInt(
            NewPrefix + endingKey,
            0
        );

        PlayerPrefs.Save();
    }



}