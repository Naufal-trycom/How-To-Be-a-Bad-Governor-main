using System;
using UnityEngine;
using Yarn.Unity;

/// <summary>
/// Tracks and persists unlocked endings in PlayerPrefs for the Ending Gallery.
/// </summary>
public class EndingGalleryManager : MonoBehaviour
{
    [Serializable]
    public struct EndingInfo
    {
        public string id;
        public string title;
        public string description;
    }

    private const string EndingPrefPrefix = "UnlockedEnding_";

    public static readonly EndingInfo[] AllEndings =
    {
        new EndingInfo
        {
            id = "Ending_Menghindari_Resiko",
            title = "Menghindari Risiko",
            description = "Memilih mundur dari tanggung jawab besar sebelum krisis dimulai."
        },
        new EndingInfo
        {
            id = "Ending_Pencemaran_Nama_Baik",
            title = "Pencemaran Nama Baik",
            description = "Reputasi hancur akibat tuduhan dan penanganan krisis yang keliru."
        },
        new EndingInfo
        {
            id = "Baik_Hari_Pemilihan",
            title = "Gubernur Terpilih (Good Ending)",
            description = "Berhasil menjaga integritas dan memenangkan kepercayaan rakyat."
        },
        new EndingInfo
        {
            id = "Penutup_Akhir",
            title = "Akhir Masa Jabatan (Bad Ending)",
            description = "Skandal terbocor dan masa jabatan berakhir dengan kejatuhan."
        }
    };

    [YarnCommand("unlock_ending")]
    public static void UnlockEnding(string endingId)
    {
        if (string.IsNullOrEmpty(endingId))
        {
            return;
        }

        PlayerPrefs.SetInt(EndingPrefPrefix + endingId, 1);
        PlayerPrefs.Save();
    }

    public static bool IsUnlocked(string endingId)
    {
        if (string.IsNullOrEmpty(endingId))
        {
            return false;
        }

        return PlayerPrefs.GetInt(EndingPrefPrefix + endingId, 0) == 1;
    }

    public static int GetUnlockedCount()
    {
        int count = 0;
        for (int i = 0; i < AllEndings.Length; i++)
        {
            if (IsUnlocked(AllEndings[i].id))
            {
                count++;
            }
        }
        return count;
    }

    public static void ResetAllEndings()
    {
        for (int i = 0; i < AllEndings.Length; i++)
        {
            PlayerPrefs.DeleteKey(EndingPrefPrefix + AllEndings[i].id);
        }
        PlayerPrefs.Save();
    }
}
