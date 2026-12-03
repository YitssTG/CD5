using UnityEngine;

namespace CyberDefense.Tutorial
{
    public static class TutorialPersistence
    {
        private const string KeyPrefix = "Tutorial_Completed_";

        public static bool IsRoleTutorialCompleted(RoleType role)
        {
            if (role == RoleType.SinAsignar) return false;
            return PlayerPrefs.GetInt(KeyPrefix + role, 0) == 1;
        }

        public static void MarkRoleTutorialCompleted(RoleType role)
        {
            if (role == RoleType.SinAsignar) return;
            PlayerPrefs.SetInt(KeyPrefix + role, 1);
            PlayerPrefs.Save();
        }

        public static void ResetRoleTutorial(RoleType role)
        {
            if (role == RoleType.SinAsignar) return;
            PlayerPrefs.DeleteKey(KeyPrefix + role);
            PlayerPrefs.Save();
        }

        public static void ResetAll()
        {
            PlayerPrefs.DeleteKey(KeyPrefix + RoleType.Pentester);
            PlayerPrefs.DeleteKey(KeyPrefix + RoleType.Admin);
            PlayerPrefs.Save();
        }
    }
}
