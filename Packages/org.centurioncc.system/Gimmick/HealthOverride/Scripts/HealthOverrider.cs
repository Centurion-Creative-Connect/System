using CenturionCC.System.Player;
using CenturionCC.System.UI;
using DerpyNewbie.Common;
using UdonSharp;
using UnityEngine;
namespace CenturionCC.System.Gimmick.HealthOverride
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class HealthOverrider : UdonSharpBehaviour
    {
        [SerializeField] [NewbieInject]
        private PlayerManagerBase playerManager;
        [SerializeField] [NewbieInject]
        private NotificationProvider notificationProvider;
        [SerializeField]
        private float defaultMaxHealth = 100;
        [SerializeField]
        private float overridenMaxHealth = 1500;
        [SerializeField]
        private TranslatableMessage healthOverridenMessage;
        [SerializeField]
        private TranslatableMessage healthResetMessage;

        public void ToggleHealthOverride()
        {
            var localPlayer = playerManager.GetLocalPlayer();
            if (localPlayer == null) return;

            if (Mathf.Approximately(localPlayer.MaxHealth, defaultMaxHealth))
            {
                OverrideHealth();
            }
            else
            {
                ResetHealth();
            }
        }

        public void OverrideHealth()
        {
            SetMaxHealth(overridenMaxHealth);
            if (notificationProvider != null)
                notificationProvider.ShowInfo(string.Format(healthOverridenMessage != null ? healthOverridenMessage.Message : "MaxHealth is now overriden to {0}"), overridenMaxHealth);
        }

        public void ResetHealth()
        {
            SetMaxHealth(defaultMaxHealth);
            if (notificationProvider != null)
                notificationProvider.ShowInfo(string.Format(healthResetMessage != null ? healthResetMessage.Message : "MaxHealth is now set to default ({0})"), defaultMaxHealth);
        }

        private void SetMaxHealth(float maxHealth)
        {
            var localPlayer = playerManager.GetLocalPlayer();
            if (localPlayer == null) return;

            localPlayer.SetMaxHealth(maxHealth);
            localPlayer.SetHealth(maxHealth);
        }
    }
}
